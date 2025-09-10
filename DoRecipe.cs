using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace BDsInstantNoodle
{
    [StaticConstructorOnStartup]
	public class DoRecipe
    {
        [HarmonyPatch(typeof(GenRecipe), "MakeRecipeProducts", new Type[] { typeof(RecipeDef), typeof(Pawn), typeof(List<Thing>), typeof(Thing), typeof(IBillGiver), typeof(Precept_ThingStyle) })]
        static class DoRecipe_PreFix
        {
            [HarmonyPrefix]
            static bool PreFix(RecipeDef recipeDef, Pawn worker, List<Thing> ingredients, Thing dominantIngredient, IBillGiver billGiver, Precept_ThingStyle precept, ref IEnumerable<Thing> __result)
            {
                if(Recipes.GetRecipeDefNames().Contains(recipeDef.defName))
                {
					__result = MakeRecipeProducts(recipeDef, worker, ingredients, dominantIngredient, billGiver, precept);
                    return false;
                }
                return true;
            }
        }
		private static IEnumerable<Thing> MakeRecipeProducts(RecipeDef recipeDef, Pawn worker, List<Thing> ingredients, Thing dominantIngredient, IBillGiver billGiver, Precept_ThingStyle precept = null)
		{
			MethodInfo minfo = typeof(GenRecipe).GetMethod("PostProcessProduct", BindingFlags.Static | BindingFlags.NonPublic);
			float efficiency;
			if (recipeDef.efficiencyStat == null)
			{
				efficiency = 1f;
			}
			else
			{
				efficiency = worker.GetStatValue(recipeDef.efficiencyStat, true);
			}
			if (recipeDef.workTableEfficiencyStat != null)
			{
				if (billGiver is Building_WorkTable building_WorkTable)
				{
					efficiency *= building_WorkTable.GetStatValue(recipeDef.workTableEfficiencyStat, true);
				}
			}
			if (recipeDef.products != null)
			{
				int num;
				for (int i = 0; i < recipeDef.products.Count; i = num + 1)
				{
					ThingDefCountClass thingDefCountClass = recipeDef.products[i];
					ThingDef stuff;
					if (thingDefCountClass.thingDef.MadeFromStuff)
					{
						stuff = dominantIngredient.def;
					}
					else
					{
						stuff = null;
					}
					Thing thing = ThingMaker.MakeThing(thingDefCountClass.thingDef, stuff);
					thing.stackCount = Mathf.CeilToInt((float)thingDefCountClass.count * efficiency);
					if (dominantIngredient != null && recipeDef.useIngredientsForColor)
					{
						thing.SetColor(dominantIngredient.DrawColor, false);
					}
					CompIngredients compIngredients = thing.TryGetComp<CompIngredients>();
					if (compIngredients != null)
					{
						for (int k = 0; k < ingredients.Count; k++)
						{
							if (ingredients[k].TryGetComp<CompIngredients>() is CompIngredients sonComp)
							{
								foreach(ThingDef def in sonComp.ingredients)
								{
									compIngredients.RegisterIngredient(def);
								}
							}
							else
							{
								compIngredients.RegisterIngredient(ingredients[k].def);
							}
						}
					}
					CompFoodPoisonable compFoodPoisonable = thing.TryGetComp<CompFoodPoisonable>();
					if (compFoodPoisonable != null)
					{
						Room room = worker.GetRoom(RegionType.Set_All);
						if (Rand.Chance((room != null) ? room.GetStat(RoomStatDefOf.FoodPoisonChance) : RoomStatDefOf.FoodPoisonChance.roomlessScore))
						{
							compFoodPoisonable.SetPoisoned(FoodPoisonCause.FilthyKitchen);
						}
						else if (Rand.Chance(worker.GetStatValue(StatDefOf.FoodPoisonChance, true)))
						{
							compFoodPoisonable.SetPoisoned(FoodPoisonCause.IncompetentCook);
						}
					}
					yield return (Thing)minfo.Invoke(null,new object[] { thing, recipeDef, worker, precept });
					num = i;
				}
			}
			if (recipeDef.specialProducts != null)
			{
				int num;
				for (int i = 0; i < recipeDef.specialProducts.Count; i = num + 1)
				{
					for (int j = 0; j < ingredients.Count; j = num + 1)
					{
						Thing thing2 = ingredients[j];
						SpecialProductType specialProductType = recipeDef.specialProducts[i];
						if (specialProductType != SpecialProductType.Butchery)
						{
							if (specialProductType == SpecialProductType.Smelted)
							{
								foreach (Thing product in thing2.SmeltProducts(efficiency))
								{
									yield return (Thing)minfo.Invoke(null, new object[] { product, recipeDef, worker, precept });
								}
							}
						}
						else
						{
							foreach (Thing product2 in thing2.ButcherProducts(worker, efficiency))
							{
								yield return (Thing)minfo.Invoke(null, new object[] { product2, recipeDef, worker, precept });
							}
						}
						num = j;
					}
					num = i;
				}
			}
			yield break;
		}
	}
}
