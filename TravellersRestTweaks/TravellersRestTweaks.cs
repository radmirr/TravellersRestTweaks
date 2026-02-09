using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace TravellersRestTweaks
{
    [BepInPlugin("travellers.rest.mod", "Travellers Rest Tweaks Mod", "0.1")]
    public partial class TweakPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;

        private void Awake() {
            Log = Logger;
            var harmony = Harmony.CreateAndPatchAll(typeof(TweakPlugin));

            harmony.CreateClassProcessor(typeof(RecipeModder)).Patch();
        }

        public static void DebugLog(string message)
        {
            Log.LogDebug(string.Format("DEBUG: {0}", message));
        }
    }
}
