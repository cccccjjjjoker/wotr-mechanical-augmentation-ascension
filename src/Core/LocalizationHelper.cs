using System.Collections.Generic;
using Kingmaker.Localization;
using Kingmaker.Localization.Shared;

namespace DCE.Core
{
    public static class LocalizationHelper
    {
        private static readonly Dictionary<string, (string ZhCN, string EnGB)> Strings = new Dictionary<string, (string, string)>();

        public static LocalizedString CreateString(string key, string zhCN, string enGB)
        {
            Strings[key] = (zhCN, enGB);
            var loc = new LocalizedString { Key = key };
            return loc;
        }

        public static void RegisterAllStrings()
        {
            // 预留全局通用文本；具体模块在 Configure() 时通过 CreateString 注册各自条目
        }

        public static void ApplyToCurrentPack()
        {
            var pack = LocalizationManager.CurrentPack;
            if (pack == null)
                return;

            bool useZh = LocalizationManager.CurrentLocale == Locale.zhCN;
            foreach (var kv in Strings)
            {
                string text = useZh ? kv.Value.ZhCN : kv.Value.EnGB;
                pack.PutString(kv.Key, text);
            }
        }
    }
}
