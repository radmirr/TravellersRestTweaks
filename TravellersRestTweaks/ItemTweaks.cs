using BepInEx;
using BepInEx.Logging;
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
        [HarmonyPatch(typeof(DrinkDispenser), "Awake")]
        [HarmonyPostfix]
        static void DrinkDispenserAwake(DrinkDispenser __instance)
        {
            __instance.maxStack = 99;
        }

        [HarmonyPatch(typeof(AgingBarrel), "Awake")]
        [HarmonyPostfix]
        static void AgingBarrelAwake(AgingBarrel __instance)
        {
            for (int i = 0; i < __instance.inputSlot.Length; i++) {
                __instance.inputSlot[i].maxStack = 99;
            }
        }

        //[HarmonyPatch(typeof(CommonReferences), "Awake")]
        //[HarmonyPostfix]
        //static void WaterBucketAwake(CommonReferences __instance)
        //{
        //    __instance.bucketItem = __instance.bucketOfWaterItem;
        //}

        [HarmonyPatch(typeof(RecipeDatabaseAccessor), "Awake")]
        [HarmonyPostfix]
        static void RecipeAwake(RecipeDatabaseAccessor __instance)
        {
            var recipes = RecipeDatabaseAccessor.GetAllRecipes();

            for (int i = 0; i < recipes.Length; i++) {
                var recipe = recipes[i];

                var x = recipe.output;

                var multiplier = 99f / x.amount;

                var sellPrice = x.item.sellPrice;

                // Convert price to copper
                var sellPriceCopper = sellPrice.copper + sellPrice.silver * 100 + sellPrice.gold * 1000;

                if (sellPriceCopper == 0) {
                    continue;
                }

                // Multiply price in copper
                //int sellPriceCopperNew = (int) (sellPriceCopper * multiplier);

                // Recalculate price in gold, silver ,copper
                //var gold = sellPriceCopperNew / 10000;
                //var silver = (sellPriceCopperNew % 10000) / 100;
                //var copper = (sellPriceCopperNew % 10000) % 100;

                //if (x.item is Food food) {
                //    var price = new Price(copper, silver, gold);
                //}

                recipe.output = new ItemAmount(x.item, 99);
            }
        }
    }
}
