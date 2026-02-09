using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace TravellersRestTweaks
{
    [HarmonyPatch(typeof(Price), "KGBPOGANAIM", typeof(Price), typeof(float))]
    class RecipeModder
    {
        //static MethodBase TargetMethod()
        //{
        //    var method = AccessTools.FirstMethod(
        //        typeof(Price),
        //        m => m.ReturnType == typeof(Price) 
        //            && m.GetParameters().Length == 2 
        //            && m.GetParameters()[0].ParameterType == typeof(Price) 
        //            && m.GetParameters()[1].ParameterType == typeof(float)
        //            && m.IsStatic == true
        //    );

        //    Debug.Log("PATCHING: " + method);

        //    return method;
        //}

        static void Prefix([HarmonyArgument(0)] ref Price price, [HarmonyArgument(1)] ref float count, ref Price __result)
        {
            //Debug.Log("Prefix for calculation method");
            //Debug.Log(String.Format("Price in {0}", price));
            //Debug.Log(String.Format("Count in {0}", count));
            //Debug.Log(String.Format("Price out {0}", __result));

            if (count == 0.01010101f) {
                count = 0.05f;
            }
        }
    }
}
