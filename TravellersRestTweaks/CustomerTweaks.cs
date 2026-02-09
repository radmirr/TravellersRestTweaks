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

        [HarmonyPatch(typeof(Customer), "Awake")]
        [HarmonyPrefix]
        public static void CustomerAwake(Customer __instance)
        {
            __instance.customerInfo.rowdyCustomersProbability = 0;
            __instance.customerInfo.floorDirtProbability = 5;
        }
    }
}
