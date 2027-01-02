using Exiled.API.Extensions;
using Exiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Enum;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KruacentExiled.CustomItems.API.Features
{
    public static class KECustomItemPicker
    {
        public static IEnumerable<KECustomItem> All => CustomItem.Registered.OfType<KECustomItem>();

        public static IEnumerable<KECustomItem> GetByRank(IEnumerable<ItemRank> ranks)
        {
            return All.Where(item => ranks.Contains(item.Rank));
        }

        public static KECustomItem GetRandom(IEnumerable<ItemRank> ranks)
        {
            return GetByRank(ranks).GetRandomValue();
        }

        public static bool TryGetRandom(IEnumerable<ItemRank> ranks, out KECustomItem item)
        {
            item = GetRandom(ranks);
            return item != null;
        }
    }
}
