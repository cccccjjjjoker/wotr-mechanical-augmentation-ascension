namespace DCE.Core
{
    /// <summary>
    /// 全 Mod 固定蓝图 GUID 注册表。
    /// 警告：一旦发布并写入玩家存档，请勿修改已有蓝图的 GUID，以免存档失效。
    /// </summary>
    public static class ModGuids
    {
        // =====================================================================
        // 原版引用蓝图 GUID（已从游戏 2.7.0x blueprints.zip 核实）
        // =====================================================================
        public static class Vanilla
        {
            // 图标来源：纽玫瑞亚巨剑 4 Buff + 黑水 Cyborg 2 Feature
            public const string FiberMusclesBuff = "6d5498fcde6946a0914e659c7b47a924";
            public const string AugmentedHeartBuff = "0a164c1781ec470bb1ef7a6829b9da5a";
            public const string ForceShieldFeature = "384ed9a25d1d79c47b9bbfd31309f00e";
            public const string StainlessSkinBuff = "f5e47d5fd4824de984dbdba79eec3d65";
            public const string UpgradedNeuralSystemBuff = "dff21568e88945f695af43c1c97a70fe";
            public const string EyeImplantFeature = "4456e13ff90d9e6498462b92cb97ed21";

            // 书本模板 / 图标来源
            public const string BookIconT1Item = "43a36d953b4020640b66c8f977184d18"; // AlchemistBookI（精装手册图标）
            public const string TomeOfPerfectionItem = "0574c938014f45cb82d43b90439e380f"; // 典籍图标
            public const string TomeOfPerfectionAbility = "8bbbb6e194ed420eb0b30f11b2513033";
            public const string ShardItemPaper = "2b2107f98002425bb1309d31ff531f37";

            // 投放宝箱（第 1~3 章 6 个标志性剧情箱子 -> T1）
            public const string Loot_Act1_EstrodBasement01 = "12131f3aef679d94397e8e63d0d49edf"; // 艾斯特罗德塔地下室（卡兰德拉链甲衫）
            public const string Loot_Act1_GrayGarrison03 = "5965e38f45f039a4b909a2b8b133f262";   // 灰兵营（耀光链枷）
            public const string Loot_Act2_LostChapel04 = "2012a693f773195469f98657e672ab0a";     // 失落教堂（低等极效超魔权杖）
            public const string Loot_Act2_DrezenLevel2Chest3 = "17509140c5532ad4998a3c7f73d41734"; // 眷泽城要塞二层（以攻为守）
            public const string Loot_Act3_AreeluLabLockpick = "63a28b29955f4e1f86677eb6dbe85877"; // 阿瑞露实验室（+4 足智头带）
            public const string Loot_Act3_WintersunMarhevok = "cc0b1d5bf22e7744bbb70a25e78ce290"; // 冬阳村马赫沃克房间（统御护腕）

            // 投放宝箱（黑水击败百面后解锁的工坊宝箱，原装纽玫瑞亚巨剑 -> T2 全部 6 本）
            public const string Loot_Act3_BlackwaterWorkshop = "f040be6c9c93b8d40a036822a8b6b2eb";
        }

        // =====================================================================
        // DCE 新增：6 项纽玫瑞亚改造 T1 永久特性
        // =====================================================================
        public const string Feat_FiberMuscles_T1 = "dc01a1014b6a4e9191a1000000000101";
        public const string Feat_AugmentedHeart_T1 = "dc01a1014b6a4e9191a1000000000102";
        public const string Feat_ForceShield_T1 = "dc01a1014b6a4e9191a1000000000103";
        public const string Feat_StainlessSkin_T1 = "dc01a1014b6a4e9191a1000000000104";
        public const string Feat_UpgradedNeural_T1 = "dc01a1014b6a4e9191a1000000000105";
        public const string Feat_EyeImplant_T1 = "dc01a1014b6a4e9191a1000000000106";

        // =====================================================================
        // DCE 新增：6 项纽玫瑞亚改造 T2 进阶永久特性（原版数值翻倍，替换 T1）
        // =====================================================================
        public const string Feat_FiberMuscles_T2 = "dc01a1014b6a4e9191a1000000000201";
        public const string Feat_AugmentedHeart_T2 = "dc01a1014b6a4e9191a1000000000202";
        public const string Feat_ForceShield_T2 = "dc01a1014b6a4e9191a1000000000203";
        public const string Feat_StainlessSkin_T2 = "dc01a1014b6a4e9191a1000000000204";
        public const string Feat_UpgradedNeural_T2 = "dc01a1014b6a4e9191a1000000000205";
        public const string Feat_EyeImplant_T2 = "dc01a1014b6a4e9191a1000000000206";

        // =====================================================================
        // DCE 新增：6 本 T1 改造手册技能（BlueprintAbility）
        // =====================================================================
        public const string Abil_FiberMuscles_T1 = "dc01a1014b6a4e9191a1000000000301";
        public const string Abil_AugmentedHeart_T1 = "dc01a1014b6a4e9191a1000000000302";
        public const string Abil_ForceShield_T1 = "dc01a1014b6a4e9191a1000000000303";
        public const string Abil_StainlessSkin_T1 = "dc01a1014b6a4e9191a1000000000304";
        public const string Abil_UpgradedNeural_T1 = "dc01a1014b6a4e9191a1000000000305";
        public const string Abil_EyeImplant_T1 = "dc01a1014b6a4e9191a1000000000306";

        // =====================================================================
        // DCE 新增：6 本 T2 超频典籍技能（BlueprintAbility）
        // =====================================================================
        public const string Abil_FiberMuscles_T2 = "dc01a1014b6a4e9191a1000000000401";
        public const string Abil_AugmentedHeart_T2 = "dc01a1014b6a4e9191a1000000000402";
        public const string Abil_ForceShield_T2 = "dc01a1014b6a4e9191a1000000000403";
        public const string Abil_StainlessSkin_T2 = "dc01a1014b6a4e9191a1000000000404";
        public const string Abil_UpgradedNeural_T2 = "dc01a1014b6a4e9191a1000000000405";
        public const string Abil_EyeImplant_T2 = "dc01a1014b6a4e9191a1000000000406";

        // =====================================================================
        // DCE 新增：6 本 T1 改造手册物品（BlueprintItemEquipmentUsable）
        // =====================================================================
        public const string Book_FiberMuscles_T1 = "dc01a1014b6a4e9191a1000000000501";
        public const string Book_AugmentedHeart_T1 = "dc01a1014b6a4e9191a1000000000502";
        public const string Book_ForceShield_T1 = "dc01a1014b6a4e9191a1000000000503";
        public const string Book_StainlessSkin_T1 = "dc01a1014b6a4e9191a1000000000504";
        public const string Book_UpgradedNeural_T1 = "dc01a1014b6a4e9191a1000000000505";
        public const string Book_EyeImplant_T1 = "dc01a1014b6a4e9191a1000000000506";

        // =====================================================================
        // DCE 新增：6 本 T2 超频典籍物品（BlueprintItemEquipmentUsable）
        // =====================================================================
        public const string Book_FiberMuscles_T2 = "dc01a1014b6a4e9191a1000000000601";
        public const string Book_AugmentedHeart_T2 = "dc01a1014b6a4e9191a1000000000602";
        public const string Book_ForceShield_T2 = "dc01a1014b6a4e9191a1000000000603";
        public const string Book_StainlessSkin_T2 = "dc01a1014b6a4e9191a1000000000604";
        public const string Book_UpgradedNeural_T2 = "dc01a1014b6a4e9191a1000000000605";
        public const string Book_EyeImplant_T2 = "dc01a1014b6a4e9191a1000000000606";

        // =====================================================================
        // 原版神话进度树与特效蓝图 GUID（用于机械飞升双轨挂接与图标/VFX 复用）
        // =====================================================================
        public static class MythicVanilla
        {
            public const string MythicStartingProgression = "af4ee0acb9114e544bf02f39027966b0";
            public const string MythicCompanionProgression = "21e74c19da02acb478e32da25abd9d28";
            public const string AeonProgression = "34b9484b0d5ce9340ae51d2bf9518bbe";
            public const string AngelProgression = "2f6fe889e91b6a645b055696c01e2f74";
            public const string AzataProgression = "9db53de4bf21b564ca1a90ff5bd16586";
            public const string DemonProgression = "285fe49f7df8587468f676aa49362213";
            public const string LichProgression = "ccec4e01b85bf5d46a3c3717471ba639";
            public const string TricksterProgression = "cc64789b0cc5df14b90da1ffee7bbeea";

            public const string DevilProgression = "87bc9abf00b240a44bb344fea50ec9bc";
            public const string GoldenDragonProgression = "a6fbca43902c6194c947546e89af64bd";
            public const string SwarmThatWalksProgression = "bf5f103ccdf69254abbad84fd371d5c9";
            public const string LegendProgression = "905383229aaf79e4b8d7e2d316b68715";

            // 原版科技/电浆/改造图标与特效复用
            public const string PlasmaBlastAbility = "a5631955254ae5c4d9cc2d16870448a2";
            public const string CyborgizationFeature = "47dc2a05d31323b42b9704157eff1106";
            public const string StormlordsResolveFeature = "ea99aafffd17fcb45b1a8031c1e69321";
            public const string NumerianGreatswordItem = "cfdbf55b99884879809679012b84a245";
            public const string ClockworkPendantFeature = "00c253a44709d5949b95b2dbb921fd1c";
        }

        // =====================================================================
        // DCE 新增：机械飞升副神话道途（第一期主干）全部固定 GUID
        // 命名区间：dc02a201-4b6a-4e91-92a2-00000000xxxx
        // =====================================================================
        public static class Mech
        {
            // MR 1 - 10 阶核心特性（挂接进原版神话进度树 + 老档幂等同步）
            public const string Tier1_Feature = "dc02a2014b6a4e9192a2000000000101";
            public const string Tier2_Feature = "dc02a2014b6a4e9192a2000000000102";
            public const string Tier3_Feature = "dc02a2014b6a4e9192a2000000000103";
            public const string Tier4_Feature = "dc02a2014b6a4e9192a2000000000104"; // 二期超频模块 I 占位
            public const string Tier5_Feature = "dc02a2014b6a4e9192a2000000000105";
            public const string Tier6_Feature = "dc02a2014b6a4e9192a2000000000106";
            public const string Tier7_Feature = "dc02a2014b6a4e9192a2000000000107";
            public const string Tier8_Feature = "dc02a2014b6a4e9192a2000000000108"; // 二期超频模块 II 占位
            public const string Tier9_Feature = "dc02a2014b6a4e9192a2000000000109";
            public const string Tier10_Feature = "dc02a2014b6a4e9192a2000000000110";

            // 主干一：纳米超频（资源 / 主动技 / 无限开关 / Buff / 神圣号终极技）
            public const string NaniteOverclock_Resource = "dc02a2014b6a4e9192a2000000000201";
            public const string NaniteOverclock_Ability = "dc02a2014b6a4e9192a2000000000202";
            public const string NaniteOverclock_Buff = "dc02a2014b6a4e9192a2000000000203";
            public const string NaniteOverclock_EndlessToggle = "dc02a2014b6a4e9192a2000000000204";
            public const string DivinityMatrix_Resource = "dc02a2014b6a4e9192a2000000000205";
            public const string DivinityMatrix_Ability = "dc02a2014b6a4e9192a2000000000206";
            public const string DivinityMatrix_Buff = "dc02a2014b6a4e9192a2000000000207";

            // 主干二：七大天陨铁协议（8 组 Toggle + Buff，漠石分炙热/极寒，另含渊铀敌方减益 & 时铜主动技）
            public const string Proto_Adamantine_Toggle = "dc02a2014b6a4e9192a2000000000301";
            public const string Proto_Adamantine_Buff = "dc02a2014b6a4e9192a2000000000302";
            public const string Proto_Inubrix_Toggle = "dc02a2014b6a4e9192a2000000000303";
            public const string Proto_Inubrix_Buff = "dc02a2014b6a4e9192a2000000000304";
            public const string Proto_SiccatiteHot_Toggle = "dc02a2014b6a4e9192a2000000000305";
            public const string Proto_SiccatiteHot_Buff = "dc02a2014b6a4e9192a2000000000306";
            public const string Proto_SiccatiteCold_Toggle = "dc02a2014b6a4e9192a2000000000307";
            public const string Proto_SiccatiteCold_Buff = "dc02a2014b6a4e9192a2000000000308";
            public const string Proto_Djezet_Toggle = "dc02a2014b6a4e9192a2000000000309";
            public const string Proto_Djezet_Buff = "dc02a2014b6a4e9192a2000000000310";
            public const string Proto_Noqual_Toggle = "dc02a2014b6a4e9192a2000000000311";
            public const string Proto_Noqual_Buff = "dc02a2014b6a4e9192a2000000000312";
            public const string Proto_Abysium_Toggle = "dc02a2014b6a4e9192a2000000000313";
            public const string Proto_Abysium_Buff = "dc02a2014b6a4e9192a2000000000314";
            public const string Proto_Abysium_EnemyDebuff = "dc02a2014b6a4e9192a2000000000315";
            public const string Proto_Horacalcum_Toggle = "dc02a2014b6a4e9192a2000000000316";
            public const string Proto_Horacalcum_Buff = "dc02a2014b6a4e9192a2000000000317";
            public const string Proto_Horacalcum_OverloadResource = "dc02a2014b6a4e9192a2000000000318";
            public const string Proto_Horacalcum_OverloadAbility = "dc02a2014b6a4e9192a2000000000319";
            public const string Proto_Horacalcum_OverloadBuff = "dc02a2014b6a4e9192a2000000000320";

            // 主干三：战术神经网（进攻/防御双模式切换 + 全队同步 Buff）
            public const string NeuralLink_Offense_Toggle = "dc02a2014b6a4e9192a2000000000401";
            public const string NeuralLink_Offense_Buff = "dc02a2014b6a4e9192a2000000000402";
            public const string NeuralLink_Defense_Toggle = "dc02a2014b6a4e9192a2000000000403";
            public const string NeuralLink_Defense_Buff = "dc02a2014b6a4e9192a2000000000404";
            public const string NeuralLink_AllyOffense_Buff = "dc02a2014b6a4e9192a2000000000405";
            public const string NeuralLink_AllyDefense_Buff = "dc02a2014b6a4e9192a2000000000406";

            // 附带科技模块：力场发生器 + 电浆过载双形态主动技
            public const string ForceField_Toggle = "dc02a2014b6a4e9192a2000000000501";
            public const string ForceField_Buff = "dc02a2014b6a4e9192a2000000000502";
            public const string PlasmaOverload_Resource = "dc02a2014b6a4e9192a2000000000503";
            public const string PlasmaOverload_ParentAbility = "dc02a2014b6a4e9192a2000000000504";
            public const string PlasmaOverload_WeaponAbility = "dc02a2014b6a4e9192a2000000000505";
            public const string PlasmaOverload_WeaponBuff = "dc02a2014b6a4e9192a2000000000506";
            public const string PlasmaOverload_RayAbility = "dc02a2014b6a4e9192a2000000000507";
        }

        // =====================================================================
        // v3.1 新增引用：已从 WotR 2.7.0x blueprints.zip 与 WorldCrawl.dll 实测核实
        // =====================================================================
        public static class VanillaV3
        {
            // 三充裕与双持久（含 WorldCrawl SupremeEnduringSpells，运行时须判空兼容）
            public const string AbundantCasting = "cf594fa8871332a4ba861c6002480ec2";
            public const string AbundantCastingImproved = "37046a54739ed4844b8e8307bbbeece2";
            public const string AbundantCastingGreater = "db5be78901afbfa4e8ea5b399a88b92d";
            public const string EnduringSpells = "2f206e6d292bdfb4d981e99dcf08153f";
            public const string EnduringSpellsGreater = "13f9269b3b48ae94c896f0371ce5e23c";
            public const string WorldCrawl_SupremeEnduringSpells = "2deff68d48ff2cde3433f26c826651c1";

            // 12 项原版玩家超魔专长
            public const string BolsteredSpellFeat = "fbf5d9ce931f47f3a0c818b3f8ef8414";
            public const string CompletelyNormalSpellFeat = "094b6278f7b570f42aeaa98379f07cf2";
            public const string EmpowerSpellFeat = "a1de1e4f92195b442adb946f0e2b9d4e";
            public const string ExtendSpellFeat = "f180e72e4a9cbaa4da8be9bc958132ef";
            public const string HeightenSpellFeat = "2f5d1e705c7967546b72ad8218ccf99c";
            public const string IntensifiedSpell = "8ad7fd39abea4722b39eb5a67d606a41";
            public const string MaximizeSpellFeat = "7f2b282626862e345935bbea5e66424b";
            public const string PersistentSpellFeat = "cd26b9fa3f734461a0fcedc81cafaaac";
            public const string PiercingSpell = "c101ad6879a94204a780506f7a554865";
            public const string QuickenSpellFeat = "ef7ece7bb5bb66a41b256976b27f424e";
            public const string ReachSpellFeat = "46fad72f54a33dc4692d3b62eca7bb78";
            public const string SelectiveSpellFeat = "85f3340093d144dd944fff9a9adfd2f2";

            // 偏好超魔主选择与 10 项原版子特性（注：原版无超正常/升阶偏好超魔）
            public const string FavoriteMetamagicSelection = "503fb196aa222b24cb6cfdc9a284e838";
            public const string FavoriteMetamagicEmpower = "abebb469211025b48ac7a32da41f06e8";
            public const string FavoriteMetamagicExtend = "37118163dcb572047b995158346f0058";
            public const string FavoriteMetamagicMaximize = "9430a7211ba62cb4091d90abfdde58d0";
            public const string FavoriteMetamagicQuicken = "4ecf1a86ddc45d04c8b2df3a1c318e78";
            public const string FavoriteMetamagicReach = "ac946df6c29143544aeefbde2b360ff1";
            public const string FavoriteMetamagicBolstered = "8d44a7d4950f4d6cbfda8530d108e63a";
            public const string FavoriteMetamagicSelective = "3cdc012185334b7da4ed42c6fcc948cf";
            public const string FavoriteMetamagicPersistent = "eb6483b366a14a83afda1963799c3387";
            public const string FavoriteMetamagicIntensified = "8713d3ce0275459b8ff67ef799d31d4b";
            public const string FavoriteMetamagicPiercing = "bd38adc649b9431d89269f00b55014bc";

            // 3 项参数化神话专长及其原版前置
            public const string SpellFocusMythicFeat = "41fa2470ab50ff441b4cfbb2fc725109";
            public const string SpellFocusFeat = "16fa59cc9a72a6043b566b49184f53fe";
            public const string WeaponFocusMythicFeat = "74eb201774bccb9428ba5ac8440bf990";
            public const string WeaponFocusFeat = "1e1f627d26ad36f43bbd26cc2bf8ac7e";
            public const string ImprovedCriticalMythicFeat = "8bc0190a4ec04bd489eec290aeaa6d07";
            public const string ImprovedCriticalFeat = "f4201c85a991369408740c6888362e20";

            // 物理 / 远程 / 坦克 / 保命原版神话蓝图
            public const string TwoWeaponFightingMythicFeat = "c6afbb8c1a36a704a8041f35498f41a4";
            public const string PowerAttackMythicFeat = "d3ff895f7a79a764f9e16c588c781ab5";
            public const string WeaponFinesseMythicFeat = "d791af1bc179e0e44a0ca1fa6c418993";
            public const string RapidShotMythicFeat = "e332694d67066f24da821f119201b5c7";
            public const string RangedCleave = "b3fb61cecd4de98419d82e465bc588f2";
            public const string DeadlyAimMythicFeat = "ec661a003088c174ca3d477b51d35e03";
            public const string ImprovedInitiativeMythicFeat = "25f4cb387ba4ab94d944fdef3da9ab97";
            public const string EverReady = "8161528d5b98b3e4a8a6a0ed327c3b6a";
            public const string LastStand = "d25326011c45a5942bc12f5d4401d4ae";
            public const string LastStandBuff = "c5455f88975e16648b4abc47a28fa120";
            public const string ArchmageArmor = "c3ef5076c0feb3c4f90c229714e62cd0";

            // ArmorFocusMythicSelection 及其 9 个子蓝图（含轻/中/重甲各回避/耐受/强攻）
            public const string ArmorFocusMythicSelection = "068f833e8aea4cd58df003543e11b207";
            public const string ArmorFocusLightMythicFeature = "40be409a44084b2998eda225dd9c544a";        // 轻甲（回避）
            public const string ArmorFocusLightMythicFeatureVar2 = "3260cacb9fa64d3bba6f179cfb026abd";    // 轻甲（耐受）
            public const string ArmorFocusLightMythicOffenceFeature = "48168449f8ba465fab2843ba2dada063"; // 轻甲（强攻）
            public const string ArmorFocusMediumMythicFeatureVar1 = "b152e7fdfc6a452c8c47dd76de83e1aa";   // 中甲（回避）
            public const string ArmorFocusMediumMythicFeatureVar2 = "4243c96836bf4b54aa4b36e1ab0c7fb1";   // 中甲（耐受）
            public const string ArmorFocusMediumMythicFeatureOffence = "6c6b8ba0ad1141df9316ab0ee28cbb77";// 中甲（强攻）
            public const string ArmorFocusHeavyMythicFeatureVar1 = "b28a0e962e3c40ee84411cccef31d4d0";    // 重甲（耐受）
            public const string ArmorFocusHeavyMythicFeatureVar2 = "9b83bd09e7154b5f9c22a172efaaef4e";    // 重甲（回避）
            public const string ArmorFocusHeavyMythicFeatureOffence = "037c3fde2ad14767a92768c9aa6d6de2"; // 重甲（强攻）

            // 机制参考蓝图
            public const string MythicPowersFromDLC1Ability = "cf6133b66ec64f078d76171ba316ce9f";
            public const string MythicPowersFromDLC1Resource = "30f78d5b0b2a4272a02962369dab4edc";
            public const string MythicPowersFromDLC1EffectBuff = "08eba577806847ac9a814694013f7783";
            public const string DemongraftBuff = "c54c89462a5845bda5587b881ed812bb";
            public const string SongOfDiscordEnragedBuff = "5d3029eb16956124da2c6b79ed32c675";
            public const string Fatigued = "e6f2fc5d73d88064583cb828801212f4";
            public const string HasteBuff = "03464790f40c3c24aa684b57155f3280";
            public const string HasteBuffEffect = "17113651fa8b40c2a7bbf9721462e646";
            public const string DLC3_RingOfInstantTriumphItem = "b631f6412333463eb620b4fd0571698c";
            public const string BrokenPhylacterySoulRingItem = "29c12c43b02e5ad41895388d47bf4efb";

            // 序章至第 5 章 BlueprintArea GUID
            public const string Area_Prologue_Caves_1 = "bad465e5404604346bdf71ef50b3299a";       // 坎娜布利地底洞穴
            public const string Area_KenabresBurning = "92180b58582ec5f43a756071cd339f52";        // 坎娜布利（市集广场）
            public const string Area_GibberingSwarm = "f11fcd859faeb4b4c8299794afc27bf0";         // 麻风病人的笑容
            public const string Area_DrezenCitadel_Level2 = "019995543cfe2314793bb2898d8fe66f";   // 眷泽城要塞二层
            public const string Area_IvorySanctum = "982abcee3e7b25f459bef22ea22b3ab5";           // 象牙迷堂
            public const string Area_KohhDungeon = "5698ef96a0c9ffc4590a1c6a4399846c";            // 黑水
            public const string Area_BattleBliss = "0cf69b691e16dd144b044879b25ea7e6";            // 战斗极乐
            public const string Area_ColyphyrDungeon = "c876d5303f4a19f4a80b0cc9b313db6f";        // 苛隶斐尔矿井
            public const string Area_Iz = "2ccc6731787b6ec41ab5adc13f1b9ce9";                     // 伊兹
            public const string Area_TheIvoryLabyrinth = "3538511f16d45f44f8249ff710777e2d";      // 无间囚牢

            // 序章至第 5 章主投放与备选 BlueprintLoot GUID（避开现有改造书宝箱，黑水工坊可共用）
            public const string Loot_Prologue_TerendelevScale = "4092816a67254e7ea4d290c6810faf9e";     // 主：特伦笛利弗的鳞片
            public const string Loot_Prologue_KenabresStart = "11d711acd9bd4b89b48f920cbc5677ee";       // 备：开局装备箱
            public const string Loot_Act1_SpecialThieflingStash = "4b7d47f312f186646a05beff7f501c3b";   // 主：提夫林密藏（市集广场）
            public const string Loot_Act1_EstrodHidden01 = "7e9961c2361eb3c4baa727ce4c309fbb";          // 备：伊斯绰德塔暗格
            public const string Loot_Act2_VescavorQueen = "df62b7b6ed3938442b35534a57465c67";           // 主：虫母战利品（麻风病人的笑容）
            public const string Loot_Act2_CaravanLoot2Good = "8f79b645eb40025418528a25a78ebdaa";        // 备：商队战利品
            public const string Loot_Act2_DrezenLevel2GoodChest1 = "eb43ac08841b96c4b97342116743f8c0";  // 主：眷泽城要塞二层探索箱
            public const string Loot_Act2_DrezenChapelChest = "2b8eeefa70435ed46b7c7bc7af5c5a2a";       // 备：要塞礼拜堂箱
            public const string Loot_Act3_DrezenBookOfLaws = "c651cb37595aa404990cd356138e47aa";        // 备：第 3 章主城法典处
            public const string Loot_Act3_IvorySanctumGoodChest1 = "ca51e7a3d035526489498ba816ee2299";  // 主：象牙迷堂探索箱
            public const string Loot_Act3_IvorySanctumZantirRune = "f65148f38532e0a4ebacad5e5fe18fd7";  // 备：象牙迷堂符文容器
            public const string Loot_Act3_IvorySanctumLexiconPage = "2ea3006eaa384c55bf1b71a30e602974"; // 备：象牙迷堂词典页
            public const string Loot_Act3_BlackwaterWorkshop = "f040be6c9c93b8d40a036822a8b6b2eb";      // 主：黑水工坊箱（与 T2 共用）
            public const string Loot_Act3_BlackwaterWarehouse7 = "9617e00fec7480f40a1af50a12d27ef5";    // 备：黑水仓库箱（百面的头环）
            public const string Loot_Act4_BattleBlissLockpick = "c474a2f9105c44e8a5543c716f2d8c9c";     // 主：战斗极乐锁箱
            public const string Loot_Act4_ColyphyrQueenReward = "e20a45fa4835b2145a99418ccf0b1aa3";     // 备：苛隶斐尔矿井
            public const string Loot_Act4_AasimarsSecretLoot = "74b469ac70eb77b45a03543a2440346b";      // 备：下城区阿斯莫密藏
            public const string Loot_Act4_MidCityChest5Cool = "b28ddf359d0fd994380ff6b05fa3e6a9";       // 备：中城区箱
            public const string Loot_Act5_IzSecret = "3cbfc33caf4c0ab469cd5e4ecb790b41";                // 主：伊兹玻璃钥匙密室
            public const string Loot_Act5_IzGoodLoot02 = "c819c42d01514a2b8483f32b8ba3a774";            // 备：伊兹宝箱
            public const string Loot_Act5_PrisonCommandantNotes = "10b999564ba022a40a12059dee420d18";   // 备：无间囚牢典狱长房间
            public const string Loot_Act5_PrisonGrimoireBeast = "41502f8a8da91f74ba491697d2a63bee";     // 备：无间囚牢魔导书容器
        }

        // =====================================================================
        // DCE 新增：机械飞升副神话道途 v3.1 全部固定 GUID
        // 命名区间：dc03a301-4b6a-4e91-93a3-00000000xxxx（严禁与旧版 dc01/dc02 冲突）
        // =====================================================================
        public static class MechV3
        {
            // 01xx：0 阶底座、阶层里程碑 I–V、钢铁神格、排异疲劳
            public const string Feat_ImplantSystem_Base = "dc03a3014b6a4e9193a3000000000100";
            public const string Feat_MechTier_1 = "dc03a3014b6a4e9193a3000000000101";
            public const string Feat_MechTier_2 = "dc03a3014b6a4e9193a3000000000102";
            public const string Feat_MechTier_3 = "dc03a3014b6a4e9193a3000000000103";
            public const string Feat_MechTier_4 = "dc03a3014b6a4e9193a3000000000104";
            public const string Feat_MechTier_5 = "dc03a3014b6a4e9193a3000000000105";
            public const string Feat_IronGodhood = "dc03a3014b6a4e9193a3000000000106";
            public const string Buff_RejectionFatigue = "dc03a3014b6a4e9193a3000000000107";

            // 02xx：道具与终端技能
            public const string Item_ImplantLogbook = "dc03a3014b6a4e9193a3000000000201";
            public const string Abil_ImplantLogbook = "dc03a3014b6a4e9193a3000000000202";
            public const string Item_ImplantCore = "dc03a3014b6a4e9193a3000000000203";
            public const string Abil_OpenMechTerminal = "dc03a3014b6a4e9193a3000000000204";
            public const string Item_Firmware_1 = "dc03a3014b6a4e9193a3000000000211";
            public const string Item_Firmware_2 = "dc03a3014b6a4e9193a3000000000212";
            public const string Item_Firmware_3 = "dc03a3014b6a4e9193a3000000000213";
            public const string Item_Firmware_4 = "dc03a3014b6a4e9193a3000000000214";
            public const string Item_Firmware_5 = "dc03a3014b6a4e9193a3000000000215";
            public const string Item_AbyssFurnaceModule = "dc03a3014b6a4e9193a3000000000221";
            public const string Item_AstralStabilizer = "dc03a3014b6a4e9193a3000000000222";

            // 03xx：战术神经网 v3 三态互斥（进攻 / 防御 / 算力）
            public const string NeuralV3_Offense_Toggle = "dc03a3014b6a4e9193a3000000000301";
            public const string NeuralV3_Offense_Buff = "dc03a3014b6a4e9193a3000000000302";
            public const string NeuralV3_Offense_AllyBuff = "dc03a3014b6a4e9193a3000000000303";
            public const string NeuralV3_Defense_Toggle = "dc03a3014b6a4e9193a3000000000304";
            public const string NeuralV3_Defense_Buff = "dc03a3014b6a4e9193a3000000000305";
            public const string NeuralV3_Defense_AllyBuff = "dc03a3014b6a4e9193a3000000000306";
            public const string NeuralV3_Compute_Toggle = "dc03a3014b6a4e9193a3000000000307";
            public const string NeuralV3_Compute_Buff = "dc03a3014b6a4e9193a3000000000308";
            public const string NeuralV3_Compute_AllyBuff = "dc03a3014b6a4e9193a3000000000309";

            // 04xx：三大核心操作系统
            public const string Os_HoracalcumAccel_Feature = "dc03a3014b6a4e9193a3000000000401";
            public const string Os_HoracalcumAccel_Resource = "dc03a3014b6a4e9193a3000000000402";
            public const string Os_HoracalcumAccel_Ability = "dc03a3014b6a4e9193a3000000000403";
            public const string Os_HoracalcumAccel_Buff = "dc03a3014b6a4e9193a3000000000404";
            public const string Os_StarshipCyberdeck_Feature = "dc03a3014b6a4e9193a3000000000411";
            public const string Os_StarshipCyberdeck_ErosionDebuff = "dc03a3014b6a4e9193a3000000000412";
            public const string Os_NaniteBerserk_Feature = "dc03a3014b6a4e9193a3000000000421";
            public const string Os_NaniteBerserk_Resource = "dc03a3014b6a4e9193a3000000000422";
            public const string Os_NaniteBerserk_Ability = "dc03a3014b6a4e9193a3000000000423";
            public const string Os_NaniteBerserk_Buff = "dc03a3014b6a4e9193a3000000000424";

            // 05xx：八大常驻天陨铁锻体
            public const string Sky_Adamantine_Feature = "dc03a3014b6a4e9193a3000000000501";
            public const string Sky_Inubrix_Feature = "dc03a3014b6a4e9193a3000000000502";
            public const string Sky_SiccatiteHot_Feature = "dc03a3014b6a4e9193a3000000000503";
            public const string Sky_SiccatiteCold_Feature = "dc03a3014b6a4e9193a3000000000504";
            public const string Sky_Djezet_Feature = "dc03a3014b6a4e9193a3000000000505";
            public const string Sky_Noqual_Feature = "dc03a3014b6a4e9193a3000000000506";
            public const string Sky_Abysium_Feature = "dc03a3014b6a4e9193a3000000000507";
            public const string Sky_Horacalcum_Feature = "dc03a3014b6a4e9193a3000000000508";
            public const string Sky_Noqual_DispelBuff = "dc03a3014b6a4e9193a3000000000516";
            public const string Sky_Abysium_RadiationDebuff = "dc03a3014b6a4e9193a3000000000517";

            // 06xx：十七项赛博植入物、配套 Buff/主动技、自研蓝图与老档重复补偿特性
            public const string Imp_Capacitor_Feature = "dc03a3014b6a4e9193a3000000000601";
            public const string Imp_MemoryCore_Feature = "dc03a3014b6a4e9193a3000000000602";
            public const string Imp_MetamagicCoproc_Feature = "dc03a3014b6a4e9193a3000000000603";
            public const string Imp_ServoArm_Feature = "dc03a3014b6a4e9193a3000000000604";
            public const string Imp_VisualCortex_Feature = "dc03a3014b6a4e9193a3000000000605";
            public const string Imp_SmartBallistics_Feature = "dc03a3014b6a4e9193a3000000000606";
            public const string Imp_ReflexSynergy_Feature = "dc03a3014b6a4e9193a3000000000607";
            public const string Imp_NaniteHeart_Feature = "dc03a3014b6a4e9193a3000000000608";
            public const string Imp_MithralPlating_Feature = "dc03a3014b6a4e9193a3000000000609";
            public const string Imp_ForceField_Feature = "dc03a3014b6a4e9193a3000000000610";
            public const string Imp_AutoInjector_Feature = "dc03a3014b6a4e9193a3000000000611";
            public const string Imp_AdrenalinePump_Feature = "dc03a3014b6a4e9193a3000000000612";
            public const string Imp_MindFirewall_Feature = "dc03a3014b6a4e9193a3000000000613";
            public const string Imp_PainEditor_Feature = "dc03a3014b6a4e9193a3000000000614";
            public const string Imp_ConstructFrame_Feature = "dc03a3014b6a4e9193a3000000000615";
            public const string Imp_TacticalEye_Feature = "dc03a3014b6a4e9193a3000000000616";
            public const string Imp_PlasmaEmitter_Feature = "dc03a3014b6a4e9193a3000000000617";

            public const string Imp_ForceField_Buff = "dc03a3014b6a4e9193a3000000000630";
            public const string Imp_AdrenalinePump_Buff = "dc03a3014b6a4e9193a3000000000632";
            public const string Imp_PlasmaEmitter_Resource = "dc03a3014b6a4e9193a3000000000637";
            public const string Imp_PlasmaEmitter_RayAbility = "dc03a3014b6a4e9193a3000000000638";

            public const string Feat_FavoriteMetamagicCompletelyNormal = "dc03a3014b6a4e9193a3000000000651";
            public const string Feat_SupremeEnduringFallback = "dc03a3014b6a4e9193a3000000000652";
            public const string Feat_LegacyComp_Caster = "dc03a3014b6a4e9193a3000000000653";
            public const string Feat_LegacyComp_Martial = "dc03a3014b6a4e9193a3000000000654";

            // 07xx：终极飞升核心三选一 + 神圣号超载矩阵（对齐 DLC1 天命所归规格）
            public const string Cap_Casandalee_Feature = "dc03a3014b6a4e9193a3000000000701";
            public const string Cap_SkymetalForge_Feature = "dc03a3014b6a4e9193a3000000000702";
            public const string Cap_SingularityMatrix_Feature = "dc03a3014b6a4e9193a3000000000703";
            public const string DivinityMatrixV3_Resource = "dc03a3014b6a4e9193a3000000000711";
            public const string DivinityMatrixV3_Ability = "dc03a3014b6a4e9193a3000000000712";
            public const string DivinityMatrixV3_AuraBuff = "dc03a3014b6a4e9193a3000000000713";
            public const string DivinityMatrixV3_Peak3RoundBuff = "dc03a3014b6a4e9193a3000000000714";

            // 08xx：第 4 章深渊歧路双分支与第 5 章星渊同谐合流
            public const string Act4_AbyssOverclock_Feature = "dc03a3014b6a4e9193a3000000000801";
            public const string Act4_StarshipCalib_Feature = "dc03a3014b6a4e9193a3000000000802";
            public const string Act5_AstralHarmony_Feature = "dc03a3014b6a4e9193a3000000000811";
            public const string Act5_Imprint_Abyss_Feature = "dc03a3014b6a4e9193a3000000000812";
            public const string Act5_Imprint_Starship_Feature = "dc03a3014b6a4e9193a3000000000813";
            public const string Buff_AbyssEmberKill = "dc03a3014b6a4e9193a3000000000814";
            public const string Buff_Act4_Abyss_Madness = "dc03a3014b6a4e9193a3000000000815";
            public const string Buff_Act5_Round1NoAoO = "dc03a3014b6a4e9193a3000000000816";

            // 09xx：保留给 MechSurgeryService 幂等记账隐藏特性（dc03a3014b6a4e9193a3000000000901..0922）

            // 0axx / 0bxx：保留给士气加值 +25% / +50% 的 12 项独立隐藏子特性（0a01..0a0c / 0b01..0b0c）
            public const string MoraleAmp25_Prefix = "dc03a3014b6a4e9193a3000000000a";
            public const string MoraleAmp50_Prefix = "dc03a3014b6a4e9193a3000000000b";
        }
    }
}
