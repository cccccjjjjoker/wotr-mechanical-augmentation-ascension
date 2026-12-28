using System;
using System.Collections.Generic;

namespace DCE.Modules.MechAscension
{
    // Runtime only. The number never goes into a save, a blueprint or a setting.
    internal static class MechMenuRoute
    {
        internal const int Preferred = 15100;
        internal static int Allocate(IEnumerable<int> occupied)
        {
            var used = new HashSet<int>(occupied);
            int id = Preferred;
            while (used.Contains(id)) ++id;
            return id;
        }

        internal static int InsertAt(List<int> ids)
        {
            int index = ids.IndexOf(5); // Mythic
            if (index >= 0) return index + 1;
            index = ids.IndexOf(6); // Spellbook
            if (index >= 0) return index;
            index = ids.IndexOf(50); // leave any VA2 tail intact
            return index < 0 ? ids.Count : index;
        }

        internal static int VisibleIndex(IEnumerable<int> ids, int own)
        {
            int n = 0;
            foreach (int id in ids)
            {
                if (id == own) return n;
                if (id != 1 && id != 3) ++n; // Equipment and SmartItem have no buttons
            }
            return -1;
        }
    }
}
