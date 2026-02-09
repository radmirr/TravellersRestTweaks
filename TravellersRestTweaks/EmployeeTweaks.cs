using BepInEx;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravellersRestTweaks
{
    public partial class TweakPlugin : BaseUnityPlugin
    {
        [HarmonyPatch(typeof(Barworker), "Awake")]
        [HarmonyPostfix]
        static void BarworkerAwake(Barworker __instance)
        {
            __instance.timeTakingDrink = 0.01f;
            __instance.timeAfterServe = 0.01f;
            __instance.avoidWorkProbability = 0;
        }

        [HarmonyPatch(typeof(Waiter), "Awake")]
        [HarmonyPostfix]
        static void WaiterAwake(Waiter __instance)
        {
            __instance.cleaningFloorDirtSpeed = 3f;
            __instance.cleaningTableSpeed = 1000f;
            __instance.avoidWorkProbability = 0;
        }

        [HarmonyPatch(typeof(HouseKeeper), "Awake")]
        [HarmonyPostfix]
        static void HouseKeeperAwake(HouseKeeper __instance)
        {
            __instance.makeBedSpeed = 1200f;
            __instance.timerNegotiating = 1f;
            __instance.timeTakingDrink = 0.01f;
            __instance.cleaningFloorDirtSpeed = 3f;
            __instance.cleaningTableSpeed = 1000f;
            __instance.avoidWorkProbability = 0;
        }
    }
}
