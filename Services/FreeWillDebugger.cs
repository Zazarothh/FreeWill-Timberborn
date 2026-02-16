using System.Collections.Generic;
using System.Text;
using Timberborn.BaseComponentSystem;
using Timberborn.BehaviorSystem;
using Timberborn.Characters;
using Timberborn.NeedBehaviorSystem;
using Timberborn.NeedSystem;
using Timberborn.NeedSpecs;
using Timberborn.WorkSystem;
using UnityEngine;

namespace FreeWill.Services
{
    /// <summary>
    /// Transition-based logger. Only logs when a beaver's state actually changes.
    /// All lines prefixed with [FreeWill] for easy grep/search in Player.log.
    /// Log location: %USERPROFILE%\AppData\LocalLow\Mechanistry\Timberborn\Player.log
    /// </summary>
    public static class FreeWillDebugger
    {
        private struct BeaverState
        {
            public bool RefusesWork;
            public bool Employed;
            public bool NeedBehaviorRunning;
            public bool Resting;
        }

        private static Dictionary<int, BeaverState> _states =
            new Dictionary<int, BeaverState>();

        public static void ClearState()
        {
            _states.Clear();
        }

        /// <summary>
        /// Call from Decide_Prefix after UpdateRefuseWork. Logs only state transitions.
        /// </summary>
        public static void LogDecideState(BaseComponent entity)
        {
            var worker = entity.GetComponent<Worker>();
            var workRefuser = entity.GetComponent<WorkRefuser>();
            var behaviorManager = entity.GetComponent<BehaviorManager>();
            var needManager = entity.GetComponent<NeedManager>();

            if (worker == null || workRefuser == null)
                return;

            bool refuses = workRefuser.RefusesWork;
            bool employed = worker.Employed;
            bool needRunning = behaviorManager != null &&
                               behaviorManager.IsRunningBehavior<NeedBehavior>();
            bool resting = FreeWillDecisionService.Instance?.IsResting(entity) ?? false;

            int id = entity.GameObject.GetInstanceID();

            if (_states.TryGetValue(id, out var prev))
            {
                if (prev.RefusesWork == refuses &&
                    prev.Employed == employed &&
                    prev.NeedBehaviorRunning == needRunning &&
                    prev.Resting == resting)
                    return; // No change
            }

            _states[id] = new BeaverState
            {
                RefusesWork = refuses,
                Employed = employed,
                NeedBehaviorRunning = needRunning,
                Resting = resting
            };

            string name = GetBeaverName(entity);
            string workplace = employed && worker.Workplace != null
                ? worker.Workplace.Name
                : "none";
            string needs = FormatNeeds(needManager);

            Debug.Log($"[FreeWill] {name} | Refuses={refuses} Employed={employed} NeedBhv={needRunning} Resting={resting} Workplace={workplace} | {needs}");
        }

        /// <summary>
        /// Log which need triggered work refusal with threshold details.
        /// Called only on transitions in ShouldRefuseWork_Postfix.
        /// </summary>
        public static void LogRefusalReason(BaseComponent entity, string reason)
        {
            string name = GetBeaverName(entity);
            Debug.Log($"[FreeWill] {name} | REFUSE: {reason}");
        }

        private static string GetBeaverName(BaseComponent entity)
        {
            var character = entity.GetComponent<Character>();
            if (character != null)
                return character.FirstName;
            return "Beaver#" + entity.GameObject.GetInstanceID();
        }

        private static readonly HashSet<string> SurvivalNeeds = new HashSet<string>
        {
            "Hunger", "Thirst", "Sleep"
        };

        private static string FormatNeeds(NeedManager needManager)
        {
            if (needManager == null)
                return "no needs";

            float threshold = FreeWillDecisionService.Instance?.NeedThreshold ?? 0.30f;

            var sb = new StringBuilder();
            bool first = true;
            for (int i = 0; i < needManager.NeedSpecs.Length; i++)
            {
                NeedSpec spec = needManager.NeedSpecs[i];
                string needId = spec.Id;

                if (!needManager.NeedIsActive(needId))
                    continue;

                float points = needManager.GetNeedPoints(needId);
                bool belowThreshold = SurvivalNeeds.Contains(needId)
                    ? points <= threshold
                    : needManager.NeedIsBelowWarningThreshold(needId);

                if (!first) sb.Append("  ");
                first = false;
                sb.Append(needId).Append("=");
                sb.AppendFormat("{0:F2}", points);
                if (belowThreshold) sb.Append("!");
            }

            return sb.ToString();
        }
    }
}
