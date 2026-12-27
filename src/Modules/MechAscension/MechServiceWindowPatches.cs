using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Kingmaker;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Localization;
using Kingmaker.Localization.Shared;
using Kingmaker.PubSubSystem;
using Kingmaker.UI;
using Kingmaker.UI.Common;
using Kingmaker.UI.Common.Animations;
using Kingmaker.UI.FullScreenUITypes;
using Kingmaker.UI.MVVM._PCView.ServiceWindows;
using Kingmaker.UI.MVVM._PCView.ServiceWindows.Menu;
using Kingmaker.UI.MVVM._VM.ServiceWindows;
using Kingmaker.UI.MVVM._VM.ServiceWindows.Menu;
using Owlcat.Runtime.UI.MVVM;
using Owlcat.Runtime.UI.SelectionGroup;
using UnityEngine;
using UnityEngine.UI;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 游戏原生顶部服务栏「义体改造」页签挂接补丁（ServiceWindowsType = 51）。
    ///
    /// 与 VisualAdjustments2（ServiceWindowsType = 50）100% 和平共存设计：
    /// 1. 在 ServiceWindowsMenuVM.CreateEntities Postfix 中按 ServiceWindowsType.Mythic 下标
    ///    使用 Insert(mythicIdx + 1, vm) 精准插在「神话道途」与「法术书」之间，绝不追加至末尾，
    ///    确保 VisualAdjustments2 的 m_EntitiesList.Last() 永远指向 (ServiceWindowsType)50；
    /// 2. 在 ServiceWindowsPCView.Initialize Postfix（晚于 VA2 的 Prefix，避免被 VA2 子菜单克隆）
    ///    克隆顶栏按钮并插在 Mythic 之后一位，同时在 Background/Windows/ 下挂载原生 UGUI 主视图；
    /// 3. 在 ServiceWindowMenuSelectorPCView.BindViewImplementation Prefix/Postfix 动态对齐
    ///    m_MenuEntities 列表，确保按顺序绑定及大地图/开关热切换场景均零错位、零越界；
    /// 4. 在 ServiceWindowsVM.OnSelectWindow / HideWindow / GetFullScreenUIType 联动显隐与全屏模式，
    ///    保留底部队友头像栏与主城后备队友切换，零每帧 Update/OnGUI 开销。
    /// </summary>
    public static class MechServiceWindowPatches
    {
        public const ServiceWindowsType MechServiceWindowType = (ServiceWindowsType)51;
        internal const string MenuTabObjectName = "DCE_MechAugmentTab";
        internal const string WindowObjectName = "DCE_MechAugmentWindowPCView";

        private static readonly FieldInfo FieldEntitiesList =
            AccessTools.Field(typeof(ServiceWindowsMenuVM), "m_EntitiesList");

        private static readonly FieldInfo FieldMenuEntities =
            AccessTools.Field(typeof(ServiceWindowMenuSelectorPCView), "m_MenuEntities");

        private static readonly FieldInfo FieldBackground =
            AccessTools.Field(typeof(ServiceWindowsPCView), "m_Background");

        private static readonly FieldInfo FieldMenuView =
            AccessTools.Field(typeof(ServiceWindowsPCView), "m_ServiceWindowMenuPcView");

        private static readonly PropertyInfo PropServiceWindowViewModel =
            AccessTools.Property(typeof(ServiceWindowsPCView), "ViewModel");

        private static readonly MethodInfo MethodAddDisposable =
            AccessTools.Method(typeof(BaseDisposable), "AddDisposable", new[] { typeof(IDisposable) });

        private static readonly PropertyInfo PropSelectorViewModel =
            AccessTools.Property(typeof(ServiceWindowMenuSelectorPCView), "ViewModel");

        private static readonly PropertyInfo PropEntityViewModel =
            AccessTools.Property(typeof(ServiceWindowsMenuEntityPCView), "ViewModel");

        private static Sprite _va2Row2BgSprite;

        private sealed class ViewBinding
        {
            public ServiceWindowsPCView Owner;
            public MechAugmentWindowPCView View;
        }

        private static readonly List<ViewBinding> RegisteredViews = new List<ViewBinding>(2);
        private static bool _patched;
        private static int _pendingInitialSubTab = -1;

        public static bool IsWindowOpen
        {
            get
            {
                for (int i = RegisteredViews.Count - 1; i >= 0; i--)
                {
                    var v = RegisteredViews[i].View;
                    if (v == null)
                    {
                        RegisteredViews.RemoveAt(i);
                        continue;
                    }
                    if (v.IsShowing)
                        return true;
                }
                return false;
            }
        }

        public static void EnsurePatched()
        {
            if (_patched)
                return;
            _patched = true;

            string baseId = (Main.ModEntry?.Info?.Id ?? "DCE") + ".MechServiceWindow";
            TryPatchClass(baseId + ".MenuVM", typeof(ServiceWindowsMenuVM_CreateEntities_Patch));
            TryPatchClass(baseId + ".Label", typeof(UIUtility_GetServiceWindowsLabel_Patch));
            TryPatchClass(baseId + ".InitView", typeof(ServiceWindowsPCView_Initialize_Patch));
            TryPatchClass(baseId + ".BindMenu", typeof(ServiceWindowMenuSelectorPCView_BindViewImplementation_Patch));
            TryPatchClass(baseId + ".SelectWin", typeof(ServiceWindowsVM_OnSelectWindow_Patch));
            TryPatchClass(baseId + ".HideWin", typeof(ServiceWindowsVM_HideWindow_Patch));
            TryPatchClass(baseId + ".FullScreenType", typeof(ServiceWindowsVM_GetFullScreenUIType_Patch));
        }

        private static void TryPatchClass(string harmonyId, Type patchType)
        {
            var h = new Harmony(harmonyId);
            try
            {
                h.CreateClassProcessor(patchType).Patch();
            }
            catch (Exception ex)
            {
                Main.Warning($"[MechServiceWindowPatches] Patch {patchType.Name} failed: {ex.Message}");
                try { h.UnpatchAll(harmonyId); } catch { }
            }
        }

        internal static bool IsServiceTabActive()
        {
            return Main.Settings != null &&
                   Main.Settings.EnableMechAscension &&
                   Main.Settings.EnableMechServiceTab;
        }

        /// <summary>
        /// 公开静态唤起入口：供背包右键点击「便携式植入网核心」、阅读日志或 UMM 面板直达原生「义体改造」页签。
        /// </summary>
        public static void OpenServiceWindow(UnitEntityData preferredUnit = null, int initialSubTab = -1)
        {
            try
            {
                if (!Main.Settings.EnableMechAscension)
                    return;

                if (!Main.Settings.EnableMechServiceTab)
                {
                    Main.Settings.EnableMechServiceTab = true;
                }

                if (preferredUnit != null && !preferredUnit.IsPet)
                {
                    try
                    {
                        Game.Instance?.SelectionCharacter?.SetSelected(preferredUnit);
                    }
                    catch (Exception ex)
                    {
                        Main.Warning($"[MechServiceWindowPatches] 切换选中角色失败：{ex.Message}");
                    }
                }

                // 若当前已处于「义体改造」页签，直接切换子页签并刷新，不触发 HandleOpenWindow 的反手关闭
                var activeView = FindActiveShowingView();
                if (activeView != null)
                {
                    activeView.SelectSubTabAndRefresh(initialSubTab);
                    return;
                }

                // 若此前关闭了 EnableMechServiceTab 而服务窗口（如物品栏）已打开，
                // 其菜单 m_EntitiesList 中不含 51；直接发 HandleOpenWindowOfType(51) 会误触发 OnSelectWindow(None) 反手关闭窗口。
                if (IsActiveServiceMenuMissingMechTab())
                {
                    EventBus.RaiseEvent<INewServiceWindowUIHandler>(h => h.HandleCloseAll());
                }

                _pendingInitialSubTab = initialSubTab;
                EventBus.RaiseEvent<INewServiceWindowUIHandler>(h => h.HandleOpenWindowOfType(MechServiceWindowType));
                // 同步调用返回后立即清理，防止被交易/洗点/外观/岛屿界面拦截时残留污染下次打开。
                _pendingInitialSubTab = -1;
            }
            catch (Exception ex)
            {
                _pendingInitialSubTab = -1;
                Main.Error($"[MechServiceWindowPatches] OpenServiceWindow 异常：{ex}");
            }
        }

        private static bool IsActiveServiceMenuMissingMechTab()
        {
            PruneDestroyedViews();
            for (int i = 0; i < RegisteredViews.Count; i++)
            {
                var owner = RegisteredViews[i].Owner;
                if (owner == null || !owner.gameObject.activeInHierarchy || !owner.IsBinded)
                    continue;

                var swVm = PropServiceWindowViewModel?.GetValue(owner) as ServiceWindowsVM;
                var menuVm = swVm?.ServiceWindowsMenuVM?.Value;
                if (menuVm == null || FieldEntitiesList == null)
                    continue;

                var entities = FieldEntitiesList.GetValue(menuVm) as List<ServiceWindowsMenuEntityVM>;
                if (entities == null)
                    continue;

                for (int j = 0; j < entities.Count; j++)
                {
                    if (entities[j] != null && entities[j].ServiceWindowsType == MechServiceWindowType)
                        return false;
                }
                return true;
            }
            return false;
        }

        public static void CloseServiceWindow()
        {
            try
            {
                if (IsWindowOpen)
                {
                    EventBus.RaiseEvent<INewServiceWindowUIHandler>(h => h.HandleCloseAll());
                }
                HideAllViews();
            }
            catch (Exception ex)
            {
                Main.Warning($"[MechServiceWindowPatches] CloseServiceWindow 异常：{ex.Message}");
                HideAllViews();
            }
        }

        private static MechAugmentWindowPCView FindActiveShowingView()
        {
            for (int i = RegisteredViews.Count - 1; i >= 0; i--)
            {
                var b = RegisteredViews[i];
                if (b.Owner == null || b.View == null)
                {
                    RegisteredViews.RemoveAt(i);
                    continue;
                }
                if (b.View.IsShowing)
                    return b.View;
            }
            return null;
        }

        private static void ShowMatchingView(ServiceWindowsVM sourceVm)
        {
            PruneDestroyedViews();
            if (RegisteredViews.Count == 0)
                return;

            ViewBinding target = null;

            // 最优先：精确匹配触发 OnSelectWindow 的 ServiceWindowsVM 实例（避免切图/大地图过渡期错配）
            if (sourceVm != null && PropServiceWindowViewModel != null)
            {
                for (int i = 0; i < RegisteredViews.Count; i++)
                {
                    var b = RegisteredViews[i];
                    if (b.Owner != null && ReferenceEquals(PropServiceWindowViewModel.GetValue(b.Owner), sourceVm))
                    {
                        target = b;
                        break;
                    }
                }
            }

            // 次优先：匹配当前处于激活层级且已绑定 ViewModel 的 ServiceWindowsPCView
            if (target == null)
            {
                for (int i = 0; i < RegisteredViews.Count; i++)
                {
                    var b = RegisteredViews[i];
                    if (b.Owner != null && b.Owner.gameObject.activeInHierarchy && b.Owner.IsBinded)
                    {
                        target = b;
                        break;
                    }
                }
            }

            if (target == null)
            {
                for (int i = 0; i < RegisteredViews.Count; i++)
                {
                    var b = RegisteredViews[i];
                    if (b.Owner != null && b.Owner.gameObject.activeInHierarchy)
                    {
                        target = b;
                        break;
                    }
                }
            }

            if (target == null)
                target = RegisteredViews[RegisteredViews.Count - 1];

            // 隐藏其余场景的视图实例
            for (int i = 0; i < RegisteredViews.Count; i++)
            {
                var b = RegisteredViews[i];
                if (!ReferenceEquals(b, target) && b.View != null && b.View.IsShowing)
                {
                    b.View.HideWindow();
                }
            }

            // 兜底确保原版羊皮纸底板处于显示态
            try
            {
                var bg = FieldBackground?.GetValue(target.Owner) as FadeAnimator;
                if (bg != null && !bg.gameObject.activeSelf)
                {
                    bg.AppearAnimation();
                }
            }
            catch { }

            int subTab = _pendingInitialSubTab;
            _pendingInitialSubTab = -1;
            target.View.ShowWindow(subTab);
        }

        private static void HideAllViews()
        {
            for (int i = RegisteredViews.Count - 1; i >= 0; i--)
            {
                var b = RegisteredViews[i];
                if (b.Owner == null || b.View == null)
                {
                    RegisteredViews.RemoveAt(i);
                    continue;
                }
                if (b.View.IsShowing || b.View.gameObject.activeSelf)
                {
                    b.View.HideWindow();
                }
            }
        }

        private static void PruneDestroyedViews()
        {
            for (int i = RegisteredViews.Count - 1; i >= 0; i--)
            {
                if (RegisteredViews[i].Owner == null || RegisteredViews[i].View == null)
                    RegisteredViews.RemoveAt(i);
            }
        }

        // =====================================================================
        // Patch 1：ServiceWindowsMenuVM.CreateEntities（插入到 Mythic 后一位）
        // =====================================================================
        [HarmonyPatch(typeof(ServiceWindowsMenuVM), "CreateEntities")]
        private static class ServiceWindowsMenuVM_CreateEntities_Patch
        {
            [HarmonyPostfix]
            private static void Postfix(ServiceWindowsMenuVM __instance)
            {
                try
                {
                    if (__instance == null || !IsServiceTabActive() || FieldEntitiesList == null)
                        return;

                    var entities = FieldEntitiesList.GetValue(__instance) as List<ServiceWindowsMenuEntityVM>;
                    if (entities == null)
                        return;

                    for (int i = 0; i < entities.Count; i++)
                    {
                        if (entities[i] != null && entities[i].ServiceWindowsType == MechServiceWindowType)
                            return;
                    }

                    var entityVm = new ServiceWindowsMenuEntityVM(MechServiceWindowType);
                    MethodAddDisposable?.Invoke(__instance, new object[] { entityVm });

                    int insertIdx = -1;
                    for (int i = 0; i < entities.Count; i++)
                    {
                        if (entities[i] != null && entities[i].ServiceWindowsType == ServiceWindowsType.Mythic)
                        {
                            insertIdx = i + 1;
                            break;
                        }
                    }

                    if (insertIdx < 0)
                    {
                        for (int i = 0; i < entities.Count; i++)
                        {
                            if (entities[i] != null && entities[i].ServiceWindowsType == ServiceWindowsType.Spellbook)
                            {
                                insertIdx = i;
                                break;
                            }
                        }
                    }

                    if (insertIdx < 0)
                    {
                        for (int i = 0; i < entities.Count; i++)
                        {
                            if (entities[i] != null && (int)entities[i].ServiceWindowsType == 50)
                            {
                                insertIdx = i;
                                break;
                            }
                        }
                    }

                    if (insertIdx >= 0 && insertIdx <= entities.Count)
                        entities.Insert(insertIdx, entityVm);
                    else
                        entities.Add(entityVm);
                }
                catch (Exception ex)
                {
                    Main.Error($"[MechServiceWindowPatches] CreateEntities Postfix 异常：{ex}");
                }
            }
        }

        // =====================================================================
        // Patch 2：UIUtility.GetServiceWindowsLabel（返回中/英标签名）
        // =====================================================================
        [HarmonyPatch(typeof(UIUtility), nameof(UIUtility.GetServiceWindowsLabel))]
        private static class UIUtility_GetServiceWindowsLabel_Patch
        {
            [HarmonyPostfix]
            private static void Postfix(ServiceWindowsType type, ref string __result)
            {
                try
                {
                    if (type == MechServiceWindowType)
                    {
                        __result = LocalizationManager.CurrentLocale == Locale.zhCN ? "义体改造" : "Augments";
                    }
                }
                catch (Exception ex)
                {
                    Main.Warning($"[MechServiceWindowPatches] GetServiceWindowsLabel 异常：{ex.Message}");
                }
            }
        }

        // =====================================================================
        // Patch 3：ServiceWindowsPCView.Initialize（克隆顶栏按钮 + 挂载 UGUI 主视图）
        // =====================================================================
        [HarmonyPatch(typeof(ServiceWindowsPCView), nameof(ServiceWindowsPCView.Initialize))]
        private static class ServiceWindowsPCView_Initialize_Patch
        {
            [HarmonyPostfix]
            private static void Postfix(ServiceWindowsPCView __instance)
            {
                try
                {
                    if (__instance == null || !Main.Settings.EnableMechAscension)
                        return;

                    EnsureMenuButtonCloned(__instance);
                    EnsureWindowViewMounted(__instance);
                }
                catch (Exception ex)
                {
                    Main.Error($"[MechServiceWindowPatches] ServiceWindowsPCView.Initialize Postfix 异常：{ex}");
                }
            }

            private static void EnsureMenuButtonCloned(ServiceWindowsPCView serviceView)
            {
                Transform top = serviceView.transform.Find("Background/Windows/ServiceWindowMenuPCView/Top");
                if (top == null)
                {
                    var menuView = FieldMenuView?.GetValue(serviceView) as ServiceWindowMenuPCView;
                    if (menuView != null)
                        top = menuView.transform.Find("Top");
                }
                if (top == null)
                    return;

                Transform existing = top.Find(MenuTabObjectName);
                Transform mythicTrans = top.Find("Mythic");
                Transform spellbookTrans = top.Find("Spellbook");

                GameObject tabGo;
                if (existing != null)
                {
                    tabGo = existing.gameObject;
                }
                else
                {
                    Transform template = spellbookTrans ?? mythicTrans;
                    if (template == null)
                        return;

                    tabGo = UnityEngine.Object.Instantiate(template.gameObject, top, false);
                    tabGo.name = MenuTabObjectName;
                    tabGo.transform.localScale = Vector3.one;

                    int targetSibling = mythicTrans != null
                        ? mythicTrans.GetSiblingIndex() + 1
                        : (spellbookTrans != null ? spellbookTrans.GetSiblingIndex() : top.childCount - 1);
                    tabGo.transform.SetSiblingIndex(targetSibling);

                    var le = tabGo.GetComponent<LayoutElement>();
                    if (le != null && le.minWidth < 125f)
                    {
                        le.minWidth = 125f;
                    }
                }

                // 确保神话页签与义体改造页签的分隔线都清晰可见，且 Close 始终居于最右侧
                mythicTrans?.Find("Separator")?.gameObject.SetActive(true);
                tabGo.transform.Find("Separator")?.gameObject.SetActive(true);
                top.Find("Close")?.SetAsLastSibling();

                var selector = top.GetComponent<ServiceWindowMenuSelectorPCView>();
                var tabEntityView = tabGo.GetComponent<ServiceWindowsMenuEntityPCView>();
                if (selector != null && tabEntityView != null && FieldMenuEntities != null)
                {
                    var menuEntities = FieldMenuEntities.GetValue(selector) as List<ServiceWindowsMenuEntityPCView>;
                    if (menuEntities != null)
                    {
                        menuEntities.RemoveAll(e => e == null);
                        if (IsServiceTabActive())
                        {
                            InsertMenuEntityAfterMythic(menuEntities, tabEntityView, mythicTrans);
                        }
                        else
                        {
                            menuEntities.Remove(tabEntityView);
                            tabGo.SetActive(false);
                        }
                    }
                }
            }

            private static void EnsureWindowViewMounted(ServiceWindowsPCView serviceView)
            {
                PruneDestroyedViews();
                for (int i = 0; i < RegisteredViews.Count; i++)
                {
                    if (ReferenceEquals(RegisteredViews[i].Owner, serviceView) && RegisteredViews[i].View != null)
                        return;
                }

                Transform windowsRoot = serviceView.transform.Find("Background/Windows") ?? serviceView.transform;
                Transform existing = windowsRoot.Find(WindowObjectName);

                MechAugmentWindowPCView view;
                if (existing != null)
                {
                    view = existing.GetComponent<MechAugmentWindowPCView>() ?? existing.gameObject.AddComponent<MechAugmentWindowPCView>();
                }
                else
                {
                    var go = new GameObject(WindowObjectName, typeof(RectTransform));
                    go.transform.SetParent(windowsRoot, false);
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    rt.localScale = Vector3.one;

                    // 排在顶栏菜单节点之前，绝不遮挡顶部菜单栏与关闭按钮
                    Transform menuTrans = windowsRoot.Find("ServiceWindowMenuPCView");
                    if (menuTrans != null)
                    {
                        go.transform.SetSiblingIndex(menuTrans.GetSiblingIndex());
                    }

                    view = go.AddComponent<MechAugmentWindowPCView>();
                }

                view.Initialize(serviceView);
                view.gameObject.SetActive(false);

                RegisteredViews.Add(new ViewBinding { Owner = serviceView, View = view });
            }
        }

        private static void InsertMenuEntityAfterMythic(
            List<ServiceWindowsMenuEntityPCView> menuEntities,
            ServiceWindowsMenuEntityPCView tabEntityView,
            Transform mythicTrans)
        {
            if (menuEntities == null || tabEntityView == null)
                return;

            menuEntities.Remove(tabEntityView);

            var mythicView = mythicTrans != null ? mythicTrans.GetComponent<ServiceWindowsMenuEntityPCView>() : null;
            int idx = -1;
            if (mythicView != null)
            {
                int mIdx = menuEntities.IndexOf(mythicView);
                if (mIdx >= 0)
                    idx = mIdx + 1;
            }

            if (idx < 0)
            {
                for (int i = 0; i < menuEntities.Count; i++)
                {
                    if (menuEntities[i] != null && string.Equals(menuEntities[i].name, "Mythic", StringComparison.OrdinalIgnoreCase))
                    {
                        idx = i + 1;
                        break;
                    }
                }
            }

            if (idx < 0)
            {
                for (int i = 0; i < menuEntities.Count; i++)
                {
                    if (menuEntities[i] != null && string.Equals(menuEntities[i].name, "Spellbook", StringComparison.OrdinalIgnoreCase))
                    {
                        idx = i;
                        break;
                    }
                }
            }

            if (idx >= 0 && idx <= menuEntities.Count)
                menuEntities.Insert(idx, tabEntityView);
            else
                menuEntities.Add(tabEntityView);
        }

        // =====================================================================
        // Patch 4：ServiceWindowMenuSelectorPCView.BindViewImplementation
        // =====================================================================
        [HarmonyPatch(typeof(ServiceWindowMenuSelectorPCView), "BindViewImplementation")]
        private static class ServiceWindowMenuSelectorPCView_BindViewImplementation_Patch
        {
            [HarmonyPrefix]
            private static void Prefix(ServiceWindowMenuSelectorPCView __instance)
            {
                try
                {
                    if (__instance == null || FieldMenuEntities == null)
                        return;

                    var selectorVm = PropSelectorViewModel?.GetValue(__instance) as SelectionGroupRadioVM<ServiceWindowsMenuEntityVM>;
                    if (selectorVm?.EntitiesCollection == null)
                        return;

                    var menuEntities = FieldMenuEntities.GetValue(__instance) as List<ServiceWindowsMenuEntityPCView>;
                    if (menuEntities == null)
                        return;

                    menuEntities.RemoveAll(e => e == null);

                    bool hasMechVm = false;
                    foreach (var item in selectorVm.EntitiesCollection)
                    {
                        if (item != null && item.ServiceWindowsType == MechServiceWindowType)
                        {
                            hasMechVm = true;
                            break;
                        }
                    }

                    Transform mechTrans = __instance.transform.Find(MenuTabObjectName);
                    var mechView = mechTrans != null ? mechTrans.GetComponent<ServiceWindowsMenuEntityPCView>() : null;
                    if (mechView == null)
                        return;

                    if (hasMechVm)
                    {
                        InsertMenuEntityAfterMythic(menuEntities, mechView, __instance.transform.Find("Mythic"));
                    }
                    else
                    {
                        menuEntities.Remove(mechView);
                        mechView.gameObject.SetActive(false);
                    }
                }
                catch (Exception ex)
                {
                    Main.Warning($"[MechServiceWindowPatches] BindViewImplementation Prefix 异常：{ex.Message}");
                }
            }

            [HarmonyPostfix]
            [HarmonyPriority(Priority.Last)]
            private static void Postfix(ServiceWindowMenuSelectorPCView __instance)
            {
                try
                {
                    if (__instance == null)
                        return;

                    var selectorVm = PropSelectorViewModel?.GetValue(__instance) as SelectionGroupRadioVM<ServiceWindowsMenuEntityVM>;
                    if (selectorVm?.EntitiesCollection == null)
                        return;

                    ServiceWindowsMenuEntityVM mechVm = null;
                    foreach (var item in selectorVm.EntitiesCollection)
                    {
                        if (item != null && item.ServiceWindowsType == MechServiceWindowType)
                        {
                            mechVm = item;
                            break;
                        }
                    }

                    Transform mechTrans = __instance.transform.Find(MenuTabObjectName);
                    var mechView = mechTrans != null ? mechTrans.GetComponent<ServiceWindowsMenuEntityPCView>() : null;
                    if (mechView != null)
                    {
                        if (mechVm == null)
                        {
                            mechView.gameObject.SetActive(false);
                        }
                        else
                        {
                            // 兜底校验：若被第三方 Mod 改变顺序导致未正确绑定，按类型精确重绑
                            var boundVm = PropEntityViewModel?.GetValue(mechView) as ServiceWindowsMenuEntityVM;
                            if (boundVm == null || boundVm.ServiceWindowsType != MechServiceWindowType)
                            {
                                mechView.Bind(mechVm);
                            }
                            mechView.gameObject.SetActive(true);
                            mechTrans.Find("Separator")?.gameObject.SetActive(true);
                        }
                    }

                    // 当义体改造页签激活且检测到 VisualAdjustments2（ServiceWindowsType = 50）时，
                    // 将 VA2 按钮移至顶栏正下方第二排右上角，避免 9 个页签挤爆第一排遮挡关闭按钮
                    if (mechVm != null)
                    {
                        RepositionVisualAdjustmentsTabToSecondRow(__instance);
                    }
                }
                catch (Exception ex)
                {
                    Main.Warning($"[MechServiceWindowPatches] BindViewImplementation Postfix 异常：{ex.Message}");
                }
            }

            private static void RepositionVisualAdjustmentsTabToSecondRow(ServiceWindowMenuSelectorPCView selector)
            {
                if (selector == null || FieldMenuEntities == null)
                    return;

                var menuEntities = FieldMenuEntities.GetValue(selector) as List<ServiceWindowsMenuEntityPCView>;
                if (menuEntities == null)
                    return;

                ServiceWindowsMenuEntityPCView va2View = null;
                for (int i = 0; i < menuEntities.Count; i++)
                {
                    var ev = menuEntities[i];
                    if (ev == null) continue;
                    var vm = PropEntityViewModel?.GetValue(ev) as ServiceWindowsMenuEntityVM;
                    if (vm != null && (int)vm.ServiceWindowsType == 50)
                    {
                        va2View = ev;
                        break;
                    }
                }

                if (va2View == null)
                    return;

                var va2Rt = va2View.GetComponent<RectTransform>();
                if (va2Rt == null)
                    return;

                // 脱离第一排 HorizontalLayoutGroup，使第一排 8 个页签居中对齐且不挡最右 X 按钮
                var le = va2View.GetComponent<LayoutElement>() ?? va2View.gameObject.AddComponent<LayoutElement>();
                le.ignoreLayout = true;

                // 精确定位于顶栏黑条正下方右上角第二排（紧贴顶栏下沿，位于关闭钮左侧，绝不遮挡正文）
                va2Rt.anchorMin = new Vector2(1f, 0f);
                va2Rt.anchorMax = new Vector2(1f, 0f);
                va2Rt.pivot = new Vector2(1f, 1f);
                va2Rt.sizeDelta = new Vector2(148f, 36f);
                va2Rt.anchoredPosition = new Vector2(-58f, 2f);
                va2Rt.localScale = Vector3.one;

                // 隐藏第一排末项 Map 右侧及 VA2 自身多余竖线分隔符
                va2View.transform.Find("Separator")?.gameObject.SetActive(false);
                selector.transform.Find("Map/Separator")?.gameObject.SetActive(false);
                selector.transform.Find("Close")?.SetAsLastSibling();

                // 为第二排 VISUAL 按钮补一层与原版顶栏一致的深黑金属小底板（确保浅金字高对比可读）
                EnsureVa2Row2Backdrop(va2View.transform);
            }

            private static void EnsureVa2Row2Backdrop(Transform va2Trans)
            {
                if (va2Trans == null)
                    return;

                const string bgName = "DCE_VA2Row2Backdrop";
                Transform existing = va2Trans.Find(bgName);
                if (existing != null)
                {
                    existing.SetAsFirstSibling();
                    return;
                }

                if (_va2Row2BgSprite == null || _va2Row2BgSprite.texture == null)
                {
                    const int w = 16;
                    const int h = 16;
                    var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    var fill = new Color(0.11f, 0.08f, 0.09f, 0.94f);
                    var edge = new Color(0.45f, 0.36f, 0.24f, 0.95f);
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            bool isBorder = x == 0 || x == w - 1 || y == 0;
                            tex.SetPixel(x, y, isBorder ? edge : fill);
                        }
                    }
                    tex.Apply(false, true);
                    tex.filterMode = FilterMode.Bilinear;
                    tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    _va2Row2BgSprite = Sprite.Create(
                        tex,
                        new Rect(0, 0, w, h),
                        new Vector2(0.5f, 0.5f),
                        100f,
                        0,
                        SpriteMeshType.FullRect,
                        new Vector4(3f, 3f, 3f, 2f));
                    _va2Row2BgSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
                }

                var bgGo = new GameObject(bgName, typeof(RectTransform), typeof(Image));
                bgGo.transform.SetParent(va2Trans, false);
                bgGo.transform.SetAsFirstSibling();

                var rt = bgGo.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(-4f, -2f);
                rt.offsetMax = new Vector2(4f, 0f);

                var img = bgGo.GetComponent<Image>();
                img.sprite = _va2Row2BgSprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
                img.raycastTarget = false;
            }
        }

        // =====================================================================
        // Patch 5：ServiceWindowsVM.OnSelectWindow / HideWindow / GetFullScreenUIType
        // =====================================================================
        [HarmonyPatch(typeof(ServiceWindowsVM), "OnSelectWindow")]
        private static class ServiceWindowsVM_OnSelectWindow_Patch
        {
            [HarmonyPostfix]
            private static void Postfix(ServiceWindowsVM __instance, ServiceWindowsType type)
            {
                try
                {
                    if (__instance == null)
                        return;

                    if (__instance.CurrentWindow == MechServiceWindowType)
                    {
                        ShowMatchingView(__instance);
                        try { UISoundController.Instance?.Play(UISoundType.JournalOpen); } catch { }
                    }
                    else
                    {
                        HideAllViews();
                    }
                }
                catch (Exception ex)
                {
                    Main.Error($"[MechServiceWindowPatches] OnSelectWindow Postfix 异常：{ex}");
                }
            }
        }

        [HarmonyPatch(typeof(ServiceWindowsVM), "HideWindow")]
        private static class ServiceWindowsVM_HideWindow_Patch
        {
            [HarmonyPostfix]
            private static void Postfix(ServiceWindowsType type)
            {
                try
                {
                    if (type == MechServiceWindowType || type == ServiceWindowsType.None)
                    {
                        HideAllViews();
                    }
                }
                catch (Exception ex)
                {
                    Main.Warning($"[MechServiceWindowPatches] HideWindow Postfix 异常：{ex.Message}");
                }
            }
        }

        [HarmonyPatch(typeof(ServiceWindowsVM), "GetFullScreenUIType")]
        private static class ServiceWindowsVM_GetFullScreenUIType_Patch
        {
            [HarmonyPostfix]
            private static void Postfix(ServiceWindowsType type, ref FullScreenUIType __result)
            {
                if (type == MechServiceWindowType)
                {
                    // 与角色面板一致：保持底部队友头像栏显示、启用主城后备队友切换，并由 UIGameModeHandler 拦截地图缩放/热键
                    __result = FullScreenUIType.CharacterScreen;
                }
            }
        }
    }
}
