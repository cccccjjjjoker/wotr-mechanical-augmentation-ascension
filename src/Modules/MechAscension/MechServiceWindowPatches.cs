using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using DCE.Core;
using HarmonyLib;
using Kingmaker;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Localization;
using Kingmaker.Localization.Shared;
using Kingmaker.PubSubSystem;
using Kingmaker.UI;
using Kingmaker.UI.Common;
using Kingmaker.UI.FullScreenUITypes;
using Kingmaker.UI.MVVM._PCView.ServiceWindows;
using Kingmaker.UI.MVVM._VM.ServiceWindows;
using Kingmaker.UI.MVVM._VM.ServiceWindows.Menu;
using Owlcat.Runtime.UI.SelectionGroup;
using TMPro;
using UnityEngine;
using UnityModManagerNet;
using Tab = Kingmaker.UI.MVVM._PCView.ServiceWindows.Menu.ServiceWindowsMenuEntityPCView;
using Selector = Kingmaker.UI.MVVM._PCView.ServiceWindows.Menu.ServiceWindowMenuSelectorPCView;
using Item = Kingmaker.UI.MVVM._VM.ServiceWindows.Menu.ServiceWindowsMenuEntityVM;
using Menu = Kingmaker.UI.MVVM._VM.ServiceWindows.Menu.ServiceWindowsMenuVM;

namespace DCE.Modules.MechAscension
{
    [HarmonyPatch]
    public static class MechServiceWindowPatches
    {
        internal const string Key = "dce.mech";
        internal const string MenuTabObjectName = "DCE_MechAugmentTab";
        internal const string WindowObjectName = "DCE_MechAugmentWindowPCView";
        private static readonly MethodInfo Add = AccessTools.Method(typeof(Menu),"AddDisposable",new[]{typeof(IDisposable)});
        private static readonly ConditionalWeakTable<Menu,Item> Owned = new ConditionalWeakTable<Menu,Item>();
        private static readonly ConditionalWeakTable<Item,Menu> Owners = new ConditionalWeakTable<Item,Menu>();
        private static readonly ConditionalWeakTable<Menu,ServiceWindowsPCView> Views = new ConditionalWeakTable<Menu,ServiceWindowsPCView>();
        private static bool patched, connected, opening;
        private static Action openHosted;
        private static int requestedTab = -1;
        private static MechAugmentWindowPCView visible;
        private static ServiceWindowsVM visibleOwner;
        private static ServiceWindowsType activeType;
        public static bool IsWindowOpen => visible != null && visible.IsShowing;
        internal static bool IsServiceTabActive() => Main.Enabled && Main.Settings != null &&
            Main.Settings.EnableMechAscension && Main.Settings.EnableMechServiceTab;

        public static void EnsurePatched()
        {
            if (patched) return;
            const string owner = "DCE.MechServiceWindow";
            var harmony = new Harmony(owner);
            try
            {
                harmony.CreateClassProcessor(typeof(MechServiceWindowPatches)).Patch();
                patched = true;
            }
            catch (Exception ex)
            {
                harmony.UnpatchAll(owner);
                Main.Error("Service window patch failed: "+ex);
            }
        }

        private static string Title() => LocalizationManager.CurrentLocale == Locale.zhCN ? "义体改造" : "Augments";

        // Resolve once after UMM startup, so neither load order nor a missing DLL
        // introduces a hard dependency. The optional API uses only game/BCL types.
        internal static Action Connect(Type api)
        {
            var register = api?.GetMethod("RegisterHosted",BindingFlags.Public|BindingFlags.Static,null,
                new[]{typeof(string),typeof(Func<string>),typeof(Func<bool>),typeof(Action<RectTransform>),
                    typeof(Action<RectTransform>),typeof(int),typeof(Func<Sprite>)},null);
            if (register == null || register.ReturnType != typeof(Action)) return null;
            return (Action)register.Invoke(null,new object[]{Key,(Func<string>)Title,(Func<bool>)IsServiceTabActive,
                (Action<RectTransform>)RefreshHosted,(Action<RectTransform>)CloseHosted,30,
                (Func<Sprite>)(()=>IconLoader.Load(IconLoader.IconNames.ImplantSystem))});
        }

        [HarmonyPrefix, HarmonyPriority(Priority.First), HarmonyPatch(typeof(Menu),"CreateEntities")]
        private static void ChooseMode()
        {
            if (connected) return;
            connected = true;
            try
            {
                var entry = UnityModManager.FindMod("WotRServiceBar");
                if (entry?.Active == true)
                    openHosted = Connect(entry.Assembly?.GetType("WotRServiceBar.ServiceBar"));
            }
            catch (Exception ex) { Main.Warning("Service Bar unavailable: "+ex.GetBaseException().Message); }
            Main.Log($"DCE {Main.ModEntry.Info.Version}: " + (openHosted == null ? "standalone menu" : "Service Bar hosted page dce.mech"));
        }

        public static void OpenServiceWindow(UnitEntityData preferredUnit = null, int initialSubTab = -1)
        {
            if (!patched || !Main.Enabled || !Main.Settings.EnableMechAscension) return;
            try
            {
                ChooseMode();
                bool wasDisabled = !Main.Settings.EnableMechServiceTab;
                Main.Settings.EnableMechServiceTab = true;
                if (preferredUnit != null && !preferredUnit.IsPet)
                    Game.Instance?.SelectionCharacter?.SetSelected(preferredUnit);
                if (IsWindowOpen)
                {
                    visible.SelectSubTabAndRefresh(initialSubTab);
                    return;
                }
                if (wasDisabled)
                    EventBus.RaiseEvent<INewServiceWindowUIHandler>(h=>h.HandleCloseAll());
                requestedTab = initialSubTab;
                if (openHosted != null) openHosted();
                else
                {
                    opening = true;
                    EventBus.RaiseEvent<INewServiceWindowUIHandler>(h=>h.HandleOpenWindowOfType((ServiceWindowsType)MechMenuRoute.Preferred));
                }
            }
            catch(Exception ex) { Main.Error("Open augmentation window: "+ex); }
            finally { opening = false; requestedTab = -1; }
        }

        public static void CloseServiceWindow()
        {
            if (!IsWindowOpen) return;
            try { EventBus.RaiseEvent<INewServiceWindowUIHandler>(h=>h.HandleCloseAll()); }
            finally { HideVisible(); }
        }

        private static void HideVisible()
        {
            var old = visible;
            visible = null;
            visibleOwner = null;
            if (old != null) old.HideWindow();
        }

        private static void Display(RectTransform parent,ServiceWindowsPCView owner,bool hosted)
        {
            if (parent == null || owner == null || !IsServiceTabActive()) return;
            var view = parent.Find(WindowObjectName)?.GetComponent<MechAugmentWindowPCView>();
            if (view != null && view.IsShowing)
            {
                if (hosted) view.RefreshHostedUnit();
                return;
            }
            HideVisible();
            if (view == null)
            {
                var go = new GameObject(WindowObjectName,typeof(RectTransform));
                go.SetActive(false);
                var rt = (RectTransform)go.transform;
                rt.SetParent(parent,false);
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                var menu = hosted ? null : parent.Find("ServiceWindowMenuPCView");
                if (menu != null) rt.SetSiblingIndex(menu.GetSiblingIndex());
                view = go.AddComponent<MechAugmentWindowPCView>();
                try { view.Initialize(owner,hosted); }
                catch { go.name += "_Failed"; UnityEngine.Object.Destroy(go); throw; }
            }
            visible = view;
            visibleOwner = owner.GetViewModel() as ServiceWindowsVM;
            try { view.ShowWindow(requestedTab); }
            catch { HideVisible(); throw; }
            try { UISoundController.Instance?.Play(UISoundType.JournalOpen); }
            catch(Exception ex) { Main.Warning(ex.Message); }
        }

        private static void RefreshHosted(RectTransform root) =>
            Display(root,root.GetComponentInParent<ServiceWindowsPCView>(true),true);

        private static void CloseHosted(RectTransform root)
        {
            if (visible != null && visible.transform.parent == root) HideVisible();
        }

        // Standalone. Never register a second entity when the framework owns this page.
        [HarmonyPostfix, HarmonyPriority(Priority.Last), HarmonyPatch(typeof(Menu),"CreateEntities")]
        private static void AddStandalone(Menu __instance, List<Item> ___m_EntitiesList)
        {
            if (openHosted != null || !IsServiceTabActive() || Owned.TryGetValue(__instance,out _)) return;
            var ids = ___m_EntitiesList.Select(e=>(int)e.ServiceWindowsType).ToList();
            int slot = MechMenuRoute.Allocate(ids);
            var item = new Item((ServiceWindowsType)slot);
            Add.Invoke(__instance,new object[]{item});
            Owned.Add(__instance,item);
            Owners.Add(item,__instance);
            ___m_EntitiesList.Insert(MechMenuRoute.InsertAt(ids),item);
        }

        [HarmonyPrefix, HarmonyPatch(typeof(Menu),"SelectWindow")]
        private static bool RouteRequest(Menu __instance,ref ServiceWindowsType type)
        {
            if (!opening || (int)type != MechMenuRoute.Preferred) return true;
            if (!Owned.TryGetValue(__instance,out var item)) return false;
            type = item.ServiceWindowsType;
            return true;
        }

        // Insert only our own control at its model index. Other buttons are never
        // rebound, moved to another row or used as an alias for this page.
        [HarmonyPrefix, HarmonyPriority(Priority.Last), HarmonyPatch(typeof(Selector),"BindViewImplementation")]
        private static void InsertOwnButton(Selector __instance, ref List<Tab> ___m_MenuEntities, out List<Tab> __state)
        {
            __state = null;
            if (openHosted != null || !(__instance.GetViewModel() is SelectionGroupRadioVM<Item> group)) return;
            var top = __instance.transform;
            var tab = top.Find(MenuTabObjectName)?.GetComponent<Tab>();
            if (tab != null) tab.gameObject.SetActive(false);
            var own = group.EntitiesCollection.FirstOrDefault(e=>e!=null && Owners.TryGetValue(e,out _));
            if (own==null || !Owners.TryGetValue(own,out var menu)) return;
            var owner = top.GetComponentInParent<ServiceWindowsPCView>(true);
            if (owner == null) return;
            var ids = group.EntitiesCollection.Select(e=>(int)e.ServiceWindowsType).ToList();
            if (tab == null)
            {
                var source = top.Find("Spellbook") ?? top.Find("Mythic");
                if (source == null) return;
                tab = UnityEngine.Object.Instantiate(source.GetComponent<Tab>(),top,false);
                tab.name = MenuTabObjectName;
                tab.gameObject.SetActive(false);
                var mythic = top.Find("Mythic");
                tab.transform.SetSiblingIndex(mythic != null ? mythic.GetSiblingIndex()+1 : source.GetSiblingIndex());
            }
            int index = MechMenuRoute.VisibleIndex(ids,(int)own.ServiceWindowsType);
            var views = ___m_MenuEntities.Where(x=>x!=null && x!=tab).ToList();
            if (!ids.Contains((int)ServiceWindowsType.LocalMap))
            {
                var map = top.Find("Map")?.GetComponent<Tab>();
                if (map != null && views.Remove(map)) map.gameObject.SetActive(false);
            }
            views.Insert(Math.Min(index,views.Count),tab);
            Views.Remove(menu);
            Views.Add(menu,owner);
            __state = ___m_MenuEntities;
            ___m_MenuEntities = views;
        }

        [HarmonyFinalizer, HarmonyPatch(typeof(Selector),"BindViewImplementation")]
        private static void RestoreList(ref List<Tab> ___m_MenuEntities,List<Tab> __state)
        {
            if (__state!=null) ___m_MenuEntities=__state;
        }

        [HarmonyPostfix,HarmonyPatch(typeof(Tab),"BindViewImplementation")]
        private static void Label(Tab __instance,TextMeshProUGUI ___m_Label)
        {
            if (__instance.GetViewModel() is Item item && Owners.TryGetValue(item,out _))
                ___m_Label.text=Title();
        }

        [HarmonyPostfix,HarmonyPatch(typeof(ServiceWindowsVM),"OnSelectWindow")]
        private static void Selected(ServiceWindowsVM __instance)
        {
            if (openHosted != null) return;
            var menu = __instance.ServiceWindowsMenuVM.Value;
            if (menu==null || !Owned.TryGetValue(menu,out var item) || item.ServiceWindowsType!=__instance.CurrentWindow ||
                !Views.TryGetValue(menu,out var owner) || owner==null || !ReferenceEquals(owner.GetViewModel(),__instance)) return;
            try { Display(owner.transform.Find("Background/Windows") as RectTransform,owner,false); }
            catch(Exception ex) { Main.Error("Show augmentation window: "+ex); }
        }

        [HarmonyPrefix,HarmonyPatch(typeof(ServiceWindowsVM),"ShowWindow")]
        private static void BeforeShow(ServiceWindowsVM __instance, ServiceWindowsType type)
        {
            if (openHosted!=null) return;
            var menu = __instance.ServiceWindowsMenuVM.Value;
            activeType = menu!=null && Owned.TryGetValue(menu,out var item) && item.ServiceWindowsType==type
                ? type : ServiceWindowsType.None;
        }

        [HarmonyPostfix,HarmonyPatch(typeof(ServiceWindowsVM),"HideWindow")]
        private static void Hidden(ServiceWindowsVM __instance)
        {
            if (openHosted==null && ReferenceEquals(__instance,visibleOwner)) HideVisible();
        }

        [HarmonyPostfix,HarmonyPatch(typeof(ServiceWindowsVM),"GetFullScreenUIType")]
        private static void Screen(ServiceWindowsType type,ref FullScreenUIType __result)
        {
            if (activeType!=ServiceWindowsType.None && type==activeType && __result==FullScreenUIType.Unknown)
                __result=FullScreenUIType.SpellBook;
        }
    }
}
