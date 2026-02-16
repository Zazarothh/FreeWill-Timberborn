using System.Collections.Generic;
using Timberborn.NeedBehaviorSystem;

namespace FreeWill.Services
{
    /// <summary>
    /// Tracks which needs have available buildings/facilities per district.
    /// Updated via Harmony patches on DistrictNeedBehaviorService.AddNeedBehavior/RemoveNeedBehavior.
    /// </summary>
    public static class NeedProviderTracker
    {
        // district service → (needId → provider count)
        private static readonly Dictionary<DistrictNeedBehaviorService, Dictionary<string, int>>
            _providerCounts = new Dictionary<DistrictNeedBehaviorService, Dictionary<string, int>>();

        public static void AddProvider(DistrictNeedBehaviorService service, string needId)
        {
            if (!_providerCounts.TryGetValue(service, out var counts))
            {
                counts = new Dictionary<string, int>();
                _providerCounts[service] = counts;
            }
            counts.TryGetValue(needId, out int count);
            counts[needId] = count + 1;
        }

        public static void RemoveProvider(DistrictNeedBehaviorService service, string needId)
        {
            if (!_providerCounts.TryGetValue(service, out var counts))
                return;

            if (counts.TryGetValue(needId, out int count))
            {
                if (count <= 1)
                    counts.Remove(needId);
                else
                    counts[needId] = count - 1;
            }
        }

        public static bool HasProviderForNeed(DistrictNeedBehaviorService service, string needId)
        {
            return _providerCounts.TryGetValue(service, out var counts) &&
                   counts.TryGetValue(needId, out int count) && count > 0;
        }

        public static void Clear()
        {
            _providerCounts.Clear();
        }
    }
}
