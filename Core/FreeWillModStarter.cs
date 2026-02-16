using HarmonyLib;
using Timberborn.ModManagerScene;

namespace FreeWill.Core
{
    public class FreeWillModStarter : IModStarter
    {
        private const string HarmonyId = "FreeWill";

        public void StartMod(IModEnvironment modEnvironment)
        {
            new Harmony(HarmonyId).PatchAll();
        }
    }
}
