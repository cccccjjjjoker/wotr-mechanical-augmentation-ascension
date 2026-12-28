using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Kingmaker;
using Kingmaker.Blueprints.Classes;
using Kingmaker.Blueprints.Classes.Selection;
using Kingmaker.Blueprints.Classes.Spells;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.Enums;
using Kingmaker.UI;
using Kingmaker.UI.MVVM._PCView.ServiceWindows;
using Kingmaker.UI.MVVM._PCView.ServiceWindows.CharacterInfo.Sections.NameAndPortrait;
using Kingmaker.UnitLogic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using DCE.Core;

namespace DCE.Modules.MechAscension
{
    /// <summary>
    /// 机械飞升原生羊皮纸三栏 UGUI 视图（挂载于 ServiceWindowsPCView/Background/Windows 下）。
    ///
    /// v0.5 原版羊皮纸典籍美学重构：
    /// - 零每帧 Update / LateUpdate / OnGUI 开销：全部由 UGUI 点击事件、输入框变化与 SelectedUnit 订阅驱动；
    /// - 通透露出游戏原生羊皮纸底纹，靠古典细线、原版竖幅绿金肖像框、雕花金属图标框与酒红渐变选中横条分层；
    /// - 按钮直接复用游戏原版按钮 Sprite 与原版暗铁紫灰/暗金配色，彻底消除现代扁平色块违和感；
    /// - 100% 复用原版底部队友头像栏（支持 MorePartySlots 8/12 人队与主城后备队友），动物伙伴自动回退。
    /// </summary>
    public sealed class MechAugmentWindowPCView : MonoBehaviour
    {
        // =====================================================================
        // 原版羊皮纸典籍配色表（通透羊皮纸底 + 原版金属暗紫灰按钮 + 古典酒红选中条）
        // =====================================================================
        private static readonly Color ColTransparent = new Color(0f, 0f, 0f, 0f);
        private static readonly Color ColDialogParchment = new Color(0.92f, 0.87f, 0.77f, 0.98f);
        private static readonly Color ColOuterFrame = ColTransparent;
        private static readonly Color ColColumnBg = ColTransparent;
        private static readonly Color ColCardNormal = new Color(0.60f, 0.50f, 0.36f, 0.06f);
        private static readonly Color ColCardHover = new Color(0.46f, 0.33f, 0.24f, 0.14f);
        private static readonly Color ColCardSelected = new Color(0.42f, 0.20f, 0.27f, 0.48f);
        private static readonly Color ColSubPanelBg = new Color(0.56f, 0.46f, 0.34f, 0.08f);
        private static readonly Color ColBorderBronze = new Color(0.42f, 0.31f, 0.20f, 0.85f);
        private static readonly Color ColHairline = new Color(0.38f, 0.27f, 0.18f, 0.52f);
        private static readonly Color ColAccentCrimson = new Color(0.44f, 0.18f, 0.24f, 0.95f);

        // 原版风格按钮色（对齐原版「法术书」「菲尼安」暗灰紫金属浮雕按钮）
        private static readonly Color ColBtnPrimary = new Color(0.24f, 0.20f, 0.26f, 0.96f);
        private static readonly Color ColBtnPrimaryHover = new Color(0.33f, 0.27f, 0.36f, 1.00f);
        private static readonly Color ColBtnPrimaryPress = new Color(0.17f, 0.14f, 0.19f, 1.00f);
        private static readonly Color ColBtnPrimaryDisabled = new Color(0.40f, 0.37f, 0.35f, 0.72f);
        private static readonly Color ColBtnDisabled = new Color(0.58f, 0.52f, 0.45f, 0.45f);
        private static readonly Color ColBtnSecondary = new Color(0.64f, 0.56f, 0.45f, 0.18f);
        private static readonly Color ColBtnSecondaryHover = new Color(0.54f, 0.43f, 0.34f, 0.30f);

        private static readonly Color ColTabActive = new Color(0.37f, 0.18f, 0.25f, 0.94f);
        private static readonly Color ColTabInactive = new Color(0.62f, 0.54f, 0.43f, 0.14f);

        private static readonly Color ColTextTitle = new Color(0.36f, 0.12f, 0.12f, 1.00f);
        private static readonly Color ColTextBody = new Color(0.16f, 0.10f, 0.06f, 1.00f);
        private static readonly Color ColTextMuted = new Color(0.36f, 0.27f, 0.18f, 1.00f);
        private static readonly Color ColTextLight = new Color(0.95f, 0.90f, 0.78f, 1.00f);

        // 克制的原版古铜印章与文字色（彻底取消浅天蓝塑料块）
        private static readonly Color ColBadgeDoneBg = new Color(0.24f, 0.40f, 0.22f, 0.12f);
        private static readonly Color ColBadgeDoneFg = new Color(0.15f, 0.38f, 0.15f, 1.00f);
        private static readonly Color ColBadgeReadyBg = new Color(0.54f, 0.42f, 0.26f, 0.18f);
        private static readonly Color ColBadgeReadyFg = new Color(0.34f, 0.19f, 0.08f, 1.00f);
        private static readonly Color ColBadgePendingBg = new Color(0.56f, 0.22f, 0.12f, 0.16f);
        private static readonly Color ColBadgePendingFg = new Color(0.52f, 0.16f, 0.07f, 1.00f);
        private static readonly Color ColBadgeLockedBg = ColTransparent;
        private static readonly Color ColBadgeLockedFg = new Color(0.45f, 0.38f, 0.31f, 0.88f);

        private static readonly Color ColStatusSuccessBg = new Color(0.26f, 0.42f, 0.24f, 0.12f);
        private static readonly Color ColStatusErrorBg = new Color(0.56f, 0.20f, 0.14f, 0.15f);
        private static readonly Color ColStatusInfoBg = new Color(0.52f, 0.43f, 0.31f, 0.09f);

        private static readonly string[] SubTabTitles =
        {
            "阶层校准",
            "核心系统",
            "天陨铁锻体",
            "赛博植入物",
            "终极与延伸"
        };

        private static readonly (int FilterId, string Label)[] RoleFilters =
        {
            (0, "全部"),
            (1, "施法"),
            (2, "近战"),
            (3, "远程"),
            (4, "前排"),
            (5, "科技")
        };

        // 静态共享古典 9-slice / 渐变贴图与原版资产缓存（DontUnloadUnusedAsset，防切图销毁）
        private static Sprite _borderSprite;
        private static Sprite _solidSprite;
        private static Sprite _selectionGradientSprite;
        private static Sprite _ornateIconFrameSprite;
        private static Sprite _ornatePortraitFallbackSprite;
        private static Sprite _hairlineHSprite;
        private static Sprite _hairlineVSprite;

        private static Sprite _vanillaPortraitBorderSprite;
        private static Sprite _vanillaPrimaryBtnSprite;
        private static Image.Type _vanillaPrimaryBtnType = Image.Type.Sliced;
        private static Color _vanillaPrimaryBtnBaseTint = Color.white;
        private static bool _hasVanillaPrimaryBtn;

        private static readonly FieldInfo FieldDefaultPortraitBorder =
            AccessTools.Field(typeof(CharInfoNameAndPortraitPCView), "m_DefaultPortraitBorder");
        private static readonly FieldInfo FieldPortraitBorderImg =
            AccessTools.Field(typeof(CharInfoNameAndPortraitPCView), "m_PortraitBorder");

        private bool _initialized;
        private TMP_FontAsset _font;
        private IDisposable _unitSub;

        // 当前状态
        private UnitEntityData _currentUnit;
        private string _petNoticeText = string.Empty;
        private SurgeryChannel _selectedChannel = SurgeryChannel.ScholarCheck;
        private int _selectedSubTab;
        private int _selectedRoleFilter;
        private string _selectedItemKey = string.Empty;

        // 自选子项交互状态
        private int _activeSubChoiceSlot = 1;
        private string _pendingChoiceKey = string.Empty;
        private string _weaponSearchQuery = string.Empty;

        // 底部状态消息
        private string _statusText = string.Empty;
        private int _statusKind; // 0=提示, 1=成功, 2=失败

        // 核心 UI 引用
        private RectTransform _leftPetBanner;
        private TextMeshProUGUI _leftPetBannerText;
        private Image _portraitImage;
        private TextMeshProUGUI _unitNameText;
        private TextMeshProUGUI _unitClassText;
        private TextMeshProUGUI _unitTierText;
        private TextMeshProUGUI _summarySkymetalText;
        private TextMeshProUGUI _summaryImplantText;
        private TextMeshProUGUI _summarySynergyText;
        private TextMeshProUGUI _summaryPendingText;
        private Button _summaryPendingBtn;
        private Transform _channelContainer;

        private readonly List<Button> _subTabButtons = new List<Button>(5);
        private readonly List<Image> _subTabButtonImages = new List<Image>(5);
        private readonly List<TextMeshProUGUI> _subTabButtonLabels = new List<TextMeshProUGUI>(5);
        private GameObject _roleFilterBar;
        private readonly List<Button> _roleFilterButtons = new List<Button>(6);
        private readonly List<Image> _roleFilterImages = new List<Image>(6);
        private readonly List<TextMeshProUGUI> _roleFilterLabels = new List<TextMeshProUGUI>(6);
        private ScrollRect _listScrollRect;
        private RectTransform _listContent;

        private Image _detailIcon;
        private TextMeshProUGUI _detailTitle;
        private TextMeshProUGUI _detailSubtitle;
        private Image _detailBadgeBg;
        private TextMeshProUGUI _detailBadgeText;
        private ScrollRect _detailDescScrollRect;
        private TextMeshProUGUI _detailDescText;
        private RectTransform _detailActionContainer;

        private Image _statusBarBg;
        private TextMeshProUGUI _statusBarText;
        private Button _statusClearBtn;

        private GameObject _toolsOverlay;
        private RectTransform _toolsCredentialList;
        private TextMeshProUGUI _toolsResetUnitBtnLabel;

        public bool IsShowing { get; private set; }
        private bool _hosted;

        // =====================================================================
        // 初始化与显隐生命周期
        // =====================================================================
        public void Initialize(ServiceWindowsPCView owner) => Initialize(owner, false);

        internal void Initialize(ServiceWindowsPCView owner, bool hosted)
        {
            if (_initialized)
                return;

            _hosted = hosted;
            EnsureSharedSprites();
            ResolveVanillaVisualAssets(owner);
            _font = ResolveGameFont(owner);
            BuildHierarchy();
            _initialized = true;
        }

        public void ShowWindow(int initialSubTab = -1)
        {
            if (!_initialized)
                return;

            if (initialSubTab >= 0 && initialSubTab < SubTabTitles.Length)
            {
                _selectedSubTab = initialSubTab;
                _selectedItemKey = string.Empty;
                _pendingChoiceKey = string.Empty;
            }

            IsShowing = true;
            gameObject.SetActive(true);
            SetToolsOverlayVisible(false);

            if (!_hosted) SubscribeSelection();
            ResolveCurrentUnitFromSelection();
            RefreshAll(resetListScroll: initialSubTab >= 0);
        }

        public void SelectSubTabAndRefresh(int initialSubTab)
        {
            if (!IsShowing)
                return;

            if (initialSubTab >= 0 && initialSubTab < SubTabTitles.Length)
            {
                _selectedSubTab = initialSubTab;
                _selectedItemKey = string.Empty;
                _pendingChoiceKey = string.Empty;
            }

            ResolveCurrentUnitFromSelection();
            RefreshAll(resetListScroll: initialSubTab >= 0);
        }

        public void HideWindow()
        {
            _unitSub?.Dispose();
            _unitSub = null;
            IsShowing = false;
            SetToolsOverlayVisible(false);
            if (gameObject != null && gameObject.activeSelf)
                gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            _unitSub?.Dispose();
            _unitSub = null;
            IsShowing = false;
        }

        private void OnDestroy()
        {
            _unitSub?.Dispose();
            _unitSub = null;
            IsShowing = false;
        }

        internal void RefreshHostedUnit()
        {
            if (!IsShowing || !_hosted) return;
            ResolveCurrentUnitFromSelection();
            _pendingChoiceKey = string.Empty;
            RefreshAll(resetListScroll: false);
        }

        private void SubscribeSelection()
        {
            _unitSub?.Dispose();
            _unitSub = null;

            var selProp = Game.Instance?.SelectionCharacter?.SelectedUnit;
            if (selProp != null)
            {
                _unitSub = selProp.Subscribe(OnSelectedUnitChanged);
            }
        }

        private void OnSelectedUnitChanged(UnitReference unitRef)
        {
            if (!IsShowing)
                return;

            ApplyCandidateUnit(unitRef.Value);
            _pendingChoiceKey = string.Empty;
            RefreshAll(resetListScroll: false);
        }

        private void ResolveCurrentUnitFromSelection()
        {
            UnitEntityData candidate = null;
            var sel = Game.Instance?.SelectionCharacter;
            if (sel != null)
            {
                candidate = sel.SelectedUnit.Value.Value ?? sel.CurrentSelectedCharacter;
            }
            ApplyCandidateUnit(candidate);
        }

        private void ApplyCandidateUnit(UnitEntityData candidate)
        {
            var main = Game.Instance?.Player?.MainCharacter.Value;
            _petNoticeText = string.Empty;

            if (candidate == null)
            {
                _currentUnit = main;
                return;
            }

            if (candidate.IsPet)
            {
                var owner = candidate.Master;
                if (owner != null && !owner.IsPet)
                {
                    _currentUnit = owner;
                    _petNoticeText = $"动物伙伴无法接受义体改造，已为您展示 {owner.CharacterName} 的档案。";
                }
                else
                {
                    _currentUnit = main;
                    _petNoticeText = "动物伙伴无法接受义体改造，已自动切换为主角档案。";
                }
                return;
            }

            _currentUnit = candidate;
        }

        // =====================================================================
        // 静态共享贴图与字体提取
        // =====================================================================
        private static void EnsureSharedSprites()
        {
            if (_solidSprite == null || _solidSprite.texture == null)
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var cols = new Color[16];
                for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                tex.SetPixels(cols);
                tex.Apply(false, true);
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _solidSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100f);
                _solidSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }

            if (_borderSprite == null || _borderSprite.texture == null)
            {
                const int size = 16;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var borderCol = new Color(0.45f, 0.34f, 0.23f, 0.85f);
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        bool isEdge = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                        bool isCorner = (x == 0 || x == size - 1) && (y == 0 || y == size - 1);
                        if (isCorner)
                            tex.SetPixel(x, y, new Color(borderCol.r, borderCol.g, borderCol.b, 0.40f));
                        else if (isEdge)
                            tex.SetPixel(x, y, borderCol);
                        else
                            tex.SetPixel(x, y, Color.white);
                    }
                }
                tex.Apply(false, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _borderSprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, size, size),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect,
                    new Vector4(3f, 3f, 3f, 3f));
                _borderSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }

            if (_selectionGradientSprite == null || _selectionGradientSprite.texture == null)
            {
                const int w = 64;
                const int h = 8;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int y = 0; y < h; y++)
                {
                    bool isTopBottom = (y == 0 || y == h - 1);
                    for (int x = 0; x < w; x++)
                    {
                        float t = x / (float)(w - 1);
                        // 左浓右淡优雅渐变（对齐原版神话道途页酒红选中条）
                        float alpha = Mathf.Pow(1f - t * 0.88f, 1.15f);
                        if (isTopBottom) alpha *= 0.72f;
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
                    }
                }
                tex.Apply(false, true);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.filterMode = FilterMode.Bilinear;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _selectionGradientSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
                _selectionGradientSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }

            if (_ornateIconFrameSprite == null || _ornateIconFrameSprite.texture == null)
            {
                const int s = 32;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
                var darkIron = new Color(0.16f, 0.13f, 0.12f, 0.98f);
                var bronze = new Color(0.56f, 0.44f, 0.27f, 0.98f);
                var gold = new Color(0.76f, 0.63f, 0.39f, 1.00f);
                var innerDark = new Color(0.11f, 0.09f, 0.09f, 0.92f);
                for (int y = 0; y < s; y++)
                {
                    for (int x = 0; x < s; x++)
                    {
                        int d = Mathf.Min(Mathf.Min(x, s - 1 - x), Mathf.Min(y, s - 1 - y));
                        bool cornerRivet = (x <= 3 || x >= s - 4) && (y <= 3 || y >= s - 4);
                        if (d == 0)
                            tex.SetPixel(x, y, darkIron);
                        else if (d == 1)
                            tex.SetPixel(x, y, cornerRivet ? gold : bronze);
                        else if (d == 2)
                            tex.SetPixel(x, y, cornerRivet ? bronze : darkIron);
                        else if (d == 3)
                            tex.SetPixel(x, y, cornerRivet ? gold : innerDark);
                        else
                            tex.SetPixel(x, y, new Color(0.10f, 0.08f, 0.08f, 0.18f));
                    }
                }
                tex.Apply(false, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _ornateIconFrameSprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, s, s),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect,
                    new Vector4(6f, 6f, 6f, 6f));
                _ornateIconFrameSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }

            if (_ornatePortraitFallbackSprite == null || _ornatePortraitFallbackSprite.texture == null)
            {
                const int s = 32;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
                var jadeIron = new Color(0.22f, 0.32f, 0.30f, 0.98f);
                var darkEdge = new Color(0.14f, 0.16f, 0.15f, 0.98f);
                var antiqueGold = new Color(0.70f, 0.58f, 0.36f, 1.00f);
                for (int y = 0; y < s; y++)
                {
                    for (int x = 0; x < s; x++)
                    {
                        int d = Mathf.Min(Mathf.Min(x, s - 1 - x), Mathf.Min(y, s - 1 - y));
                        bool corner = (x <= 4 || x >= s - 5) && (y <= 4 || y >= s - 5);
                        if (d == 0) tex.SetPixel(x, y, darkEdge);
                        else if (d == 1 || d == 2) tex.SetPixel(x, y, corner ? antiqueGold : jadeIron);
                        else if (d == 3) tex.SetPixel(x, y, antiqueGold);
                        else if (d == 4) tex.SetPixel(x, y, darkEdge);
                        else tex.SetPixel(x, y, ColTransparent);
                    }
                }
                tex.Apply(false, true);
                tex.filterMode = FilterMode.Bilinear;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _ornatePortraitFallbackSprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, s, s),
                    new Vector2(0.5f, 0.5f),
                    100f,
                    0,
                    SpriteMeshType.FullRect,
                    new Vector4(7f, 7f, 7f, 7f));
                _ornatePortraitFallbackSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }

            if (_hairlineHSprite == null || _hairlineHSprite.texture == null)
            {
                const int w = 64;
                const int h = 2;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        float dist = Mathf.Abs((x / (float)(w - 1)) * 2f - 1f);
                        float alpha = Mathf.Clamp01(1f - Mathf.Pow(dist, 2.2f));
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
                tex.Apply(false, true);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _hairlineHSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
                _hairlineHSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }

            if (_hairlineVSprite == null || _hairlineVSprite.texture == null)
            {
                const int w = 2;
                const int h = 64;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int y = 0; y < h; y++)
                {
                    float dist = Mathf.Abs((y / (float)(h - 1)) * 2f - 1f);
                    float alpha = Mathf.Clamp01(1f - Mathf.Pow(dist, 2.2f));
                    for (int x = 0; x < w; x++)
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
                tex.Apply(false, true);
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                _hairlineVSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
                _hairlineVSprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            }
        }

        /// <summary>
        /// 运行时从游戏原生 ServiceWindowsPCView 一次性提取原版肖像雕花框与原版按钮材质/配色，
        /// 100% 融入原版风格，无任何外置 Bundle 依赖。
        /// </summary>
        private static void ResolveVanillaVisualAssets(ServiceWindowsPCView owner)
        {
            if (owner == null)
                return;

            try
            {
                if (_vanillaPortraitBorderSprite == null)
                {
                    var nameAndPortrait = owner.GetComponentInChildren<CharInfoNameAndPortraitPCView>(true);
                    if (nameAndPortrait != null)
                    {
                        var defBorder = FieldDefaultPortraitBorder?.GetValue(nameAndPortrait) as Sprite;
                        var imgBorder = FieldPortraitBorderImg?.GetValue(nameAndPortrait) as Image;
                        _vanillaPortraitBorderSprite = defBorder ?? imgBorder?.sprite;
                    }
                }
            }
            catch { }

            try
            {
                if (!_hasVanillaPrimaryBtn || _vanillaPrimaryBtnSprite == null)
                {
                    // 优先复用原版背包「菲尼安」或神话页「法术书」原生金属暗色浮雕按钮贴图
                    Transform btnTrans =
                        owner.transform.Find("Background/Windows/InventoryPCView/Inventory/SmartItemButton/FrameImage/Button") ??
                        owner.transform.Find("Background/Windows/MythicInfoPCView/MainContainer/LeftBlock/SpellbookButton");

                    Image btnImg = btnTrans != null ? btnTrans.GetComponent<Image>() : null;
                    if (btnImg == null && btnTrans != null)
                        btnImg = btnTrans.GetComponentInChildren<Image>(true);

                    if (btnImg != null && btnImg.sprite != null)
                    {
                        _vanillaPrimaryBtnSprite = btnImg.sprite;
                        _vanillaPrimaryBtnType = btnImg.type;
                        _vanillaPrimaryBtnBaseTint = btnImg.color;
                        _hasVanillaPrimaryBtn = true;
                    }
                }
            }
            catch { }
        }

        private static TMP_FontAsset ResolveGameFont(ServiceWindowsPCView owner)
        {
            if (owner != null)
            {
                var menuTrans = owner.transform.Find("Background/Windows/ServiceWindowMenuPCView");
                if (menuTrans != null)
                {
                    var menuTexts = menuTrans.GetComponentsInChildren<TextMeshProUGUI>(true);
                    for (int i = 0; i < menuTexts.Length; i++)
                    {
                        if (menuTexts[i] != null && menuTexts[i].font != null)
                            return menuTexts[i].font;
                    }
                }

                var allTexts = owner.GetComponentsInChildren<TextMeshProUGUI>(true);
                for (int i = 0; i < allTexts.Length; i++)
                {
                    if (allTexts[i] != null && allTexts[i].font != null)
                        return allTexts[i].font;
                }
            }

            return TMP_Settings.defaultFontAsset;
        }

        // =====================================================================
        // 界面骨架搭建（仅在 Initialize 时构建一次）
        // =====================================================================
        private void BuildHierarchy()
        {
            // 内容安全画布：完全透明以直接透出游戏原版做旧羊皮纸背景，
            // 独立页为顶部服务栏和底部队伍头像预留空间，托管页直接使用框架提供的可用区域。
            // 采用固定百分比锚点（彻底弃用 HorizontalLayoutGroup），使左/中/右三栏与竖分隔线在升级、切项或文本变化时像素级纹丝不动。
            var frameGo = CreateUIObject("ContentFrame", transform);
            var frameRt = frameGo.GetComponent<RectTransform>();
            frameRt.anchorMin = Vector2.zero;
            frameRt.anchorMax = Vector2.one;
            // Service Bar already reserves space for the menu and party portraits.
            frameRt.offsetMin = _hosted ? Vector2.zero : new Vector2(54f, 154f);
            frameRt.offsetMax = _hosted ? Vector2.zero : new Vector2(-54f, -106f);

            BuildLeftColumn(frameGo.transform);
            CreatePinnedVerticalDivider("DividerLM", frameGo.transform, 0.240f);
            BuildMiddleColumn(frameGo.transform);
            CreatePinnedVerticalDivider("DividerMR", frameGo.transform, 0.600f);
            BuildRightColumn(frameGo.transform);
            BuildToolsOverlay(frameGo.transform);
        }

        private void BuildLeftColumn(Transform parent)
        {
            var col = CreateUIObject("LeftColumn", parent);
            var colRt = col.GetComponent<RectTransform>();
            colRt.anchorMin = new Vector2(0.000f, 0f);
            colRt.anchorMax = new Vector2(0.240f, 1f);
            colRt.offsetMin = new Vector2(8f, 6f);
            colRt.offsetMax = new Vector2(-8f, -6f);

            var vlg = col.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 12, 6, 6);
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 宠物回退提示条（默认隐藏）
            var petBanner = CreatePanel("PetNoticeBanner", col.transform, ColBadgePendingBg, true);
            _leftPetBanner = petBanner.GetComponent<RectTransform>();
            var petVlg = petBanner.AddComponent<VerticalLayoutGroup>();
            petVlg.padding = new RectOffset(8, 8, 5, 5);
            petVlg.childControlWidth = true;
            petVlg.childControlHeight = true;
            _leftPetBannerText = CreateText("PetNoticeText", petBanner.transform, string.Empty, 13f, ColBadgePendingFg, FontStyles.Normal, TextAlignmentOptions.Center);
            petBanner.SetActive(false);

            // 原版神话道途风：顶部居中大号红褐衬线角色名 + 职业与阶层
            _unitNameText = CreateText("UnitName", col.transform, string.Empty, 23f, ColTextTitle, FontStyles.Bold, TextAlignmentOptions.Center);
            _unitClassText = CreateText("UnitClass", col.transform, string.Empty, 14f, ColTextBody, FontStyles.Normal, TextAlignmentOptions.Center);
            _unitTierText = CreateText("UnitTier", col.transform, string.Empty, 13.5f, ColTextMuted, FontStyles.Bold, TextAlignmentOptions.Center);

            // 原版竖幅大肖像 + 原版绿金雕花金属画框（居中固定比例，绝不拉伸）
            var portraitWrap = CreateUIObject("PortraitCenterWrap", col.transform);
            var pwLe = portraitWrap.AddComponent<LayoutElement>();
            pwLe.minHeight = 222f;
            pwLe.preferredHeight = 222f;
            pwLe.flexibleHeight = 0f;
            var pwHlg = portraitWrap.AddComponent<HorizontalLayoutGroup>();
            pwHlg.childAlignment = TextAnchor.MiddleCenter;
            pwHlg.childControlWidth = true;
            pwHlg.childControlHeight = true;
            pwHlg.childForceExpandWidth = false;
            pwHlg.childForceExpandHeight = false;

            var portraitBox = CreateUIObject("PortraitFrame", portraitWrap.transform);
            var pbLe = portraitBox.AddComponent<LayoutElement>();
            pbLe.minWidth = 172f;
            pbLe.preferredWidth = 172f;
            pbLe.minHeight = 216f;
            pbLe.preferredHeight = 216f;

            var pImgGo = CreateUIObject("Portrait", portraitBox.transform);
            StretchFill(pImgGo.GetComponent<RectTransform>(), 7f, 7f, 7f, 7f);
            _portraitImage = pImgGo.AddComponent<Image>();
            _portraitImage.preserveAspect = true;
            _portraitImage.raycastTarget = false;

            var pBorderGo = CreateUIObject("PortraitBorder", portraitBox.transform);
            StretchFill(pBorderGo.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
            var pBorderImg = pBorderGo.AddComponent<Image>();
            if (_vanillaPortraitBorderSprite != null)
            {
                pBorderImg.sprite = _vanillaPortraitBorderSprite;
                pBorderImg.type = Image.Type.Simple;
                pBorderImg.preserveAspect = false;
                pBorderImg.color = Color.white;
            }
            else
            {
                pBorderImg.sprite = _ornatePortraitFallbackSprite;
                pBorderImg.type = Image.Type.Sliced;
                pBorderImg.color = Color.white;
            }
            pBorderImg.raycastTarget = false;

            CreateHorizontalDivider("LeftDiv1", col.transform);

            // 直接印在羊皮纸上的古典细横线槽位明细（告别 2×2 灰卡片看板）
            var statsBlock = CreateUIObject("StatsBlock", col.transform);
            var statsVlg = statsBlock.AddComponent<VerticalLayoutGroup>();
            statsVlg.spacing = 4f;
            statsVlg.childControlWidth = true;
            statsVlg.childControlHeight = true;
            statsVlg.childForceExpandWidth = true;
            statsVlg.childForceExpandHeight = false;

            _summarySkymetalText = CreateParchmentStatLine("SkymetalLine", statsBlock.transform);
            _summaryImplantText = CreateParchmentStatLine("ImplantLine", statsBlock.transform);
            _summarySynergyText = CreateParchmentStatLine("SynergyLine", statsBlock.transform);

            var pendingRow = CreatePanel("PendingLine", statsBlock.transform, Color.white, false);
            var pendLe = pendingRow.AddComponent<LayoutElement>();
            pendLe.minHeight = 28f;
            pendLe.preferredHeight = 28f;
            _summaryPendingBtn = pendingRow.AddComponent<Button>();
            ConfigureButtonColors(_summaryPendingBtn, Color.white, new Color(0.96f, 0.92f, 0.85f, 1f), new Color(0.88f, 0.80f, 0.70f, 1f), Color.white);
            _summaryPendingBtn.onClick.AddListener(() =>
            {
                PlayUiSound(UISoundType.ButtonClick);
                JumpToFirstPendingImplant();
            });
            var pendHlg = pendingRow.AddComponent<HorizontalLayoutGroup>();
            pendHlg.padding = new RectOffset(6, 6, 2, 2);
            pendHlg.childAlignment = TextAnchor.MiddleLeft;
            pendHlg.childControlWidth = true;
            pendHlg.childControlHeight = true;
            _summaryPendingText = CreateText("PendingText", pendingRow.transform, string.Empty, 14f, ColTextBody, FontStyles.Normal, TextAlignmentOptions.Left);
            _summaryPendingText.richText = true;

            CreateHorizontalDivider("LeftDiv2", col.transform);

            // 通透羊皮纸手术途径单选区
            CreateText("ChannelHeader", col.transform, "校准与施术途径", 15f, ColTextTitle, FontStyles.Bold, TextAlignmentOptions.Left);

            var chListGo = CreateUIObject("ChannelButtons", col.transform);
            var chListLe = chListGo.AddComponent<LayoutElement>();
            chListLe.flexibleHeight = 1f;
            var chListVlg = chListGo.AddComponent<VerticalLayoutGroup>();
            chListVlg.spacing = 4f;
            chListVlg.childControlWidth = true;
            chListVlg.childControlHeight = true;
            chListVlg.childForceExpandWidth = true;
            chListVlg.childForceExpandHeight = false;
            _channelContainer = chListGo.transform;

            // 底部原版暗铁浮雕小按钮（对齐原版神话道途页左下角「法术书」按钮）
            var toolsWrap = CreateUIObject("ToolsBtnWrap", col.transform);
            var twHlg = toolsWrap.AddComponent<HorizontalLayoutGroup>();
            twHlg.childAlignment = TextAnchor.MiddleCenter;
            twHlg.childControlWidth = true;
            twHlg.childControlHeight = true;
            twHlg.childForceExpandWidth = false;
            twHlg.childForceExpandHeight = false;

            var toolsBtn = CreateActionButton("ToolsEntryBtn", toolsWrap.transform, "维护与老档工具", true, 36f, () => SetToolsOverlayVisible(true));
            var toolsLe = toolsBtn.GetComponent<LayoutElement>();
            toolsLe.minWidth = 200f;
            toolsLe.preferredWidth = 216f;
            toolsLe.minHeight = 36f;
            toolsLe.preferredHeight = 36f;
        }

        private void BuildMiddleColumn(Transform parent)
        {
            var col = CreateUIObject("MiddleColumn", parent);
            var colRt = col.GetComponent<RectTransform>();
            colRt.anchorMin = new Vector2(0.240f, 0f);
            colRt.anchorMax = new Vector2(0.600f, 1f);
            colRt.offsetMin = new Vector2(10f, 6f);
            colRt.offsetMax = new Vector2(-10f, -6f);

            var vlg = col.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 6, 6);
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 顶部 5 枚古典细框书签页签
            var tabBar = CreateHorizontalRow("SubTabBar", col.transform, 6f);
            var tabBarLe = tabBar.AddComponent<LayoutElement>();
            tabBarLe.minHeight = 36f;
            tabBarLe.preferredHeight = 36f;
            tabBarLe.flexibleHeight = 0f;

            for (int i = 0; i < SubTabTitles.Length; i++)
            {
                int tabIndex = i;
                var btnGo = CreatePanel($"SubTab_{i}", tabBar.transform, ColTabInactive, true);
                var le = btnGo.AddComponent<LayoutElement>();
                le.flexibleWidth = 1f;
                le.minHeight = 34f;
                le.preferredHeight = 34f;
                var img = btnGo.GetComponent<Image>();
                var btn = btnGo.AddComponent<Button>();
                ConfigureButtonColors(btn, Color.white, new Color(0.96f, 0.92f, 0.86f, 1f), new Color(0.86f, 0.78f, 0.70f, 1f), Color.white);
                btn.onClick.AddListener(() =>
                {
                    if (_selectedSubTab == tabIndex) return;
                    PlayUiSound(UISoundType.BookPageTurn);
                    _selectedSubTab = tabIndex;
                    _selectedItemKey = string.Empty;
                    _pendingChoiceKey = string.Empty;
                    RefreshAll(resetListScroll: true);
                });

                var lbl = CreateText("Label", btnGo.transform, SubTabTitles[i], 14.5f, ColTextBody, FontStyles.Bold, TextAlignmentOptions.Center);
                StretchFill(lbl.rectTransform, 4f, 2f, 4f, 2f);

                _subTabButtons.Add(btn);
                _subTabButtonImages.Add(img);
                _subTabButtonLabels.Add(lbl);
            }

            CreateHorizontalDivider("MidTopDiv", col.transform);

            // 赛博植入物定位筛选条
            _roleFilterBar = CreateHorizontalRow("RoleFilterBar", col.transform, 5f);
            var filterLe = _roleFilterBar.AddComponent<LayoutElement>();
            filterLe.minHeight = 28f;
            filterLe.preferredHeight = 28f;
            filterLe.flexibleHeight = 0f;

            for (int i = 0; i < RoleFilters.Length; i++)
            {
                int filterId = RoleFilters[i].FilterId;
                var fGo = CreatePanel($"Filter_{filterId}", _roleFilterBar.transform, ColTabInactive, true);
                var fLe = fGo.AddComponent<LayoutElement>();
                fLe.flexibleWidth = 1f;
                fLe.minHeight = 26f;
                var fImg = fGo.GetComponent<Image>();
                var fBtn = fGo.AddComponent<Button>();
                ConfigureButtonColors(fBtn, Color.white, new Color(0.95f, 0.91f, 0.85f, 1f), new Color(0.86f, 0.78f, 0.70f, 1f), Color.white);
                fBtn.onClick.AddListener(() =>
                {
                    if (_selectedRoleFilter == filterId) return;
                    PlayUiSound(UISoundType.BookPageTurn);
                    _selectedRoleFilter = filterId;
                    _selectedItemKey = string.Empty;
                    _pendingChoiceKey = string.Empty;
                    RefreshMiddleAndRight(resetListScroll: true);
                });

                var fLbl = CreateText("Label", fGo.transform, RoleFilters[i].Label, 13.5f, ColTextBody, FontStyles.Bold, TextAlignmentOptions.Center);
                StretchFill(fLbl.rectTransform, 2f, 2f, 2f, 2f);

                _roleFilterButtons.Add(fBtn);
                _roleFilterImages.Add(fImg);
                _roleFilterLabels.Add(fLbl);
            }

            // 通透羊皮纸条目滚动列表
            _listScrollRect = CreateScrollView("ItemListScroll", col.transform, out _listContent, spacing: 2f, padding: new RectOffset(2, 12, 2, 6), transparentBg: true);
            var listLe = _listScrollRect.gameObject.AddComponent<LayoutElement>();
            listLe.flexibleHeight = 1f;
        }

        private void BuildRightColumn(Transform parent)
        {
            var col = CreateUIObject("RightColumn", parent);
            var colRt = col.GetComponent<RectTransform>();
            colRt.anchorMin = new Vector2(0.600f, 0f);
            colRt.anchorMax = new Vector2(1.000f, 1f);
            colRt.offsetMin = new Vector2(10f, 6f);
            colRt.offsetMax = new Vector2(-8f, -6f);

            var vlg = col.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 10, 6, 6);
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 居中对称典籍头图（彻底根治旧版右侧巨型蓝块 Bug：全部子项锁死 flexibleHeight = 0）
            var headerBox = CreateUIObject("DetailHeader", col.transform);
            var hLe = headerBox.AddComponent<LayoutElement>();
            hLe.minHeight = 148f;
            hLe.preferredHeight = 152f;
            hLe.flexibleHeight = 0f;
            var hVlg = headerBox.AddComponent<VerticalLayoutGroup>();
            hVlg.padding = new RectOffset(6, 6, 4, 4);
            hVlg.spacing = 6f;
            hVlg.childAlignment = TextAnchor.MiddleCenter;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = true;
            hVlg.childForceExpandHeight = false;

            // 上排：左细饰线 — 74×74 雕花画框大图标 — 右细饰线
            var crestRow = CreateUIObject("CrestRow", headerBox.transform);
            var crLe = crestRow.AddComponent<LayoutElement>();
            crLe.minHeight = 76f;
            crLe.preferredHeight = 76f;
            crLe.flexibleHeight = 0f;
            var crHlg = crestRow.AddComponent<HorizontalLayoutGroup>();
            crHlg.spacing = 14f;
            crHlg.childAlignment = TextAnchor.MiddleCenter;
            crHlg.childControlWidth = true;
            crHlg.childControlHeight = true;
            crHlg.childForceExpandWidth = false;
            crHlg.childForceExpandHeight = false;

            var leftOrn = CreateHorizontalDivider("LeftOrnament", crestRow.transform);
            leftOrn.GetComponent<LayoutElement>().flexibleWidth = 1f;

            var iconFrame = CreateOrnateIconFrame("DetailIconFrame", crestRow.transform, 74f, out _detailIcon);
            iconFrame.GetComponent<LayoutElement>().flexibleWidth = 0f;

            var rightOrn = CreateHorizontalDivider("RightOrnament", crestRow.transform);
            rightOrn.GetComponent<LayoutElement>().flexibleWidth = 1f;

            // 中排：居中大号红褐衬线标题
            _detailTitle = CreateText("DetailTitle", headerBox.transform, string.Empty, 23f, ColTextTitle, FontStyles.Bold, TextAlignmentOptions.Center);
            var dtLe = _detailTitle.gameObject.AddComponent<LayoutElement>();
            dtLe.flexibleHeight = 0f;

            // 下排：居中副标题 + 精致固定尺寸古铜小印章（绝不竖向拉伸）
            var subRow = CreateUIObject("SubtitleAndBadgeRow", headerBox.transform);
            var srLe = subRow.AddComponent<LayoutElement>();
            srLe.minHeight = 26f;
            srLe.preferredHeight = 26f;
            srLe.flexibleHeight = 0f;
            var srHlg = subRow.AddComponent<HorizontalLayoutGroup>();
            srHlg.spacing = 10f;
            srHlg.childAlignment = TextAnchor.MiddleCenter;
            srHlg.childControlWidth = true;
            srHlg.childControlHeight = true;
            srHlg.childForceExpandWidth = false;
            srHlg.childForceExpandHeight = false;

            _detailSubtitle = CreateText("DetailSubtitle", subRow.transform, string.Empty, 14f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Center);
            var dsubLe = _detailSubtitle.gameObject.AddComponent<LayoutElement>();
            dsubLe.flexibleWidth = 0f;
            dsubLe.flexibleHeight = 0f;

            var badgeGo = CreatePanel("DetailBadge", subRow.transform, ColBadgeReadyBg, true);
            var bLe = badgeGo.AddComponent<LayoutElement>();
            bLe.minWidth = 68f;
            bLe.minHeight = 24f;
            bLe.preferredHeight = 24f;
            bLe.flexibleWidth = 0f;
            bLe.flexibleHeight = 0f;
            _detailBadgeBg = badgeGo.GetComponent<Image>();
            var bHlg = badgeGo.AddComponent<HorizontalLayoutGroup>();
            bHlg.padding = new RectOffset(9, 9, 2, 2);
            bHlg.childAlignment = TextAnchor.MiddleCenter;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = false;
            bHlg.childForceExpandHeight = false;
            _detailBadgeText = CreateText("BadgeText", badgeGo.transform, string.Empty, 12.5f, ColBadgeReadyFg, FontStyles.Bold, TextAlignmentOptions.Center);

            CreateHorizontalDivider("RightHeaderDiv", col.transform);

            // 中部通透羊皮纸规则正文 + 交互操作区
            _detailDescScrollRect = CreateScrollView("DetailBodyScroll", col.transform, out var bodyContent, spacing: 12f, padding: new RectOffset(10, 14, 6, 10), transparentBg: true);
            var bodyLe = _detailDescScrollRect.gameObject.AddComponent<LayoutElement>();
            bodyLe.flexibleHeight = 1f;

            _detailDescText = CreateText("RuleText", bodyContent, string.Empty, 16.5f, ColTextBody, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _detailDescText.lineSpacing = 10f;
            _detailDescText.richText = true;

            CreateHorizontalDivider("ActionTopDiv", bodyContent);

            var actionBox = CreateUIObject("ActionContainer", bodyContent);
            var actionVlg = actionBox.AddComponent<VerticalLayoutGroup>();
            actionVlg.spacing = 8f;
            actionVlg.childAlignment = TextAnchor.UpperCenter;
            actionVlg.childControlWidth = true;
            actionVlg.childControlHeight = true;
            actionVlg.childForceExpandWidth = true;
            actionVlg.childForceExpandHeight = false;
            _detailActionContainer = actionBox.GetComponent<RectTransform>();

            // 底部通透柔和状态提示栏
            CreateHorizontalDivider("StatusTopDiv", col.transform);

            var statusBar = CreatePanel("StatusBar", col.transform, ColStatusInfoBg, false);
            var stLe = statusBar.AddComponent<LayoutElement>();
            stLe.minHeight = 36f;
            stLe.preferredHeight = 36f;
            stLe.flexibleHeight = 0f;
            _statusBarBg = statusBar.GetComponent<Image>();

            var stHlg = statusBar.AddComponent<HorizontalLayoutGroup>();
            stHlg.padding = new RectOffset(10, 6, 4, 4);
            stHlg.spacing = 8f;
            stHlg.childAlignment = TextAnchor.MiddleLeft;
            stHlg.childControlWidth = true;
            stHlg.childControlHeight = true;
            stHlg.childForceExpandWidth = false;
            stHlg.childForceExpandHeight = false;

            _statusBarText = CreateText("StatusText", statusBar.transform, "点击列表条目可查阅完整规则说明；通过底部头像栏可随时切换其他队友。", 13.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
            var stTextLe = _statusBarText.gameObject.AddComponent<LayoutElement>();
            stTextLe.flexibleWidth = 1f;

            var clearBtnGo = CreatePanel("ClearStatusBtn", statusBar.transform, Color.white, true);
            var clrLe = clearBtnGo.AddComponent<LayoutElement>();
            clrLe.minWidth = 26f;
            clrLe.preferredWidth = 26f;
            clrLe.minHeight = 24f;
            clrLe.preferredHeight = 24f;
            _statusClearBtn = clearBtnGo.AddComponent<Button>();
            ConfigureButtonColors(_statusClearBtn, ColBtnSecondary, ColBtnSecondaryHover, ColCardSelected, ColBtnDisabled);
            _statusClearBtn.onClick.AddListener(() =>
            {
                PlayUiSound(UISoundType.ButtonClick);
                SetStatus(string.Empty, 0);
            });
            var clrLbl = CreateText("X", clearBtnGo.transform, "×", 15f, ColTextBody, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchFill(clrLbl.rectTransform, 0, 0, 0, 0);
            _statusClearBtn.gameObject.SetActive(false);
        }

        private void BuildToolsOverlay(Transform parent)
        {
            var overlay = CreateUIObject("ToolsOverlay", parent);
            var ovRt = overlay.GetComponent<RectTransform>();
            StretchFill(ovRt, 0, 0, 0, 0);
            var ovLe = overlay.AddComponent<LayoutElement>();
            ovLe.ignoreLayout = true;

            var dimImg = overlay.AddComponent<Image>();
            dimImg.sprite = _solidSprite;
            dimImg.color = new Color(0.12f, 0.08f, 0.05f, 0.62f);
            dimImg.raycastTarget = true;

            var dialog = CreatePanel("ToolsDialog", overlay.transform, ColDialogParchment, true);
            var dRt = dialog.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0.18f, 0.12f);
            dRt.anchorMax = new Vector2(0.82f, 0.88f);
            dRt.offsetMin = Vector2.zero;
            dRt.offsetMax = Vector2.zero;

            var dVlg = dialog.AddComponent<VerticalLayoutGroup>();
            dVlg.padding = new RectOffset(20, 20, 16, 16);
            dVlg.spacing = 12f;
            dVlg.childControlWidth = true;
            dVlg.childControlHeight = true;
            dVlg.childForceExpandWidth = true;
            dVlg.childForceExpandHeight = false;

            var topBar = CreateHorizontalRow("ToolsTopBar", dialog.transform, 10f);
            var title = CreateText("ToolsTitle", topBar.transform, "维护与老档工具", 20f, ColTextTitle, FontStyles.Bold, TextAlignmentOptions.Left);
            title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var closeBtn = CreateActionButton("CloseToolsBtn", topBar.transform, "返回改造界面", false, 34f, () => SetToolsOverlayVisible(false));
            var closeLe = closeBtn.GetComponent<LayoutElement>();
            closeLe.minWidth = 130f;
            closeLe.preferredWidth = 130f;

            CreateText(
                "ToolsHint",
                dialog.transform,
                "以下操作均安全幂等，绝不删除任何经由原版神话道途习得的专长或能力。",
                14.5f,
                ColTextMuted,
                FontStyles.Normal,
                TextAlignmentOptions.Left);

            var rowA = CreateHorizontalRow("ToolsRowA", dialog.transform, 10f);
            CreateActionButton("BtnGrantCore", rowA.transform, "补发植入日志与核心", false, 38f, () =>
            {
                int n = MechSurgeryService.GrantCoreAndLogbookToParty();
                SetStatus(n > 0 ? $"已为团队补发 {n} 件启程道具。" : "团队背包中已持有植入日志与便携式植入网核心。", 1);
                RefreshToolsOverlay();
            }).GetComponent<LayoutElement>().flexibleWidth = 1f;

            CreateActionButton("BtnGrantFw", rowA.transform, "按进度补发固件与遗物", false, 38f, () =>
            {
                int n = MechSurgeryService.GrantFirmwareByProgress();
                SetStatus(n > 0 ? $"已按当前冒险进度补发 {n} 件改造凭证。" : "当前冒险进度对应的核心固件与遗物均已齐全。", 1);
                RefreshToolsOverlay();
                RefreshMiddleAndRight(resetListScroll: false);
            }).GetComponent<LayoutElement>().flexibleWidth = 1f;

            CreateActionButton("BtnMigrate", rowA.transform, "清理全队旧版残留", false, 38f, () =>
            {
                int n = MechSurgeryService.MigrateLegacyParty();
                SetStatus(n > 0 ? $"已静默清理 {n} 项旧版残留记录。" : "未检测到需要清理的旧版残留。", 1);
                RefreshAll(resetListScroll: false);
            }).GetComponent<LayoutElement>().flexibleWidth = 1f;

            var rowB = CreateHorizontalRow("ToolsRowB", dialog.transform, 10f);
            CreateActionButton("BtnSyncParty", rowB.transform, "刷新全队成长与战术神经网", false, 38f, () =>
            {
                MechSurgeryService.SyncPartyImplantProgression();
                Components.NeuralLinkV3SyncHelper.SyncParty();
                SetStatus("已同步全队植入物成长状态与战术神经网。", 1);
                RefreshAll(resetListScroll: false);
            }).GetComponent<LayoutElement>().flexibleWidth = 1f;

            var resetBtn = CreateActionButton("BtnResetUnit", rowB.transform, "局部重置当前角色", true, 38f, () =>
            {
                if (_currentUnit == null) return;
                string res = MechSurgeryService.ResetUnitMechAscension(_currentUnit);
                bool failed = res.Contains("战斗中") || res.Contains("已阵亡");
                SetStatus(res, failed ? 2 : 1);
                RefreshAll(resetListScroll: false);
            });
            resetBtn.GetComponent<LayoutElement>().flexibleWidth = 1f;
            _toolsResetUnitBtnLabel = resetBtn.GetComponentInChildren<TextMeshProUGUI>();

            var credScroll = CreateScrollView("CredentialsScroll", dialog.transform, out _toolsCredentialList, spacing: 5f, padding: new RectOffset(10, 14, 8, 8));
            credScroll.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            _toolsOverlay = overlay;
            _toolsOverlay.SetActive(false);
        }

        private void SetToolsOverlayVisible(bool visible)
        {
            if (_toolsOverlay == null)
                return;
            bool changed = _toolsOverlay.activeSelf != visible;
            _toolsOverlay.SetActive(visible);
            if (visible)
            {
                _toolsOverlay.transform.SetAsLastSibling();
                RefreshToolsOverlay();
                if (changed && IsShowing) PlayUiSound(UISoundType.JournalOpen);
            }
            else if (changed && IsShowing)
            {
                PlayUiSound(UISoundType.JournalClose);
            }
        }

        private void RefreshToolsOverlay()
        {
            if (_toolsCredentialList == null)
                return;

            if (_toolsResetUnitBtnLabel != null)
            {
                _toolsResetUnitBtnLabel.text = _currentUnit != null
                    ? $"局部重置：{_currentUnit.CharacterName}"
                    : "局部重置当前角色";
            }

            ClearChildren(_toolsCredentialList);
            CreateText("CredHeader", _toolsCredentialList, "当前团队背包改造凭证持有状态", 15.5f, ColTextTitle, FontStyles.Bold, TextAlignmentOptions.Left);

            AddCredentialRow("纽玫瑞亚植入日志", ModGuids.MechV3.Item_ImplantLogbook);
            AddCredentialRow("便携式植入网核心", ModGuids.MechV3.Item_ImplantCore);
            for (int t = 1; t <= 5; t++)
            {
                AddCredentialRow($"核心固件 · {MechSurgeryService.ToRoman(t)}型", MechSurgeryService.GetFirmwareItemGuid(t));
            }
            AddCredentialRow("深渊熔炉模块", ModGuids.MechV3.Item_AbyssFurnaceModule);
            AddCredentialRow("星渊同谐稳定器", ModGuids.MechV3.Item_AstralStabilizer);
        }

        private void AddCredentialRow(string label, string itemGuid)
        {
            bool owned = MechSurgeryService.PartyHasItem(itemGuid);
            var row = CreatePanel("CredRow", _toolsCredentialList, ColCardNormal, false);
            var le = row.AddComponent<LayoutElement>();
            le.minHeight = 32f;
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 4, 4);
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;

            var nameTxt = CreateText("Name", row.transform, label, 14.5f, ColTextBody, FontStyles.Normal, TextAlignmentOptions.Left);
            nameTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var stateTxt = CreateText(
                "State",
                row.transform,
                owned ? "已持有" : "尚未持有",
                14f,
                owned ? ColBadgeDoneFg : ColBadgeLockedFg,
                FontStyles.Bold,
                TextAlignmentOptions.Right);
            stateTxt.gameObject.AddComponent<LayoutElement>().minWidth = 80f;
        }

        // =====================================================================
        // 全量与局部刷新
        // =====================================================================
        private void RefreshAll(bool resetListScroll)
        {
            RefreshLeftColumn();
            RefreshMiddleAndRight(resetListScroll);
            RefreshStatusBar();
            if (_toolsOverlay != null && _toolsOverlay.activeSelf)
                RefreshToolsOverlay();
        }

        private void RefreshMiddleAndRight(bool resetListScroll)
        {
            RefreshSubTabHeaderStates();
            RefreshItemList(resetListScroll);
            RefreshDetailPane();
        }

        private void RefreshLeftColumn()
        {
            if (_leftPetBanner != null)
            {
                bool showNotice = !string.IsNullOrEmpty(_petNoticeText);
                _leftPetBanner.gameObject.SetActive(showNotice);
                if (showNotice)
                    _leftPetBannerText.text = _petNoticeText;
            }

            var unit = _currentUnit;
            if (unit == null)
            {
                _portraitImage.sprite = null;
                _unitNameText.text = "未选定角色";
                _unitClassText.text = string.Empty;
                _unitTierText.text = string.Empty;
                return;
            }

            _portraitImage.sprite = unit.Portrait?.HalfLengthPortrait ?? unit.Portrait?.SmallPortrait;
            _unitNameText.text = unit.CharacterName;
            _unitClassText.text = BuildUnitClassSummary(unit);

            bool hasBase = MechRankHelper.HasImplantBase(unit);
            int tier = MechRankHelper.GetAscensionTier(unit);
            string tierLabel = hasBase
                ? (tier == 0 ? "零阶 · 植入底座已就绪" : $"机械飞升 · {MechSurgeryService.ToRoman(tier)} 阶")
                : "尚未开启义体改造";
            if (MechRankHelper.HasAct5Harmony(unit))
                tierLabel += " · 星渊同谐";
            else if (MechRankHelper.HasAct4Abyss(unit))
                tierLabel += " · 深渊超频";
            else if (MechRankHelper.HasAct4Starship(unit))
                tierLabel += " · 星舰稳态";
            _unitTierText.text = tierLabel;

            int insSky = MechRankHelper.GetInstalledSkymetalCount(unit);
            int unlSky = MechRankHelper.GetUnlockedSkymetalSlots(unit);
            int insImp = MechRankHelper.GetInstalledImplantCount(unit);
            int unlImp = MechRankHelper.GetUnlockedImplantSlots(unit);
            int maxImp = MechRankHelper.GetMaxImplantSlots(unit);
            int syn = MechRankHelper.GetEffectiveSynergyPoints(unit);
            int pending = MechSurgeryService.GetPendingChoiceCount(unit);

            _summarySkymetalText.text = $"<color=#563F2A>天陨铁锻体</color>    <b>{insSky} / {unlSky}</b> <color=#6D5944>（上限 4）</color>";
            _summaryImplantText.text = $"<color=#563F2A>赛博植入物</color>    <b>{insImp} / {unlImp}</b> <color=#6D5944>（上限 {maxImp}）</color>";
            _summarySynergyText.text = $"<color=#563F2A>改造协同</color>        <b>{syn} 点</b>";

            if (pending > 0)
            {
                _summaryPendingText.text = $"<color=#8C2D10>◆ <b>待选子项：{pending} 项（点击配置）</b></color>";
                _summaryPendingBtn.interactable = true;
                _summaryPendingBtn.GetComponent<Image>().color = ColBadgePendingBg;
            }
            else
            {
                _summaryPendingText.text = "<color=#563F2A>待选子项</color>        <color=#245E27><b>已全部确认</b></color>";
                _summaryPendingBtn.interactable = false;
                _summaryPendingBtn.GetComponent<Image>().color = ColTransparent;
            }

            RebuildSurgeryChannels();
        }

        private void RebuildSurgeryChannels()
        {
            ClearChildren(_channelContainer);

            bool hasScholar = MechSurgeryService.GetBestScholar(out var scholar, out var schStat, out int schVal);
            bool hasDivine = MechSurgeryService.GetBestDivineHelper(out var divine, out int divVal);
            long money = Game.Instance?.Player?.Money ?? 0;

            if (!Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat)
            {
                _selectedChannel = SurgeryChannel.ScholarCheck;
            }

            AddChannelOption(
                SurgeryChannel.ScholarCheck,
                "学者主刀检定（免费）",
                hasScholar
                    ? $"主刀：{scholar.CharacterName} · {MechSurgeryService.GetSkillLabelZh(schStat)} +{schVal}"
                    : "当前出战队伍中暂无可用学者",
                hasScholar);

            AddChannelOption(
                SurgeryChannel.ClericCheck,
                "神术同伴护持（免费）",
                hasDivine
                    ? $"护持：{divine.CharacterName} · 学识（宗教） +{divVal}"
                    : "队伍中暂无牧师、先知、审判官、萨满或德鲁伊同伴",
                hasDivine);

            AddChannelOption(
                SurgeryChannel.ClinicPaid,
                "营地医师稳妥施术（金币）",
                $"免除检定风险 · 当前资金 {money:N0} 金币",
                true);

            if (Main.Settings.AllowFreeSurgeryCheat)
            {
                AddChannelOption(
                    SurgeryChannel.FreeCheat,
                    "免检定直装通道（便利开关）",
                    "跳过技能检定、金币消耗与固件凭证校验",
                    true);
            }
        }

        private void AddChannelOption(SurgeryChannel channel, string title, string subtitle, bool available)
        {
            bool selected = _selectedChannel == channel;

            var card = CreateUIObject($"Channel_{channel}", _channelContainer);
            var cardImg = card.AddComponent<Image>();
            cardImg.sprite = selected ? _selectionGradientSprite : _solidSprite;
            cardImg.type = Image.Type.Simple;
            cardImg.color = selected ? ColCardSelected : ColTransparent;

            var le = card.AddComponent<LayoutElement>();
            le.minHeight = 46f;

            var btn = card.AddComponent<Button>();
            ConfigureButtonColors(btn, Color.white, new Color(0.95f, 0.90f, 0.85f, 1f), new Color(0.85f, 0.76f, 0.72f, 1f), Color.white);
            btn.onClick.AddListener(() =>
            {
                PlayUiSound(UISoundType.ButtonClick);
                _selectedChannel = channel;
                RebuildSurgeryChannels();
                RefreshDetailPane();
            });

            var hlg = card.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(8, 6, 4, 4);
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var diamond = CreateText("Diamond", card.transform, selected ? "◆" : "◇", 13f, selected ? ColTextLight : ColBorderBronze, FontStyles.Bold, TextAlignmentOptions.Center);
            var dLe = diamond.gameObject.AddComponent<LayoutElement>();
            dLe.minWidth = 16f;
            dLe.preferredWidth = 16f;

            var textCol = CreateUIObject("TextCol", card.transform);
            textCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var vlg = textCol.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 1f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            Color titleCol = selected ? ColTextLight : (available ? ColTextBody : ColBadgeLockedFg);
            Color subCol = selected ? new Color(0.93f, 0.86f, 0.78f, 0.95f) : (available ? ColTextMuted : ColBadgeLockedFg);
            CreateText("Title", textCol.transform, title, 14f, titleCol, FontStyles.Bold, TextAlignmentOptions.Left);
            CreateText("Sub", textCol.transform, subtitle, 12f, subCol, FontStyles.Normal, TextAlignmentOptions.Left);
        }

        private void RefreshSubTabHeaderStates()
        {
            for (int i = 0; i < _subTabButtons.Count; i++)
            {
                bool active = i == _selectedSubTab;
                _subTabButtonImages[i].color = active ? ColTabActive : ColTabInactive;
                _subTabButtonLabels[i].color = active ? ColTextLight : ColTextBody;
            }

            bool showFilters = _selectedSubTab == 3;
            _roleFilterBar.SetActive(showFilters);
            if (showFilters)
            {
                for (int i = 0; i < _roleFilterButtons.Count; i++)
                {
                    bool active = RoleFilters[i].FilterId == _selectedRoleFilter;
                    _roleFilterImages[i].color = active ? ColTabActive : ColTabInactive;
                    _roleFilterLabels[i].color = active ? ColTextLight : ColTextBody;
                }
            }
        }

        // =====================================================================
        // 中栏条目构建与列表渲染
        // =====================================================================
        private sealed class CatalogItemModel
        {
            public string Key;
            public string Title;
            public string Subtitle;
            public string BadgeText;
            public Color BadgeBg;
            public Color BadgeFg;
            public Sprite Icon;
            public string DescRaw;
            public int TierIndex = -1; // >=0 表示 0–5 阶里程碑
            public MechOptionEntry OptionEntry;
        }

        private List<CatalogItemModel> BuildCurrentTabItems()
        {
            var list = new List<CatalogItemModel>();
            var unit = _currentUnit;
            if (unit == null)
                return list;

            bool hasBase = MechRankHelper.HasImplantBase(unit);
            int tier = MechRankHelper.GetAscensionTier(unit);

            switch (_selectedSubTab)
            {
                case 0: // 阶层校准（0–5 阶）
                    for (int t = 0; t <= 5; t++)
                    {
                        var meta = MechImplantCatalog.TierMilestones[t];
                        bool done = t == 0 ? hasBase : tier >= t;
                        bool isNext = t == 0 ? !hasBase : (hasBase && tier == t - 1);
                        bool hasFw = t == 0 || MechSurgeryService.PartyHasItem(MechSurgeryService.GetFirmwareItemGuid(t));

                        string badge;
                        Color bBg, bFg;
                        if (done)
                        {
                            badge = "已校准"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg;
                        }
                        else if (isNext && (hasFw || (Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat)))
                        {
                            badge = "可校准"; bBg = ColBadgeReadyBg; bFg = ColBadgeReadyFg;
                        }
                        else if (isNext)
                        {
                            badge = "待获固件"; bBg = ColBadgePendingBg; bFg = ColBadgePendingFg;
                        }
                        else
                        {
                            badge = "未解锁"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg;
                        }

                        string fallback = t == 0
                            ? ModGuids.MythicVanilla.CyborgizationFeature
                            : (t == 5 ? ModGuids.VanillaV3.MythicPowersFromDLC1Ability : ModGuids.MythicVanilla.CyborgizationFeature);

                        string sub = t == 0
                            ? $"零阶底座 · 检定难度 {MechSurgeryService.DcTier0} · 费用 {MechSurgeryService.CostTier0:N0} 金币"
                            : $"{MechSurgeryService.ToRoman(t)}阶校准 · 检定难度 {MechSurgeryService.GetTierDc(t)} · 费用 {MechSurgeryService.GetTierCost(t):N0} 金币 · 固件{(hasFw ? "已持有" : "未持有")}";

                        list.Add(new CatalogItemModel
                        {
                            Key = $"tier_{t}",
                            Title = meta.NameZh,
                            Subtitle = sub,
                            BadgeText = badge,
                            BadgeBg = bBg,
                            BadgeFg = bFg,
                            Icon = IconLoader.Load(meta.IconName, fallback),
                            DescRaw = meta.DescZh,
                            TierIndex = t
                        });
                    }
                    break;

                case 1: // 核心系统（3 选 1）
                {
                    string installedOs = MechSurgeryService.GetInstalledOsGuid(unit);
                    foreach (var os in MechImplantCatalog.OperatingSystems)
                    {
                        bool isThis = string.Equals(installedOs, os.Guid, StringComparison.OrdinalIgnoreCase);
                        string badge; Color bBg, bFg;
                        if (isThis) { badge = "已载入"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg; }
                        else if (tier >= 1 && installedOs == null) { badge = "可安装"; bBg = ColBadgeReadyBg; bFg = ColBadgeReadyFg; }
                        else if (installedOs != null) { badge = "已选他项"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }
                        else { badge = "需一阶"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }

                        list.Add(new CatalogItemModel
                        {
                            Key = os.Guid,
                            Title = os.NameZh,
                            Subtitle = $"{os.SlotLabelZh} · 倾向：{GetRoleZh(os.Role)}",
                            BadgeText = badge,
                            BadgeBg = bBg,
                            BadgeFg = bFg,
                            Icon = IconLoader.Load(os.IconName, os.FallbackVanillaGuid),
                            DescRaw = os.DescZh,
                            OptionEntry = os
                        });
                    }
                    break;
                }

                case 2: // 天陨铁锻体（8 选 4）
                {
                    int unl = MechRankHelper.GetUnlockedSkymetalSlots(unit);
                    int ins = MechRankHelper.GetInstalledSkymetalCount(unit);
                    foreach (var sky in MechImplantCatalog.Skymetals)
                    {
                        bool has = HasFeature(unit, sky.Guid);
                        string badge; Color bBg, bFg;
                        if (has) { badge = "已铸入"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg; }
                        else if (ins < unl) { badge = "可铸入"; bBg = ColBadgeReadyBg; bFg = ColBadgeReadyFg; }
                        else if (unl == 0) { badge = "需一阶"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }
                        else { badge = "槽位已满"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }

                        list.Add(new CatalogItemModel
                        {
                            Key = sky.Guid,
                            Title = sky.NameZh,
                            Subtitle = $"天陨铁锻体 · 适配：{GetRoleZh(sky.Role)}",
                            BadgeText = badge,
                            BadgeBg = bBg,
                            BadgeFg = bFg,
                            Icon = IconLoader.Load(sky.IconName, sky.FallbackVanillaGuid),
                            DescRaw = sky.DescZh,
                            OptionEntry = sky
                        });
                    }
                    break;
                }

                case 3: // 赛博植入物（17 项，含筛选与待自选角标）
                {
                    int unl = MechRankHelper.GetUnlockedImplantSlots(unit);
                    int ins = MechRankHelper.GetInstalledImplantCount(unit);
                    foreach (var imp in MechImplantCatalog.Implants)
                    {
                        if (!MatchesRoleFilter(imp.Role, _selectedRoleFilter))
                            continue;

                        bool has = HasFeature(unit, imp.Guid);
                        int pendingForImp = has ? GetPendingCountForImplant(unit, imp.Guid) : 0;

                        string badge; Color bBg, bFg;
                        if (has && pendingForImp > 0)
                        {
                            badge = $"待自选 {pendingForImp}"; bBg = ColBadgePendingBg; bFg = ColBadgePendingFg;
                        }
                        else if (has)
                        {
                            badge = "已植入"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg;
                        }
                        else if (ins < unl)
                        {
                            badge = "可安装"; bBg = ColBadgeReadyBg; bFg = ColBadgeReadyFg;
                        }
                        else if (unl == 0)
                        {
                            badge = "需二阶"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg;
                        }
                        else
                        {
                            badge = "槽位已满"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg;
                        }

                        list.Add(new CatalogItemModel
                        {
                            Key = imp.Guid,
                            Title = imp.NameZh,
                            Subtitle = $"{GetRoleZh(imp.Role)} · 部位：{imp.SlotLabelZh}",
                            BadgeText = badge,
                            BadgeBg = bBg,
                            BadgeFg = bFg,
                            Icon = IconLoader.Load(imp.IconName, imp.FallbackVanillaGuid),
                            DescRaw = imp.DescZh,
                            OptionEntry = imp
                        });
                    }
                    break;
                }

                case 4: // 终极核心 + 第四章分支 + 第五章合流
                {
                    string installedCap = MechSurgeryService.GetInstalledCapstoneGuid(unit);
                    foreach (var cap in MechImplantCatalog.Capstones)
                    {
                        bool isThis = string.Equals(installedCap, cap.Guid, StringComparison.OrdinalIgnoreCase);
                        string badge; Color bBg, bFg;
                        if (isThis) { badge = "已启封"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg; }
                        else if (tier >= 5 && installedCap == null) { badge = "可启封"; bBg = ColBadgeReadyBg; bFg = ColBadgeReadyFg; }
                        else if (installedCap != null) { badge = "已选他项"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }
                        else { badge = "需五阶"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }

                        list.Add(new CatalogItemModel
                        {
                            Key = cap.Guid,
                            Title = cap.NameZh,
                            Subtitle = "五阶终极飞升核心（三选一）",
                            BadgeText = badge,
                            BadgeBg = bBg,
                            BadgeFg = bFg,
                            Icon = IconLoader.Load(cap.IconName, cap.FallbackVanillaGuid),
                            DescRaw = cap.DescZh,
                            OptionEntry = cap
                        });
                    }

                    bool hasAbyss = MechRankHelper.HasAct4Abyss(unit);
                    bool hasStarship = MechRankHelper.HasAct4Starship(unit);
                    bool hasHarmony = MechRankHelper.HasAct5Harmony(unit);
                    bool hasAbyssMod = MechSurgeryService.PartyHasItem(ModGuids.MechV3.Item_AbyssFurnaceModule);

                    foreach (var br in MechImplantCatalog.Act4Branches)
                    {
                        bool isThis = (br.Guid == ModGuids.MechV3.Act4_AbyssOverclock_Feature && hasAbyss) ||
                                      (br.Guid == ModGuids.MechV3.Act4_StarshipCalib_Feature && hasStarship);
                        string badge; Color bBg, bFg;
                        if (isThis) { badge = "当前路线"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg; }
                        else if (hasHarmony) { badge = "已合流"; bBg = ColBadgeDoneBg; bFg = ColBadgeDoneFg; }
                        else if (tier < 5) { badge = "需五阶"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }
                        else if (hasAbyss || hasStarship) { badge = "已选他路"; bBg = ColBadgeLockedBg; bFg = ColBadgeLockedFg; }
                        else if (hasAbyssMod || (Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat))
                        {
                            badge = "可抉择"; bBg = ColBadgeReadyBg; bFg = ColBadgeReadyFg;
                        }
                        else { badge = "待获模块"; bBg = ColBadgePendingBg; bFg = ColBadgePendingFg; }

                        list.Add(new CatalogItemModel
                        {
                            Key = br.Guid,
                            Title = br.NameZh,
                            Subtitle = $"深渊歧路分支 · 检定难度 {MechSurgeryService.DcAct4} · 费用 {MechSurgeryService.CostAct4:N0} 金币",
                            BadgeText = badge,
                            BadgeBg = bBg,
                            BadgeFg = bFg,
                            Icon = IconLoader.Load(br.IconName, br.FallbackVanillaGuid),
                            DescRaw = br.DescZh,
                            OptionEntry = br
                        });
                    }

                    var hMeta = MechImplantCatalog.Act5Harmony[0];
                    bool hasStab = MechSurgeryService.PartyHasItem(ModGuids.MechV3.Item_AstralStabilizer);
                    string hBadge; Color hBg, hFg;
                    if (hasHarmony) { hBadge = "已合流"; hBg = ColBadgeDoneBg; hFg = ColBadgeDoneFg; }
                    else if (tier < 5) { hBadge = "需五阶"; hBg = ColBadgeLockedBg; hFg = ColBadgeLockedFg; }
                    else if (!hasAbyss && !hasStarship) { hBadge = "需先选歧路"; hBg = ColBadgeLockedBg; hFg = ColBadgeLockedFg; }
                    else if (hasStab || (Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat))
                    {
                        hBadge = "可合流"; hBg = ColBadgeReadyBg; hFg = ColBadgeReadyFg;
                    }
                    else { hBadge = "待获稳定器"; hBg = ColBadgePendingBg; hFg = ColBadgePendingFg; }

                    list.Add(new CatalogItemModel
                    {
                        Key = hMeta.Guid,
                        Title = hMeta.NameZh,
                        Subtitle = $"终局合流升华 · 检定难度 {MechSurgeryService.DcAct5} · 费用 {MechSurgeryService.CostAct5:N0} 金币",
                        BadgeText = hBadge,
                        BadgeBg = hBg,
                        BadgeFg = hFg,
                        Icon = IconLoader.Load(hMeta.IconName, hMeta.FallbackVanillaGuid),
                        DescRaw = hMeta.DescZh,
                        OptionEntry = hMeta
                    });
                    break;
                }
            }

            return list;
        }

        private List<CatalogItemModel> _cachedItems = new List<CatalogItemModel>();

        private void RefreshItemList(bool resetScroll)
        {
            _cachedItems = BuildCurrentTabItems();

            // 保持选中有效项；无选中时默认选中第一个项目
            bool foundSelected = false;
            for (int i = 0; i < _cachedItems.Count; i++)
            {
                if (string.Equals(_cachedItems[i].Key, _selectedItemKey, StringComparison.OrdinalIgnoreCase))
                {
                    foundSelected = true;
                    break;
                }
            }
            if (!foundSelected)
            {
                _selectedItemKey = _cachedItems.Count > 0 ? _cachedItems[0].Key : string.Empty;
                _activeSubChoiceSlot = 1;
                _pendingChoiceKey = string.Empty;
            }

            ClearChildren(_listContent);

            for (int i = 0; i < _cachedItems.Count; i++)
            {
                var item = _cachedItems[i];
                bool isSelected = string.Equals(item.Key, _selectedItemKey, StringComparison.OrdinalIgnoreCase);

                var rowWrap = CreateUIObject($"ItemWrap_{i}", _listContent);
                var wrapVlg = rowWrap.AddComponent<VerticalLayoutGroup>();
                wrapVlg.spacing = 0f;
                wrapVlg.childControlWidth = true;
                wrapVlg.childControlHeight = true;
                wrapVlg.childForceExpandWidth = true;
                wrapVlg.childForceExpandHeight = false;

                var row = CreateUIObject($"Item_{i}", rowWrap.transform);
                var rowImg = row.AddComponent<Image>();
                rowImg.sprite = isSelected ? _selectionGradientSprite : _solidSprite;
                rowImg.type = Image.Type.Simple;
                rowImg.color = isSelected ? ColCardSelected : ColTransparent;

                var rowLe = row.AddComponent<LayoutElement>();
                rowLe.minHeight = 66f;
                rowLe.preferredHeight = 66f;
                rowLe.flexibleHeight = 0f;

                var btn = row.AddComponent<Button>();
                ConfigureButtonColors(btn, Color.white, new Color(0.94f, 0.89f, 0.84f, 1f), new Color(0.84f, 0.76f, 0.72f, 1f), Color.white);
                string keyCaptured = item.Key;
                btn.onClick.AddListener(() =>
                {
                    if (string.Equals(_selectedItemKey, keyCaptured, StringComparison.OrdinalIgnoreCase))
                        return;
                    PlayUiSound(UISoundType.ButtonClick);
                    _selectedItemKey = keyCaptured;
                    _activeSubChoiceSlot = FindFirstPendingSlotForImplant(_currentUnit, keyCaptured);
                    _pendingChoiceKey = string.Empty;
                    _weaponSearchQuery = string.Empty;
                    RefreshMiddleAndRight(resetListScroll: false);
                });

                var hlg = row.AddComponent<HorizontalLayoutGroup>();
                hlg.padding = new RectOffset(6, 10, 6, 6);
                hlg.spacing = 11f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;

                // 左侧古铜菱形选中标识
                var selDiamond = CreateText("SelMark", row.transform, isSelected ? "◆" : string.Empty, 12f, ColTextLight, FontStyles.Bold, TextAlignmentOptions.Center);
                var sdLe = selDiamond.gameObject.AddComponent<LayoutElement>();
                sdLe.minWidth = 14f;
                sdLe.preferredWidth = 14f;
                sdLe.flexibleWidth = 0f;

                // 50×50 雕花古铜框图标
                CreateOrnateIconFrame("IconFrame", row.transform, 50f, out var img);
                img.sprite = item.Icon;

                // 名称与副标题
                var textBox = CreateUIObject("TextBox", row.transform);
                textBox.AddComponent<LayoutElement>().flexibleWidth = 1f;
                var tbVlg = textBox.AddComponent<VerticalLayoutGroup>();
                tbVlg.spacing = 2f;
                tbVlg.childAlignment = TextAnchor.MiddleLeft;
                tbVlg.childControlWidth = true;
                tbVlg.childControlHeight = true;
                tbVlg.childForceExpandWidth = true;
                tbVlg.childForceExpandHeight = false;

                Color titleCol = isSelected ? ColTextLight : ColTextBody;
                Color subCol = isSelected ? new Color(0.92f, 0.85f, 0.76f, 0.94f) : ColTextMuted;
                var tTxt = CreateText("Title", textBox.transform, item.Title, 16f, titleCol, FontStyles.Bold, TextAlignmentOptions.Left);
                tTxt.overflowMode = TextOverflowModes.Ellipsis;
                tTxt.enableWordWrapping = false;

                var sTxt = CreateText("Sub", textBox.transform, item.Subtitle, 12.5f, subCol, FontStyles.Normal, TextAlignmentOptions.Left);
                sTxt.overflowMode = TextOverflowModes.Ellipsis;
                sTxt.enableWordWrapping = false;

                // 右侧精致状态小印章 / 淡灰斜体文字（绝不拉伸成大色块）
                bool isTransparentBadge = item.BadgeBg.a < 0.02f;
                var badgeGo = CreatePanel("Badge", row.transform, isTransparentBadge ? ColTransparent : item.BadgeBg, !isTransparentBadge);
                var bLe = badgeGo.AddComponent<LayoutElement>();
                bLe.minWidth = 64f;
                bLe.minHeight = 24f;
                bLe.preferredHeight = 24f;
                bLe.flexibleWidth = 0f;
                bLe.flexibleHeight = 0f;
                var bHlg = badgeGo.AddComponent<HorizontalLayoutGroup>();
                bHlg.padding = new RectOffset(8, 8, 2, 2);
                bHlg.childAlignment = TextAnchor.MiddleCenter;
                bHlg.childControlWidth = true;
                bHlg.childControlHeight = true;
                bHlg.childForceExpandWidth = false;
                bHlg.childForceExpandHeight = false;

                Color badgeTextCol = (isSelected && isTransparentBadge) ? new Color(0.88f, 0.82f, 0.74f, 0.90f) : item.BadgeFg;
                FontStyles badgeStyle = isTransparentBadge ? FontStyles.Italic : FontStyles.Bold;
                CreateText("BadgeTxt", badgeGo.transform, item.BadgeText, 12.5f, badgeTextCol, badgeStyle, TextAlignmentOptions.Center);

                if (i < _cachedItems.Count - 1)
                {
                    CreateHorizontalDivider($"RowDiv_{i}", rowWrap.transform);
                }
            }

            if (resetScroll && _listScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                _listScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        // =====================================================================
        // 右栏详情与交互区渲染
        // =====================================================================
        private void RefreshDetailPane()
        {
            ClearChildren(_detailActionContainer);

            CatalogItemModel item = null;
            for (int i = 0; i < _cachedItems.Count; i++)
            {
                if (string.Equals(_cachedItems[i].Key, _selectedItemKey, StringComparison.OrdinalIgnoreCase))
                {
                    item = _cachedItems[i];
                    break;
                }
            }

            if (item == null || _currentUnit == null)
            {
                _detailIcon.sprite = null;
                _detailTitle.text = "请选择项目";
                _detailSubtitle.text = string.Empty;
                _detailBadgeBg.color = ColBadgeLockedBg;
                _detailBadgeText.text = string.Empty;
                _detailDescText.text = "在左侧列表中点击任意阶层、操作系统、天陨铁锻体或赛博植入物即可查阅完整规则说明。";
                return;
            }

            _detailIcon.sprite = item.Icon;
            _detailTitle.text = item.Title;
            _detailSubtitle.text = item.Subtitle;
            bool badgeTransparent = item.BadgeBg.a < 0.02f;
            _detailBadgeBg.sprite = badgeTransparent ? _solidSprite : _borderSprite;
            _detailBadgeBg.type = badgeTransparent ? Image.Type.Simple : Image.Type.Sliced;
            _detailBadgeBg.color = item.BadgeBg;
            _detailBadgeText.color = item.BadgeFg;
            _detailBadgeText.fontStyle = badgeTransparent ? FontStyles.Italic : FontStyles.Bold;
            _detailBadgeText.text = item.BadgeText;
            _detailDescText.text = FormatRuleRichText(item.DescRaw);

            bool inCombat = Game.Instance?.Player?.IsInCombat == true;
            bool isDead = _currentUnit.Descriptor?.State?.IsDead == true;
            bool actionBlocked = inCombat || isDead;

            if (isDead)
            {
                var warn = CreatePanel("DeadWarn", _detailActionContainer, ColStatusErrorBg, true);
                var wVlg = warn.AddComponent<VerticalLayoutGroup>();
                wVlg.padding = new RectOffset(10, 10, 8, 8);
                wVlg.childControlWidth = true;
                wVlg.childControlHeight = true;
                CreateText("DeadWarnTxt", warn.transform, $"{_currentUnit.CharacterName} 当前已阵亡，须先复活后再施行义体手术或调整配置（当前仅可查阅档案）。", 14f, ColBadgePendingFg, FontStyles.Bold, TextAlignmentOptions.Left);
            }

            if (inCombat)
            {
                var warn = CreatePanel("CombatWarn", _detailActionContainer, ColStatusErrorBg, true);
                var wVlg = warn.AddComponent<VerticalLayoutGroup>();
                wVlg.padding = new RectOffset(10, 10, 8, 8);
                wVlg.childControlWidth = true;
                wVlg.childControlHeight = true;
                CreateText("WarnTxt", warn.transform, "当前处于战斗状态，无法执行义体手术或更改植入配置，请脱战后再试。", 14f, ColBadgePendingFg, FontStyles.Bold, TextAlignmentOptions.Left);
            }

            if (item.TierIndex >= 0)
            {
                BuildTierActionArea(_currentUnit, item.TierIndex, actionBlocked);
            }
            else if (item.OptionEntry != null)
            {
                BuildOptionActionArea(_currentUnit, item.OptionEntry, actionBlocked);
            }

            if (_detailDescScrollRect != null)
            {
                if (_detailDescScrollRect.content != null)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_detailDescScrollRect.content);
                Canvas.ForceUpdateCanvases();
                _detailDescScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void BuildTierActionArea(UnitEntityData unit, int t, bool inCombat)
        {
            bool hasBase = MechRankHelper.HasImplantBase(unit);
            int currentTier = MechRankHelper.GetAscensionTier(unit);
            bool done = t == 0 ? hasBase : currentTier >= t;
            bool isNext = t == 0 ? !hasBase : (hasBase && currentTier == t - 1);
            bool hasFw = t == 0 || MechSurgeryService.PartyHasItem(MechSurgeryService.GetFirmwareItemGuid(t));
            bool cheat = Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat;

            var box = CreateUIObject("TierActionCard", _detailActionContainer);
            var vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 6, 6);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            if (done)
            {
                CreateText("DoneInfo", box.transform, $"{unit.CharacterName} 已完成此阶校准。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Center);
                return;
            }

            if (!isNext)
            {
                string req = t == 1 ? "请先为该角色完成零阶「义体植入系统」启程改造。" : $"请先完成上一阶（{MechSurgeryService.ToRoman(t - 1)}阶）校准。";
                CreateText("LockedInfo", box.transform, req, 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Center);
                return;
            }

            if (!hasFw && !cheat)
            {
                CreateText("NeedFw", box.transform, $"团队背包中尚未持有「核心固件 · {MechSurgeryService.ToRoman(t)}型」。请在冒险旅途中寻获对应核心固件后再来校准。", 14.5f, ColBadgePendingFg, FontStyles.Normal, TextAlignmentOptions.Center);
                return;
            }

            int dc = MechSurgeryService.GetTierDc(t);
            int cost = MechSurgeryService.GetTierCost(t);
            CreateText("ProcedureHint", box.transform, BuildSurgeryChannelSummary(dc, cost), 13.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Center);

            string btnLabel = t == 0 ? "施行启程校准" : $"施行 {MechSurgeryService.ToRoman(t)} 阶校准";
            var btn = CreateCenteredPrimaryButton("DoTierSurgeryBtn", box.transform, btnLabel, 44f, () =>
            {
                bool ok = t == 0
                    ? MechSurgeryService.InstallBaseSystem(unit, _selectedChannel, out string msg)
                    : MechSurgeryService.UpgradeToTier(unit, t, _selectedChannel, out msg);
                SetStatus(msg, ok ? 1 : 2);
                RefreshAll(resetListScroll: false);
            });
            btn.interactable = !inCombat;
        }

        private void BuildOptionActionArea(UnitEntityData unit, MechOptionEntry entry, bool inCombat)
        {
            var box = CreateUIObject("OptionActionCard", _detailActionContainer);
            var vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(8, 8, 6, 6);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            int tier = MechRankHelper.GetAscensionTier(unit);

            switch (entry.Category)
            {
                case MechOptionCategory.OperatingSystem:
                {
                    string installed = MechSurgeryService.GetInstalledOsGuid(unit);
                    if (string.Equals(installed, entry.Guid, StringComparison.OrdinalIgnoreCase))
                    {
                        CreateText("Info", box.transform, $"{unit.CharacterName} 当前已载入此核心操作系统。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Center);
                        var unBtn = CreateCenteredSecondaryButton("UninstallOsBtn", box.transform, $"付费卸载核心系统（{MechSurgeryService.CostUninstallMajor:N0} 金币 · 免检定）", 38f, () =>
                        {
                            bool ok = MechSurgeryService.UninstallOperatingSystem(unit, out string msg);
                            SetStatus(msg, ok ? 1 : 2, isUninstall: ok);
                            RefreshAll(resetListScroll: false);
                        });
                        unBtn.interactable = !inCombat;
                    }
                    else if (installed != null)
                    {
                        CreateText("Info", box.transform, "该角色已选定另一套核心操作系统。如需改换，请先选中当前已载入系统执行付费卸载。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (tier < 1)
                    {
                        CreateText("Info", box.transform, "需先完成「一阶校准」，方可载入核心操作系统。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else
                    {
                        var btn = CreateCenteredPrimaryButton("InstallOsBtn", box.transform, $"载入核心系统：{entry.NameZh}", 44f, () =>
                        {
                            bool ok = MechSurgeryService.SelectOperatingSystem(unit, entry.Guid, out string msg);
                            SetStatus(msg, ok ? 1 : 2);
                            RefreshAll(resetListScroll: false);
                        });
                        btn.interactable = !inCombat;
                    }
                    break;
                }

                case MechOptionCategory.Skymetal:
                {
                    bool has = HasFeature(unit, entry.Guid);
                    int unl = MechRankHelper.GetUnlockedSkymetalSlots(unit);
                    int ins = MechRankHelper.GetInstalledSkymetalCount(unit);
                    if (has)
                    {
                        CreateText("Info", box.transform, $"{unit.CharacterName} 已铸入此天陨铁锻体。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Center);
                        var unBtn = CreateCenteredSecondaryButton("UninstallSkyBtn", box.transform, $"熔解卸除此锻体（{MechSurgeryService.CostUninstallMinor:N0} 金币 · 免检定）", 38f, () =>
                        {
                            bool ok = MechSurgeryService.UninstallSkymetal(unit, entry.Guid, out string msg);
                            SetStatus(msg, ok ? 1 : 2, isUninstall: ok);
                            RefreshAll(resetListScroll: false);
                        });
                        unBtn.interactable = !inCombat;
                    }
                    else if (unl <= 0)
                    {
                        CreateText("Info", box.transform, "需先完成「一阶校准」以解锁首个天陨铁锻体槽位。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (ins >= unl)
                    {
                        CreateText("Info", box.transform, $"当前天陨铁锻体槽位已满（{ins}/{unl}），可卸除已有锻体以腾出槽位，或推进阶层解锁新槽位。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else
                    {
                        var btn = CreateCenteredPrimaryButton("InstallSkyBtn", box.transform, $"铸入天陨铁：{entry.NameZh}（余 {unl - ins} 槽）", 44f, () =>
                        {
                            bool ok = MechSurgeryService.InstallSkymetal(unit, entry.Guid, out string msg);
                            SetStatus(msg, ok ? 1 : 2);
                            RefreshAll(resetListScroll: false);
                        });
                        btn.interactable = !inCombat;
                    }
                    break;
                }

                case MechOptionCategory.Implant:
                {
                    bool has = HasFeature(unit, entry.Guid);
                    int unl = MechRankHelper.GetUnlockedImplantSlots(unit);
                    int ins = MechRankHelper.GetInstalledImplantCount(unit);
                    int max = MechRankHelper.GetMaxImplantSlots(unit);

                    if (!has)
                    {
                        if (unl <= 0)
                        {
                            CreateText("Info", box.transform, "需先完成「二阶校准」以解锁首个赛博植入物槽位。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                        }
                        else if (ins >= unl)
                        {
                            CreateText("Info", box.transform, $"当前赛博植入物槽位已满（{ins}/{unl}，该角色上限 {max}），可先摘除已有植入物以腾出槽位。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                        }
                        else
                        {
                            var btn = CreateCenteredPrimaryButton("InstallImpBtn", box.transform, $"植入模块：{entry.NameZh}（余 {unl - ins} 槽）", 44f, () =>
                            {
                                bool ok = MechSurgeryService.InstallImplant(unit, entry.Guid, out string msg);
                                SetStatus(msg, ok ? 1 : 2);
                                if (ok)
                                {
                                    _activeSubChoiceSlot = FindFirstPendingSlotForImplant(unit, entry.Guid);
                                    _pendingChoiceKey = string.Empty;
                                }
                                RefreshAll(resetListScroll: false);
                            });
                            btn.interactable = !inCombat;
                        }
                    }
                    else
                    {
                        if (IsSubChoiceImplant(entry.Guid))
                        {
                            BuildImplantSubChoicePanel(box.transform, unit, entry.Guid, inCombat);
                        }
                        else
                        {
                            CreateText("Info", box.transform, $"{unit.CharacterName} 已植入此赛博模块，相关强化已生效。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Center);
                        }

                        if (MechSurgeryService.CanUninstallImplantSingle(entry.Guid))
                        {
                            CreateHorizontalDivider("ImpUnDiv", box.transform);
                            var unBtn = CreateCenteredSecondaryButton("UninstallImpBtn", box.transform, $"摘除此植入物（{MechSurgeryService.CostUninstallMinor:N0} 金币 · 免检定）", 38f, () =>
                            {
                                bool ok = MechSurgeryService.UninstallImplant(unit, entry.Guid, out string msg);
                                SetStatus(msg, ok ? 1 : 2, isUninstall: ok);
                                if (ok) _pendingChoiceKey = string.Empty;
                                RefreshAll(resetListScroll: false);
                            });
                            unBtn.interactable = !inCombat;
                        }
                        else
                        {
                            CreateText("LockNote", box.transform, "注：此模块涉及普通超魔前置链与法术书配置，为防专长异常不支持单件卸载；如需更换请使用左下角维护工具执行整套重置。", 12.5f, ColTextMuted, FontStyles.Italic, TextAlignmentOptions.Left);
                        }
                    }
                    break;
                }

                case MechOptionCategory.Capstone:
                {
                    string installed = MechSurgeryService.GetInstalledCapstoneGuid(unit);
                    if (string.Equals(installed, entry.Guid, StringComparison.OrdinalIgnoreCase))
                    {
                        CreateText("Info", box.transform, $"{unit.CharacterName} 已启封此终极飞升核心。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Center);
                        var unBtn = CreateCenteredSecondaryButton("UninstallCapBtn", box.transform, $"付费卸除终极核心（{MechSurgeryService.CostUninstallMajor:N0} 金币 · 免检定）", 38f, () =>
                        {
                            bool ok = MechSurgeryService.UninstallCapstone(unit, out string msg);
                            SetStatus(msg, ok ? 1 : 2, isUninstall: ok);
                            RefreshAll(resetListScroll: false);
                        });
                        unBtn.interactable = !inCombat;
                    }
                    else if (installed != null)
                    {
                        CreateText("Info", box.transform, "该角色已选定另一项终极飞升核心。如需改换，请先选中当前核心执行付费卸除。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (tier < 5)
                    {
                        CreateText("Info", box.transform, "需先完成「五阶圆满」校准，方可启封终极飞升核心。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else
                    {
                        var btn = CreateCenteredPrimaryButton("InstallCapBtn", box.transform, $"启封终极核心：{entry.NameZh}", 44f, () =>
                        {
                            bool ok = MechSurgeryService.SelectCapstone(unit, entry.Guid, out string msg);
                            SetStatus(msg, ok ? 1 : 2);
                            RefreshAll(resetListScroll: false);
                        });
                        btn.interactable = !inCombat;
                    }
                    break;
                }

                case MechOptionCategory.Act4Branch:
                {
                    bool hasAbyss = MechRankHelper.HasAct4Abyss(unit);
                    bool hasStarship = MechRankHelper.HasAct4Starship(unit);
                    bool hasHarmony = MechRankHelper.HasAct5Harmony(unit);
                    bool isThis = (entry.Guid == ModGuids.MechV3.Act4_AbyssOverclock_Feature && hasAbyss) ||
                                  (entry.Guid == ModGuids.MechV3.Act4_StarshipCalib_Feature && hasStarship);
                    bool hasMod = MechSurgeryService.PartyHasItem(ModGuids.MechV3.Item_AbyssFurnaceModule);
                    bool cheat = Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat;

                    if (isThis)
                    {
                        CreateText("Info", box.transform, $"{unit.CharacterName} 当前已行进于此分支路线。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Center);
                        if (!hasHarmony)
                        {
                            var unBtn = CreateCenteredSecondaryButton("UninstallAct4Btn", box.transform, $"合流前改换分支（{MechSurgeryService.CostUninstallMajor:N0} 金币 · 免检定）", 38f, () =>
                            {
                                bool ok = MechSurgeryService.UninstallAct4Branch(unit, out string msg);
                                SetStatus(msg, ok ? 1 : 2, isUninstall: ok);
                                RefreshAll(resetListScroll: false);
                            });
                            unBtn.interactable = !inCombat;
                        }
                    }
                    else if (hasHarmony)
                    {
                        CreateText("Info", box.transform, "该角色已完成终局「星渊同谐」合流升华。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Left);
                    }
                    else if (hasAbyss || hasStarship)
                    {
                        CreateText("Info", box.transform, "该角色已择定另一条深渊歧路分支。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (tier < 5)
                    {
                        CreateText("Info", box.transform, "需先完成「五阶圆满」校准，方可开启深渊歧路抉择。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (!hasMod && !cheat)
                    {
                        CreateText("Info", box.transform, "团队背包中尚未持有「深渊熔炉模块」。", 14.5f, ColBadgePendingFg, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else
                    {
                        CreateText("ProcHint", box.transform, BuildSurgeryChannelSummary(MechSurgeryService.DcAct4, MechSurgeryService.CostAct4), 13.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Center);
                        var btn = CreateCenteredPrimaryButton("SelectAct4Btn", box.transform, $"择定分支：{entry.NameZh}", 44f, () =>
                        {
                            bool ok = MechSurgeryService.SelectAct4Branch(unit, entry.Guid, _selectedChannel, out string msg);
                            SetStatus(msg, ok ? 1 : 2);
                            RefreshAll(resetListScroll: false);
                        });
                        btn.interactable = !inCombat;
                    }
                    break;
                }

                case MechOptionCategory.Act5Harmony:
                {
                    bool hasAbyss = MechRankHelper.HasAct4Abyss(unit);
                    bool hasStarship = MechRankHelper.HasAct4Starship(unit);
                    bool hasHarmony = MechRankHelper.HasAct5Harmony(unit);
                    bool hasStab = MechSurgeryService.PartyHasItem(ModGuids.MechV3.Item_AstralStabilizer);
                    bool cheat = Main.Settings.AllowFreeSurgeryCheat && _selectedChannel == SurgeryChannel.FreeCheat;

                    if (hasHarmony)
                    {
                        CreateText("Info", box.transform, $"{unit.CharacterName} 已完成「星渊同谐」合流升华。", 15f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Left);
                    }
                    else if (tier < 5)
                    {
                        CreateText("Info", box.transform, "需先完成「五阶圆满」校准并择定深渊歧路分支，方可合流。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (!hasAbyss && !hasStarship)
                    {
                        CreateText("Info", box.transform, "请先择定深渊歧路分支（深渊血肉超频或星舰稳态校准），再执行星渊同谐合流。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else if (!hasStab && !cheat)
                    {
                        CreateText("Info", box.transform, "团队背包中尚未持有「星渊同谐稳定器」。", 14.5f, ColBadgePendingFg, FontStyles.Normal, TextAlignmentOptions.Left);
                    }
                    else
                    {
                        CreateText("ProcHint", box.transform, BuildSurgeryChannelSummary(MechSurgeryService.DcAct5, MechSurgeryService.CostAct5), 13.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Center);
                        var btn = CreateCenteredPrimaryButton("DoAct5Btn", box.transform, "施行星渊同谐合流净化", 44f, () =>
                        {
                            bool ok = MechSurgeryService.PerformAct5Harmony(unit, _selectedChannel, out string msg);
                            SetStatus(msg, ok ? 1 : 2);
                            RefreshAll(resetListScroll: false);
                        });
                        btn.interactable = !inCombat;
                    }
                    break;
                }
            }
        }

        // =====================================================================
        // 4 项自选子项多列按钮网格（彻底告别 < > 箭头；武器带中文即时筛选）
        // =====================================================================
        private sealed class SlotDescriptor
        {
            public int SlotIndex;
            public string ShortTitle;
            public string LedgerGuid;
            public int RequiredLevel;
        }

        private sealed class ChoiceCandidate
        {
            public string Key;
            public string DisplayName;
            public string SearchName;
            public string VanillaGuid;
            public SpellSchool? School;
            public WeaponCategory? WeaponCat;
            public bool AlreadyGrantedByMech;
            public bool AlreadyOwnedNatively;
        }

        private static bool IsSubChoiceImplant(string guid)
        {
            return string.Equals(guid, ModGuids.MechV3.Imp_MetamagicCoproc_Feature, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(guid, ModGuids.MechV3.Imp_ServoArm_Feature, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(guid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(guid, ModGuids.MechV3.Imp_MithralPlating_Feature, StringComparison.OrdinalIgnoreCase);
        }

        private static List<SlotDescriptor> GetSlotsForImplant(string implantGuid)
        {
            var slots = new List<SlotDescriptor>(5);
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MetamagicCoproc_Feature, StringComparison.OrdinalIgnoreCase))
            {
                slots.Add(new SlotDescriptor { SlotIndex = 1, ShortTitle = "超魔专长", LedgerGuid = MechSurgeryService.LedgerGuids.Metamagic_Slot1, RequiredLevel = 1 });
                slots.Add(new SlotDescriptor { SlotIndex = 2, ShortTitle = "偏好超魔 I", LedgerGuid = MechSurgeryService.LedgerGuids.Metamagic_Slot2, RequiredLevel = 1 });
                slots.Add(new SlotDescriptor { SlotIndex = 3, ShortTitle = "神话专攻 I", LedgerGuid = MechSurgeryService.LedgerGuids.Metamagic_Slot3, RequiredLevel = 9 });
                slots.Add(new SlotDescriptor { SlotIndex = 4, ShortTitle = "偏好超魔 II", LedgerGuid = MechSurgeryService.LedgerGuids.Metamagic_Slot4, RequiredLevel = 13 });
                slots.Add(new SlotDescriptor { SlotIndex = 5, ShortTitle = "神话专攻 II", LedgerGuid = MechSurgeryService.LedgerGuids.Metamagic_Slot5, RequiredLevel = 13 });
            }
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ServoArm_Feature, StringComparison.OrdinalIgnoreCase))
            {
                slots.Add(new SlotDescriptor { SlotIndex = 1, ShortTitle = "神话近战 I", LedgerGuid = MechSurgeryService.LedgerGuids.ServoArm_Slot1, RequiredLevel = 1 });
                slots.Add(new SlotDescriptor { SlotIndex = 2, ShortTitle = "神话近战 II", LedgerGuid = MechSurgeryService.LedgerGuids.ServoArm_Slot2, RequiredLevel = 11 });
            }
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase))
            {
                slots.Add(new SlotDescriptor { SlotIndex = 1, ShortTitle = "武器专攻(神话)", LedgerGuid = MechSurgeryService.LedgerGuids.VisualCortex_Slot1, RequiredLevel = 1 });
                slots.Add(new SlotDescriptor { SlotIndex = 2, ShortTitle = "精通重击(神话)", LedgerGuid = MechSurgeryService.LedgerGuids.VisualCortex_Slot2, RequiredLevel = 11 });
            }
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MithralPlating_Feature, StringComparison.OrdinalIgnoreCase))
            {
                slots.Add(new SlotDescriptor { SlotIndex = 1, ShortTitle = "神话防护自选", LedgerGuid = MechSurgeryService.LedgerGuids.MithralPlating_Slot1, RequiredLevel = 1 });
            }
            return slots;
        }

        private static int FindFirstPendingSlotForImplant(UnitEntityData unit, string implantGuid)
        {
            if (unit == null || !IsSubChoiceImplant(implantGuid))
                return 1;
            int lv = unit.Progression?.CharacterLevel ?? 1;
            var slots = GetSlotsForImplant(implantGuid);
            for (int i = 0; i < slots.Count; i++)
            {
                if (lv >= slots[i].RequiredLevel && !MechSurgeryService.HasLedger(unit, slots[i].LedgerGuid))
                    return slots[i].SlotIndex;
            }
            return slots.Count > 0 ? slots[0].SlotIndex : 1;
        }

        private static int GetPendingCountForImplant(UnitEntityData unit, string implantGuid)
        {
            if (unit == null || !IsSubChoiceImplant(implantGuid))
                return 0;
            int lv = unit.Progression?.CharacterLevel ?? 1;
            int count = 0;
            var slots = GetSlotsForImplant(implantGuid);
            for (int i = 0; i < slots.Count; i++)
            {
                if (lv >= slots[i].RequiredLevel && !MechSurgeryService.HasLedger(unit, slots[i].LedgerGuid))
                    count++;
            }
            return count;
        }

        private void BuildImplantSubChoicePanel(Transform parent, UnitEntityData unit, string implantGuid, bool inCombat)
        {
            var slots = GetSlotsForImplant(implantGuid);
            if (slots.Count == 0)
                return;

            int lv = unit.Progression?.CharacterLevel ?? 1;
            var ledgerPart = unit.Get<UnitPartMechAscensionLedger>();

            // 确保当前激活槽位在合法范围内
            SlotDescriptor activeSlot = null;
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].SlotIndex == _activeSubChoiceSlot)
                {
                    activeSlot = slots[i];
                    break;
                }
            }
            if (activeSlot == null)
            {
                _activeSubChoiceSlot = FindFirstPendingSlotForImplant(unit, implantGuid);
                for (int i = 0; i < slots.Count; i++)
                {
                    if (slots[i].SlotIndex == _activeSubChoiceSlot)
                    {
                        activeSlot = slots[i];
                        break;
                    }
                }
            }
            if (activeSlot == null)
                activeSlot = slots[0];

            CreateText("SubChoiceTitle", parent, "自选专长配置（点击下方选项直接选定）", 15.5f, ColTextTitle, FontStyles.Bold, TextAlignmentOptions.Left);

            // 槽位切换胶囊行
            var slotRow = CreateHorizontalRow("SlotTabs", parent, 6f);
            for (int i = 0; i < slots.Count; i++)
            {
                var s = slots[i];
                bool done = MechSurgeryService.HasLedger(unit, s.LedgerGuid);
                bool unlocked = lv >= s.RequiredLevel;
                bool isSel = s.SlotIndex == activeSlot.SlotIndex;

                Color bg = isSel
                    ? ColBtnPrimary
                    : (done ? ColBadgeDoneBg : (unlocked ? ColBadgePendingBg : ColBadgeLockedBg));
                Color fg = isSel
                    ? ColTextLight
                    : (done ? ColBadgeDoneFg : (unlocked ? ColBadgePendingFg : ColBadgeLockedFg));

                string suffix = done ? "（已定）" : (unlocked ? "（待选）" : $"（{s.RequiredLevel}级）");
                var pill = CreatePanel($"SlotPill_{s.SlotIndex}", slotRow.transform, bg, true);
                var pLe = pill.AddComponent<LayoutElement>();
                pLe.flexibleWidth = 1f;
                pLe.minHeight = 34f;
                var pBtn = pill.AddComponent<Button>();
                ConfigureButtonColors(pBtn, Color.white, new Color(0.95f, 0.92f, 0.86f, 1f), new Color(0.86f, 0.80f, 0.72f, 1f), Color.white);
                int capturedSlot = s.SlotIndex;
                pBtn.onClick.AddListener(() =>
                {
                    PlayUiSound(UISoundType.ButtonClick);
                    _activeSubChoiceSlot = capturedSlot;
                    _pendingChoiceKey = string.Empty;
                    RefreshDetailPane();
                });

                var pTxt = CreateText("Lbl", pill.transform, s.ShortTitle + suffix, 12.5f, fg, FontStyles.Bold, TextAlignmentOptions.Center);
                StretchFill(pTxt.rectTransform, 4f, 2f, 4f, 2f);
            }

            // 当前槽位状态：已选 / 等级未达 / 待选网格
            bool activeDone = MechSurgeryService.HasLedger(unit, activeSlot.LedgerGuid);
            if (activeDone)
            {
                var entry = ledgerPart?.FindByLedger(activeSlot.LedgerGuid);
                string grantedLabel = entry != null && !string.IsNullOrEmpty(entry.LabelZh)
                    ? entry.LabelZh + (entry.WasCompensated ? "（因原生已习得，已自动转为数值补偿）" : string.Empty)
                    : "已完成选定";
                var doneCard = CreatePanel("SlotDoneCard", parent, ColBadgeDoneBg, false);
                var dVlg = doneCard.AddComponent<VerticalLayoutGroup>();
                dVlg.padding = new RectOffset(10, 10, 8, 8);
                dVlg.childControlWidth = true;
                dVlg.childControlHeight = true;
                CreateText("DoneLabel", doneCard.transform, $"当前项已确认：{grantedLabel}", 14.5f, ColBadgeDoneFg, FontStyles.Bold, TextAlignmentOptions.Left);
                return;
            }

            if (lv < activeSlot.RequiredLevel)
            {
                CreateText("SlotLocked", parent, $"角色等级达到 {activeSlot.RequiredLevel} 级后即可解锁此项自选（当前 {lv} 级）。", 14.5f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
                return;
            }

            bool isWeaponSelector = string.Equals(implantGuid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase);
            var candidates = BuildCandidatesForSlot(unit, ledgerPart, implantGuid, activeSlot.SlotIndex);
            int colCount = DetermineGridColumns(implantGuid, activeSlot.SlotIndex);

            // 独立的候选网格+确认按钮容器：输入框值变化时只重建此容器，绝不销毁 TMP_InputField 导致中文输入失焦
            var gridHostGo = CreateUIObject("ChoiceGridHost", parent);
            var gridHostVlg = gridHostGo.AddComponent<VerticalLayoutGroup>();
            gridHostVlg.spacing = 8f;
            gridHostVlg.childControlWidth = true;
            gridHostVlg.childControlHeight = true;
            gridHostVlg.childForceExpandWidth = true;
            gridHostVlg.childForceExpandHeight = false;
            var gridHost = gridHostGo.GetComponent<RectTransform>();

            // 武器分类（38项）顶部中文/英文即时筛选框（位于 gridHost 上方，保持焦点稳定）
            if (isWeaponSelector)
            {
                BuildWeaponSearchInput(parent, () =>
                {
                    RebuildSubChoiceGrid(gridHost, unit, implantGuid, activeSlot.SlotIndex, candidates, colCount, isWeaponSelector, inCombat);
                });
                gridHostGo.transform.SetAsLastSibling();
            }

            RebuildSubChoiceGrid(gridHost, unit, implantGuid, activeSlot.SlotIndex, candidates, colCount, isWeaponSelector, inCombat);
        }

        private void RebuildSubChoiceGrid(
            RectTransform gridHost,
            UnitEntityData unit,
            string implantGuid,
            int slotIndex,
            List<ChoiceCandidate> candidates,
            int colCount,
            bool isWeaponSelector,
            bool inCombat)
        {
            ClearChildren(gridHost);

            var filtered = new List<ChoiceCandidate>(candidates.Count);
            string query = isWeaponSelector ? (_weaponSearchQuery ?? string.Empty).Trim() : string.Empty;

            for (int i = 0; i < candidates.Count; i++)
            {
                if (!string.IsNullOrEmpty(query) &&
                    candidates[i].SearchName.IndexOf(query, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                filtered.Add(candidates[i]);
            }

            ChoiceCandidate selectedCand = null;
            for (int i = 0; i < filtered.Count; i++)
            {
                if (string.Equals(filtered[i].Key, _pendingChoiceKey, StringComparison.OrdinalIgnoreCase) &&
                    !filtered[i].AlreadyGrantedByMech)
                {
                    selectedCand = filtered[i];
                    break;
                }
            }

            if (filtered.Count == 0)
            {
                CreateText("NoMatch", gridHost, "未找到匹配的武器分类，请调整筛选关键词。", 14f, ColTextMuted, FontStyles.Normal, TextAlignmentOptions.Left);
            }
            else
            {
                var gridBox = CreateUIObject("ChoiceGrid", gridHost);
                var gridVlg = gridBox.AddComponent<VerticalLayoutGroup>();
                gridVlg.spacing = 6f;
                gridVlg.childControlWidth = true;
                gridVlg.childControlHeight = true;
                gridVlg.childForceExpandWidth = true;
                gridVlg.childForceExpandHeight = false;

                for (int r = 0; r < filtered.Count; r += colCount)
                {
                    var rowGo = CreateHorizontalRow($"GridRow_{r}", gridBox.transform, 6f);
                    for (int c = 0; c < colCount; c++)
                    {
                        int idx = r + c;
                        if (idx >= filtered.Count)
                        {
                            var spacer = CreateUIObject("Spacer", rowGo.transform);
                            spacer.AddComponent<LayoutElement>().flexibleWidth = 1f;
                            continue;
                        }

                        var cand = filtered[idx];
                        bool isPicked = selectedCand != null && ReferenceEquals(selectedCand, cand);

                        Color btnBg;
                        Color txtCol;
                        string label = cand.DisplayName;
                        if (cand.AlreadyGrantedByMech)
                        {
                            btnBg = ColBadgeLockedBg;
                            txtCol = ColBadgeLockedFg;
                            label += "\n<size=11>（已授予）</size>";
                        }
                        else if (isPicked)
                        {
                            btnBg = ColBtnPrimary;
                            txtCol = ColTextLight;
                            if (cand.AlreadyOwnedNatively)
                                label += "\n<size=11>（已习得·转补偿）</size>";
                        }
                        else if (cand.AlreadyOwnedNatively)
                        {
                            btnBg = ColBadgePendingBg;
                            txtCol = ColBadgePendingFg;
                            label += "\n<size=11>（已习得·转补偿）</size>";
                        }
                        else
                        {
                            btnBg = ColSubPanelBg;
                            txtCol = ColTextBody;
                        }

                        var cell = CreatePanel($"Cand_{idx}", rowGo.transform, btnBg, true);
                        var cLe = cell.AddComponent<LayoutElement>();
                        cLe.flexibleWidth = 1f;
                        cLe.minHeight = (isWeaponSelector || cand.AlreadyOwnedNatively || cand.AlreadyGrantedByMech) ? 48f : 36f;

                        var cBtn = cell.AddComponent<Button>();
                        ConfigureButtonColors(cBtn, Color.white, new Color(0.95f, 0.92f, 0.86f, 1f), new Color(0.86f, 0.80f, 0.72f, 1f), Color.white);
                        cBtn.interactable = !cand.AlreadyGrantedByMech;
                        string capturedKey = cand.Key;
                        cBtn.onClick.AddListener(() =>
                        {
                            PlayUiSound(UISoundType.ButtonClick);
                            _pendingChoiceKey = capturedKey;
                            RebuildSubChoiceGrid(gridHost, unit, implantGuid, slotIndex, candidates, colCount, isWeaponSelector, inCombat);
                        });

                        var cLbl = CreateText("Label", cell.transform, label, 13.5f, txtCol, isPicked ? FontStyles.Bold : FontStyles.Normal, TextAlignmentOptions.Center);
                        cLbl.richText = true;
                        StretchFill(cLbl.rectTransform, 6f, 3f, 6f, 3f);
                    }
                }
            }

            string confirmText;
            if (selectedCand == null)
            {
                confirmText = "请先在上方列表中点选一项能力";
            }
            else
            {
                string shortName = selectedCand.DisplayName;
                int nl = shortName.IndexOf('\n');
                if (nl > 0) shortName = shortName.Substring(0, nl);
                confirmText = selectedCand.AlreadyOwnedNatively
                    ? $"确认授予：{shortName}（已习得 · 自动转为数值补偿）"
                    : $"确认授予：{shortName}";
            }

            var confirmBtn = CreateActionButton("ConfirmSubChoiceBtn", gridHost, confirmText, true, 42f, () =>
            {
                if (selectedCand == null)
                    return;

                bool ok = ExecuteSubChoiceGrant(unit, implantGuid, slotIndex, selectedCand, out string msg);
                SetStatus(msg, ok ? 1 : 2);
                if (ok)
                {
                    _pendingChoiceKey = string.Empty;
                    _activeSubChoiceSlot = FindFirstPendingSlotForImplant(unit, implantGuid);
                }
                RefreshAll(resetListScroll: false);
            });
            confirmBtn.interactable = !inCombat && selectedCand != null;
            LayoutRebuilder.ForceRebuildLayoutImmediate(gridHost);
            if (_detailDescScrollRect?.content != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_detailDescScrollRect.content);
        }

        private void BuildWeaponSearchInput(Transform parent, Action onQueryChanged)
        {
            var row = CreateHorizontalRow("WeaponSearchRow", parent, 6f);
            var rowLe = row.AddComponent<LayoutElement>();
            rowLe.minHeight = 36f;
            rowLe.preferredHeight = 36f;

            var inputBg = CreatePanel("SearchInputBg", row.transform, Color.white, true);
            // TMP_InputField.OnEnable() 会在 AddComponent 瞬间执行，若此时 textComponent/textViewport 仍为 null 会永久跳过初始化；
            // 因此必须先 SetActive(false)，完成全部引用赋值后再重新激活。
            inputBg.SetActive(false);

            var bgImg = inputBg.GetComponent<Image>();
            bgImg.color = new Color(0.98f, 0.96f, 0.91f, 1f);
            var bgLe = inputBg.AddComponent<LayoutElement>();
            bgLe.flexibleWidth = 1f;
            bgLe.minHeight = 34f;

            var viewport = CreateUIObject("TextViewport", inputBg.transform);
            StretchFill(viewport.GetComponent<RectTransform>(), 10f, 4f, 10f, 4f);
            viewport.AddComponent<RectMask2D>();

            var placeholder = CreateText("Placeholder", viewport.transform, "输入武器分组或武器名筛选（例如：重刃、长剑、弓类、射线）...", 14f, new Color(0.50f, 0.43f, 0.35f, 0.85f), FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
            StretchFill(placeholder.rectTransform, 0, 0, 0, 0);

            var textComp = CreateText("Text", viewport.transform, string.Empty, 14.5f, ColTextBody, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            StretchFill(textComp.rectTransform, 0, 0, 0, 0);

            var inputField = inputBg.AddComponent<TMP_InputField>();
            inputField.targetGraphic = bgImg;
            inputField.textViewport = viewport.GetComponent<RectTransform>();
            inputField.textComponent = textComp;
            inputField.placeholder = placeholder;
            inputField.fontAsset = _font;
            inputField.caretColor = ColTextTitle;
            inputField.selectionColor = new Color(0.84f, 0.73f, 0.54f, 0.55f);
            inputField.SetTextWithoutNotify(_weaponSearchQuery);
            inputBg.SetActive(true);

            var clearBtn = CreateActionButton("ClearSearchBtn", row.transform, "清空", false, 34f, () =>
            {
                _weaponSearchQuery = string.Empty;
                inputField.SetTextWithoutNotify(string.Empty);
                onQueryChanged?.Invoke();
            });
            clearBtn.GetComponent<LayoutElement>().minWidth = 64f;
            clearBtn.gameObject.SetActive(!string.IsNullOrEmpty(_weaponSearchQuery));

            inputField.onValueChanged.AddListener(val =>
            {
                _weaponSearchQuery = val ?? string.Empty;
                clearBtn.gameObject.SetActive(!string.IsNullOrEmpty(_weaponSearchQuery));
                onQueryChanged?.Invoke();
            });
        }

        private static int DetermineGridColumns(string implantGuid, int slotIndex)
        {
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MetamagicCoproc_Feature, StringComparison.OrdinalIgnoreCase))
            {
                if (slotIndex == 1) return 3;
                if (slotIndex == 3 || slotIndex == 5) return 4;
                return 2;
            }
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ServoArm_Feature, StringComparison.OrdinalIgnoreCase))
                return 3;
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase))
                return 2;
            return 2;
        }

        private static List<ChoiceCandidate> BuildCandidatesForSlot(
            UnitEntityData unit,
            UnitPartMechAscensionLedger ledgerPart,
            string implantGuid,
            int slotIndex)
        {
            var list = new List<ChoiceCandidate>();

            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MetamagicCoproc_Feature, StringComparison.OrdinalIgnoreCase))
            {
                if (slotIndex == 1)
                {
                    AddVanillaChoiceCandidates(list, unit, ledgerPart, MechImplantCatalog.MetamagicFeats);
                }
                else if (slotIndex == 2 || slotIndex == 4)
                {
                    AddVanillaChoiceCandidates(list, unit, ledgerPart, MechImplantCatalog.FavoriteMetamagics);
                }
                else if (slotIndex == 3 || slotIndex == 5)
                {
                    var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(ModGuids.VanillaV3.SpellFocusMythicFeat);
                    foreach (var sch in MechImplantCatalog.SpellSchools)
                    {
                        bool byMech = ledgerPart != null && ledgerPart.HasNonCompensatedGrant(ModGuids.VanillaV3.SpellFocusMythicFeat, sch.School, null);
                        bool owned = !byMech && bp != null && unit.GetFeature(bp, new FeatureParam(sch.School)) != null;
                        list.Add(new ChoiceCandidate
                        {
                            Key = "school_" + sch.School,
                            DisplayName = sch.NameZh,
                            SearchName = sch.NameZh + " " + sch.NameEn,
                            VanillaGuid = ModGuids.VanillaV3.SpellFocusMythicFeat,
                            School = sch.School,
                            AlreadyGrantedByMech = byMech,
                            AlreadyOwnedNatively = owned
                        });
                    }
                }
            }
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ServoArm_Feature, StringComparison.OrdinalIgnoreCase))
            {
                AddVanillaChoiceCandidates(list, unit, ledgerPart, MechImplantCatalog.ServoArmChoices);
            }
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase))
            {
                string vanillaGuid = slotIndex == 1
                    ? ModGuids.VanillaV3.WeaponFocusMythicFeat
                    : ModGuids.VanillaV3.ImprovedCriticalMythicFeat;
                var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(vanillaGuid);

                foreach (var g in WeaponGroupService.Groups)
                {
                    bool byMech = ledgerPart != null && MechSurgeryService.HasNonCompensatedWeaponGroupGrant(ledgerPart, vanillaGuid, g.Representative);
                    bool owned = false;
                    if (!byMech && bp != null)
                    {
                        for (int m = 0; m < g.Members.Length; m++)
                        {
                            if (unit.GetFeature(bp, new FeatureParam(g.Members[m])) != null)
                            {
                                owned = true;
                                break;
                            }
                        }
                    }

                    string display = string.IsNullOrEmpty(g.ExamplesZh)
                        ? g.NameZh
                        : $"{g.NameZh}\n<size=11><color=#685B4C>{g.ExamplesZh}</color></size>";
                    list.Add(new ChoiceCandidate
                    {
                        Key = "wgrp_" + g.Id,
                        DisplayName = display,
                        SearchName = $"{g.NameZh} {g.NameEn} {g.ExamplesZh} {string.Join(" ", Array.ConvertAll(g.Members, c => c.ToString()))}",
                        VanillaGuid = vanillaGuid,
                        WeaponCat = g.Representative,
                        AlreadyGrantedByMech = byMech,
                        AlreadyOwnedNatively = owned
                    });
                }
            }
            else if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MithralPlating_Feature, StringComparison.OrdinalIgnoreCase))
            {
                AddVanillaChoiceCandidates(list, unit, ledgerPart, MechImplantCatalog.MithralPlatingChoices);
            }

            return list;
        }

        private static void AddVanillaChoiceCandidates(
            List<ChoiceCandidate> list,
            UnitEntityData unit,
            UnitPartMechAscensionLedger ledgerPart,
            VanillaChoiceEntry[] source)
        {
            for (int i = 0; i < source.Length; i++)
            {
                var e = source[i];
                var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(e.Guid);
                bool byMech = ledgerPart != null && ledgerPart.HasNonCompensatedGrant(e.Guid, null, null);
                bool owned = !byMech && bp != null && unit.GetFeature(bp, null) != null;
                list.Add(new ChoiceCandidate
                {
                    Key = e.Guid,
                    DisplayName = e.NameZh,
                    SearchName = e.NameZh + " " + e.NameEn,
                    VanillaGuid = e.Guid,
                    AlreadyGrantedByMech = byMech,
                    AlreadyOwnedNatively = owned
                });
            }
        }

        private static bool ExecuteSubChoiceGrant(
            UnitEntityData unit,
            string implantGuid,
            int slotIndex,
            ChoiceCandidate cand,
            out string msg)
        {
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MetamagicCoproc_Feature, StringComparison.OrdinalIgnoreCase))
            {
                return MechSurgeryService.GrantMetamagicChoice(unit, slotIndex, cand.VanillaGuid, cand.School, out msg);
            }
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_ServoArm_Feature, StringComparison.OrdinalIgnoreCase))
            {
                return MechSurgeryService.GrantServoArmChoice(unit, slotIndex, cand.VanillaGuid, out msg);
            }
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_VisualCortex_Feature, StringComparison.OrdinalIgnoreCase))
            {
                return MechSurgeryService.GrantVisualCortexChoice(unit, slotIndex, cand.WeaponCat.GetValueOrDefault(), out msg);
            }
            if (string.Equals(implantGuid, ModGuids.MechV3.Imp_MithralPlating_Feature, StringComparison.OrdinalIgnoreCase))
            {
                return MechSurgeryService.GrantMithralPlatingChoice(unit, cand.VanillaGuid, out msg);
            }

            msg = "未识别的植入物子项配置。";
            return false;
        }

        private void JumpToFirstPendingImplant()
        {
            if (_currentUnit == null)
                return;

            string[] subChoiceGuids =
            {
                ModGuids.MechV3.Imp_MetamagicCoproc_Feature,
                ModGuids.MechV3.Imp_ServoArm_Feature,
                ModGuids.MechV3.Imp_VisualCortex_Feature,
                ModGuids.MechV3.Imp_MithralPlating_Feature
            };

            for (int i = 0; i < subChoiceGuids.Length; i++)
            {
                string g = subChoiceGuids[i];
                if (HasFeature(_currentUnit, g) && GetPendingCountForImplant(_currentUnit, g) > 0)
                {
                    _selectedSubTab = 3;
                    _selectedRoleFilter = 0;
                    _selectedItemKey = g;
                    _activeSubChoiceSlot = FindFirstPendingSlotForImplant(_currentUnit, g);
                    _pendingChoiceKey = string.Empty;
                    RefreshMiddleAndRight(resetListScroll: false);
                    return;
                }
            }
        }

        // =====================================================================
        // 状态栏与辅助格式化
        // =====================================================================
        private void SetStatus(string text, int kind, bool isUninstall = false)
        {
            _statusText = text ?? string.Empty;
            _statusKind = kind;
            if (!string.IsNullOrEmpty(_statusText))
            {
                if (kind == 1)
                    PlayUiSound(isUninstall ? UISoundType.VendorDeal : UISoundType.CampCheckSucceeded);
                else if (kind == 2)
                    PlayUiSound(UISoundType.DenyNotification);
            }
            RefreshStatusBar();
        }

        private void RefreshStatusBar()
        {
            if (_statusBarText == null || _statusBarBg == null)
                return;

            if (string.IsNullOrEmpty(_statusText))
            {
                _statusBarBg.color = ColStatusInfoBg;
                _statusBarText.color = ColTextMuted;
                _statusBarText.text = "点击列表条目可查阅完整规则说明；通过底部头像栏可随时切换其他队友。";
                _statusClearBtn.gameObject.SetActive(false);
                return;
            }

            _statusBarText.text = _statusText;
            _statusClearBtn.gameObject.SetActive(true);
            if (_statusKind == 1)
            {
                _statusBarBg.color = ColStatusSuccessBg;
                _statusBarText.color = ColBadgeDoneFg;
            }
            else if (_statusKind == 2)
            {
                _statusBarBg.color = ColStatusErrorBg;
                _statusBarText.color = ColBadgePendingFg;
            }
            else
            {
                _statusBarBg.color = ColStatusInfoBg;
                _statusBarText.color = ColTextBody;
            }
        }

        private string BuildSurgeryChannelSummary(int dc, int cost)
        {
            switch (_selectedChannel)
            {
                case SurgeryChannel.ScholarCheck:
                    return $"当前途径：学者主刀检定（难度 {dc}，成功免费；失败仅施加可经休息消除的排异疲劳，不损毁固件）";
                case SurgeryChannel.ClericCheck:
                    return $"当前途径：神术同伴学识（宗教）护持检定（难度 {dc}，成功免费；失败不损毁固件）";
                case SurgeryChannel.ClinicPaid:
                    return $"当前途径：营地医师稳妥施术（消耗 {cost:N0} 金币，必定成功）";
                case SurgeryChannel.FreeCheat:
                    return "当前途径：免检定直装（测试便利开关已开启）";
                default:
                    return string.Empty;
            }
        }

        private static string BuildUnitClassSummary(UnitEntityData unit)
        {
            if (unit?.Progression == null)
                return string.Empty;

            var sb = new StringBuilder();
            var classes = unit.Progression.Classes;
            if (classes != null && classes.Count > 0)
            {
                int shown = 0;
                for (int i = 0; i < classes.Count && shown < 2; i++)
                {
                    var cd = classes[i];
                    if (cd?.CharacterClass == null || cd.Level <= 0 || cd.CharacterClass.IsMythic)
                        continue;
                    if (shown > 0) sb.Append(" / ");
                    sb.Append(cd.CharacterClass.Name).Append(' ').Append(cd.Level);
                    shown++;
                }
            }
            if (sb.Length == 0)
            {
                sb.Append("角色等级 ").Append(unit.Progression.CharacterLevel);
            }
            int mythic = unit.Progression.MythicLevel;
            if (mythic > 0)
            {
                sb.Append(" · 神话 ").Append(mythic);
            }
            return sb.ToString();
        }

        private static bool MatchesRoleFilter(ImplantRole role, int filterId)
        {
            switch (filterId)
            {
                case 0: return true;
                case 1: return role == ImplantRole.Caster;
                case 2: return role == ImplantRole.Melee;
                case 3: return role == ImplantRole.Ranged;
                case 4: return role == ImplantRole.Frontline || role == ImplantRole.Tank;
                case 5: return role == ImplantRole.Tech;
                default: return true;
            }
        }

        private static string GetRoleZh(ImplantRole role)
        {
            switch (role)
            {
                case ImplantRole.Caster: return "施法";
                case ImplantRole.Melee: return "近战";
                case ImplantRole.Ranged: return "远程";
                case ImplantRole.Frontline: return "前排";
                case ImplantRole.Tank: return "防护";
                case ImplantRole.Tech: return "科技";
                default: return "通用";
            }
        }

        private static bool HasFeature(UnitEntityData unit, string guid)
        {
            if (unit == null || string.IsNullOrEmpty(guid))
                return false;
            var bp = BlueprintHelper.GetBlueprint<BlueprintFeature>(guid);
            return bp != null && unit.HasFact(bp);
        }

        /// <summary>
        /// 将 WotR 百科标签 {g|...}词条{/g} 转为高对比典雅墨蓝加粗 TMP 富文本，容错处理残缺标签。
        /// </summary>
        private static string FormatRuleRichText(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return string.Empty;

            if (raw.IndexOf("{g|", StringComparison.Ordinal) < 0 && raw.IndexOf("{/g}", StringComparison.Ordinal) < 0)
                return raw;

            var sb = new StringBuilder(raw.Length + 64);
            int i = 0;
            bool inTag = false;
            while (i < raw.Length)
            {
                if (raw[i] == '{' && i + 2 < raw.Length && raw[i + 1] == 'g' && raw[i + 2] == '|')
                {
                    int close = raw.IndexOf('}', i);
                    if (close > i)
                    {
                        sb.Append("<color=#1D4E89><b>");
                        inTag = true;
                        i = close + 1;
                        continue;
                    }
                }
                if (raw[i] == '{' && i + 3 < raw.Length && raw[i + 1] == '/' && raw[i + 2] == 'g' && raw[i + 3] == '}')
                {
                    if (inTag)
                    {
                        sb.Append("</b></color>");
                        inTag = false;
                    }
                    i += 4;
                    continue;
                }
                sb.Append(raw[i]);
                i++;
            }

            if (inTag)
                sb.Append("</b></color>");

            return sb.ToString();
        }

        // =====================================================================
        // UGUI 轻量工厂方法
        // =====================================================================
        private static GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color, bool withBorder)
        {
            var go = CreateUIObject(name, parent);
            var img = go.AddComponent<Image>();
            img.sprite = withBorder ? _borderSprite : _solidSprite;
            img.type = withBorder ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return go;
        }

        private static GameObject CreateHorizontalRow(string name, Transform parent, float spacing)
        {
            var go = CreateUIObject(name, parent);
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = false;
            return go;
        }

        private TextMeshProUGUI CreateParchmentStatLine(string name, Transform parent)
        {
            var wrap = CreateUIObject(name, parent);
            var wVlg = wrap.AddComponent<VerticalLayoutGroup>();
            wVlg.spacing = 3f;
            wVlg.childControlWidth = true;
            wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true;
            wVlg.childForceExpandHeight = false;

            var txt = CreateText("Txt", wrap.transform, string.Empty, 14f, ColTextBody, FontStyles.Normal, TextAlignmentOptions.Left);
            txt.richText = true;
            CreateHorizontalDivider(name + "_Line", wrap.transform);
            return txt;
        }

        private GameObject CreateHorizontalDivider(string name, Transform parent)
        {
            var go = CreateUIObject(name, parent);
            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 2f;
            le.preferredHeight = 2f;
            le.flexibleHeight = 0f;
            var img = go.AddComponent<Image>();
            img.sprite = _hairlineHSprite;
            img.type = Image.Type.Simple;
            img.color = ColHairline;
            img.raycastTarget = false;
            return go;
        }

        private static void PlayUiSound(UISoundType soundType)
        {
            try
            {
                UISoundController.Instance?.Play(soundType);
            }
            catch { }
        }

        private GameObject CreatePinnedVerticalDivider(string name, Transform parent, float anchorX)
        {
            var go = CreateUIObject(name, parent);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(anchorX, 0f);
            rt.anchorMax = new Vector2(anchorX, 1f);
            rt.offsetMin = new Vector2(-1f, 8f);
            rt.offsetMax = new Vector2(1f, -8f);
            var img = go.AddComponent<Image>();
            img.sprite = _hairlineVSprite;
            img.type = Image.Type.Simple;
            img.color = ColHairline;
            img.raycastTarget = false;
            return go;
        }

        private Button CreateCenteredSecondaryButton(string name, Transform parent, string label, float height, Action onClick)
        {
            var wrap = CreateUIObject(name + "_Wrap", parent);
            var hlg = wrap.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var btn = CreateActionButton(name, wrap.transform, label, false, height, onClick);
            var le = btn.GetComponent<LayoutElement>();
            le.minWidth = 260f;
            le.preferredWidth = 310f;
            le.flexibleWidth = 0f;
            return btn;
        }

        private GameObject CreateVerticalDivider(string name, Transform parent)
        {
            var go = CreateUIObject(name, parent);
            var le = go.AddComponent<LayoutElement>();
            le.minWidth = 2f;
            le.preferredWidth = 2f;
            le.flexibleWidth = 0f;
            var img = go.AddComponent<Image>();
            img.sprite = _hairlineVSprite;
            img.type = Image.Type.Simple;
            img.color = ColHairline;
            img.raycastTarget = false;
            return go;
        }

        private GameObject CreateOrnateIconFrame(string name, Transform parent, float size, out Image iconImg)
        {
            var frame = CreateUIObject(name, parent);
            var le = frame.AddComponent<LayoutElement>();
            le.minWidth = size;
            le.preferredWidth = size;
            le.minHeight = size;
            le.preferredHeight = size;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;

            var fImg = frame.AddComponent<Image>();
            fImg.sprite = _ornateIconFrameSprite;
            fImg.type = Image.Type.Sliced;
            fImg.color = Color.white;
            fImg.raycastTarget = false;

            var iconGo = CreateUIObject("Icon", frame.transform);
            float pad = size >= 64f ? 5f : 4f;
            StretchFill(iconGo.GetComponent<RectTransform>(), pad, pad, pad, pad);
            iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.raycastTarget = false;
            return frame;
        }

        private TextMeshProUGUI CreateText(
            string name,
            Transform parent,
            string content,
            float fontSize,
            Color color,
            FontStyles style,
            TextAlignmentOptions alignment)
        {
            var go = CreateUIObject(name, parent);
            var txt = go.AddComponent<TextMeshProUGUI>();
            if (_font != null)
                txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.fontStyle = style;
            txt.alignment = alignment;
            txt.enableWordWrapping = true;
            txt.raycastTarget = false;
            return txt;
        }

        private Button CreateCenteredPrimaryButton(string name, Transform parent, string label, float height, Action onClick)
        {
            var wrap = CreateUIObject(name + "_Wrap", parent);
            var hlg = wrap.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            var btn = CreateActionButton(name, wrap.transform, label, true, height, onClick);
            var le = btn.GetComponent<LayoutElement>();
            le.minWidth = 260f;
            le.preferredWidth = 300f;
            le.flexibleWidth = 0f;
            return btn;
        }

        private Button CreateActionButton(
            string name,
            Transform parent,
            string label,
            bool primary,
            float height,
            Action onClick)
        {
            var go = CreateUIObject(name, parent);
            var img = go.AddComponent<Image>();
            var le = go.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            le.flexibleHeight = 0f;

            var btn = go.AddComponent<Button>();
            if (primary && _hasVanillaPrimaryBtn && _vanillaPrimaryBtnSprite != null)
            {
                // 100% 复用游戏原版金属暗色浮雕按钮 Sprite 与原生色系
                img.sprite = _vanillaPrimaryBtnSprite;
                img.type = _vanillaPrimaryBtnType;
                img.color = Color.white;
                Color baseC = _vanillaPrimaryBtnBaseTint.a > 0.2f ? _vanillaPrimaryBtnBaseTint : Color.white;
                ConfigureButtonColors(
                    btn,
                    baseC,
                    new Color(Mathf.Min(1f, baseC.r * 1.15f), Mathf.Min(1f, baseC.g * 1.15f), Mathf.Min(1f, baseC.b * 1.15f), baseC.a),
                    new Color(baseC.r * 0.82f, baseC.g * 0.82f, baseC.b * 0.82f, baseC.a),
                    new Color(baseC.r * 0.65f, baseC.g * 0.65f, baseC.b * 0.65f, 0.62f));
            }
            else if (primary)
            {
                img.sprite = _ornateIconFrameSprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
                ConfigureButtonColors(btn, ColBtnPrimary, ColBtnPrimaryHover, ColBtnPrimaryPress, ColBtnPrimaryDisabled);
            }
            else
            {
                img.sprite = _borderSprite;
                img.type = Image.Type.Sliced;
                img.color = Color.white;
                ConfigureButtonColors(btn, ColBtnSecondary, ColBtnSecondaryHover, ColCardSelected, ColBtnDisabled);
            }

            if (onClick != null)
                btn.onClick.AddListener(() =>
                {
                    PlayUiSound(UISoundType.ButtonClick);
                    onClick();
                });

            var txt = CreateText("Label", go.transform, label, 15f, primary ? ColTextLight : ColTextBody, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchFill(txt.rectTransform, 14f, 4f, 14f, 4f);
            return btn;
        }

        private ScrollRect CreateScrollView(string name, Transform parent, out RectTransform content, float spacing, RectOffset padding, bool transparentBg = false)
        {
            var root = transparentBg
                ? CreateUIObject(name, parent)
                : CreatePanel(name, parent, ColSubPanelBg, true);
            var sr = root.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 38f;
            sr.inertia = true;
            sr.decelerationRate = 0.12f;

            // 视口（使用 RectMask2D 零模板缓冲开销）
            var viewport = CreateUIObject("Viewport", root.transform);
            var vpRt = viewport.GetComponent<RectTransform>();
            StretchFill(vpRt, 2f, 2f, 14f, 2f);
            var vpImg = viewport.AddComponent<Image>();
            vpImg.sprite = _solidSprite;
            vpImg.color = new Color(0, 0, 0, 0);
            vpImg.raycastTarget = true;
            viewport.AddComponent<RectMask2D>();

            var contentGo = CreateUIObject("Content", viewport.transform);
            content = contentGo.GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.padding = padding;
            vlg.spacing = spacing;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = contentGo.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // 右侧细雅垂直滚动条
            var sbGo = CreatePanel("Scrollbar", root.transform, new Color(0.78f, 0.71f, 0.60f, 0.75f), false);
            var sbRt = sbGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 0.5f);
            sbRt.sizeDelta = new Vector2(10f, -8f);
            sbRt.anchoredPosition = new Vector2(-3f, 0f);

            var slideArea = CreateUIObject("SlidingArea", sbGo.transform);
            StretchFill(slideArea.GetComponent<RectTransform>(), 1f, 2f, 1f, 2f);

            var handle = CreatePanel("Handle", slideArea.transform, ColBorderBronze, false);
            var handleRt = handle.GetComponent<RectTransform>();
            StretchFill(handleRt, 0, 0, 0, 0);

            var scrollbar = sbGo.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = handleRt;
            scrollbar.targetGraphic = handle.GetComponent<Image>();

            sr.viewport = vpRt;
            sr.content = content;
            sr.verticalScrollbar = scrollbar;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return sr;
        }

        private static void ConfigureButtonColors(Button btn, Color normal, Color hover, Color pressed, Color disabled)
        {
            var cb = btn.colors;
            cb.normalColor = normal;
            cb.highlightedColor = hover;
            cb.pressedColor = pressed;
            cb.selectedColor = hover;
            cb.disabledColor = disabled;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;
        }

        private static void StretchFill(RectTransform rt, float left, float bottom, float right, float top)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void ClearChildren(Transform container)
        {
            if (container == null)
                return;
            for (int i = container.childCount - 1; i >= 0; i--)
            {
                var child = container.GetChild(i);
                child.gameObject.SetActive(false);
                child.SetParent(null, false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }
    }
}
