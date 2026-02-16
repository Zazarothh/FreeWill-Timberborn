using System.Collections.Generic;
using FreeWill.Core;
using Timberborn.BaseComponentSystem;
using Timberborn.BehaviorSystem;
using Timberborn.GameDistricts;
using Timberborn.NeedBehaviorSystem;
using Timberborn.NeedSystem;
using Timberborn.NeedSpecs;
using Timberborn.TimeSystem;

namespace FreeWill.Services
{
    public class FreeWillDecisionService
    {
        private static FreeWillDecisionService _instance;

        public static FreeWillDecisionService Instance => _instance;

        private readonly HashSet<int> _restingBeavers = new HashSet<int>();

        private static readonly HashSet<string> SurvivalNeeds = new HashSet<string>
        {
            "Hunger", "Thirst", "Sleep"
        };

        private const float RecoveryBuffer = 0.05f;

        private readonly FreeWillSettings _settings;
        private readonly IDayNightCycle _dayNightCycle;

        public float NeedThreshold => _settings.NeedThresholdFloat;

        public bool IsNighttime => _dayNightCycle.IsNighttime;

        public FreeWillDecisionService(FreeWillSettings settings, IDayNightCycle dayNightCycle)
        {
            _settings = settings;
            _dayNightCycle = dayNightCycle;
            _instance = this;
            _restingBeavers.Clear();
            FreeWillDebugger.ClearState();
        }

        private static int GetEntityId(BaseComponent entity)
        {
            return entity.GameObject.GetInstanceID();
        }

        /// <summary>
        /// Returns true if the beaver's district has a building that can satisfy the given need.
        /// </summary>
        private static bool CanSatisfyNeed(BaseComponent entity, string needId)
        {
            var citizen = entity.GetComponent<Citizen>();
            if (citizen == null || !citizen.HasAssignedDistrict)
                return false;

            var districtService = citizen.AssignedDistrict.GetComponent<DistrictNeedBehaviorService>();
            if (districtService == null)
                return false;

            // Sleep uses the essential behavior system, not DistrictNeedBehaviorService.
            // Dwellings that provide Shelter also provide Sleep, so check Shelter as proxy.
            string trackingId = needId == "Sleep" ? "Shelter" : needId;
            return NeedProviderTracker.HasProviderForNeed(districtService, trackingId);
        }

        public bool ShouldBeaverWork(BaseComponent entity)
        {
            var needManager = entity.GetComponent<NeedManager>();
            if (needManager == null)
                return true;

            int id = GetEntityId(entity);

            // Nighttime rest: beavers go home to sleep (enables breeding).
            // Only if their district has a dwelling they can sleep in.
            if (_dayNightCycle.IsNighttime && CanSatisfyNeed(entity, "Sleep"))
            {
                _restingBeavers.Add(id);
                return false;
            }

            float threshold = _settings.NeedThresholdFloat;

            // Phase 1: Check if any need is below threshold AND has a building to satisfy it
            for (int i = 0; i < needManager.NeedSpecs.Length; i++)
            {
                NeedSpec spec = needManager.NeedSpecs[i];
                string needId = spec.Id;

                if (!needManager.NeedIsActive(needId))
                    continue;

                bool belowThreshold;
                if (SurvivalNeeds.Contains(needId))
                    belowThreshold = needManager.GetNeedPoints(needId) <= threshold;
                else
                    belowThreshold = needManager.NeedIsBelowWarningThreshold(needId);

                if (belowThreshold && CanSatisfyNeed(entity, needId))
                {
                    _restingBeavers.Add(id);
                    return false;
                }
            }

            // Phase 2: Hysteresis for beavers already resting
            if (_restingBeavers.Contains(id))
            {
                var behaviorManager = entity.GetComponent<BehaviorManager>();
                if (behaviorManager != null && behaviorManager.IsRunningBehavior<NeedBehavior>())
                    return false;

                // Require survival needs to recover above threshold + buffer
                // before returning to work (prevents rapid oscillation)
                float recoveryThreshold = threshold + RecoveryBuffer;
                for (int i = 0; i < needManager.NeedSpecs.Length; i++)
                {
                    NeedSpec spec = needManager.NeedSpecs[i];
                    string needId = spec.Id;

                    if (!needManager.NeedIsActive(needId))
                        continue;

                    if (SurvivalNeeds.Contains(needId) &&
                        needManager.GetNeedPoints(needId) < recoveryThreshold &&
                        CanSatisfyNeed(entity, needId))
                        return false;
                }

                _restingBeavers.Remove(id);
            }

            return true;
        }

        public bool IsResting(BaseComponent entity)
        {
            return _restingBeavers.Contains(GetEntityId(entity));
        }

        public string GetRefusalDetail(BaseComponent entity)
        {
            var needManager = entity.GetComponent<NeedManager>();
            if (needManager == null)
                return "no NeedManager";

            int id = GetEntityId(entity);
            float threshold = _settings.NeedThresholdFloat;

            for (int i = 0; i < needManager.NeedSpecs.Length; i++)
            {
                NeedSpec spec = needManager.NeedSpecs[i];
                string needId = spec.Id;

                if (!needManager.NeedIsActive(needId))
                    continue;

                float points = needManager.GetNeedPoints(needId);

                if (SurvivalNeeds.Contains(needId) && points <= threshold)
                {
                    bool canSatisfy = CanSatisfyNeed(entity, needId);
                    return $"{needId}={points:F2} below threshold {threshold:F2}" +
                           (canSatisfy ? "" : " (no building)");
                }

                if (needManager.NeedIsBelowWarningThreshold(needId))
                {
                    bool canSatisfy = CanSatisfyNeed(entity, needId);
                    return $"{needId}={points:F2} below warning threshold" +
                           (canSatisfy ? "" : " (no building)");
                }
            }

            if (_dayNightCycle.IsNighttime)
                return "nighttime rest";

            if (_restingBeavers.Contains(id))
                return "hysteresis: recovering";

            return "all needs OK";
        }
    }
}
