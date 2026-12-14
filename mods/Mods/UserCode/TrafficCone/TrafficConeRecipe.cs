namespace TrafficCone
{
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;

    // Priced under the vanilla plastic furniture at the same machine (a chair is 12 plastic at Oil Drilling 2),
    // so cones are cheap enough to set down in rows.
    [RequiresSkill(typeof(OilDrillingSkill), 1)]
    public partial class TrafficConeRecipe : RecipeFamily
    {
        public TrafficConeRecipe()
        {
            Recipe recipe = new();
            recipe.Init(
                name: "Traffic Cone",
                displayName: Localizer.DoStr("Traffic Cone"),
                ingredients: new List<IngredientElement>
                {
                    new(typeof(PlasticItem), 3, typeof(OilDrillingSkill)),
                    new(typeof(SyntheticRubberItem), 1, typeof(OilDrillingSkill)),
                },
                items: new List<CraftingElement> { new CraftingElement<TrafficConeItem>(2) }
            );
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1;
            this.LaborInCalories = this.CreateLaborInCaloriesValue(40, typeof(OilDrillingSkill));
            this.CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(TrafficConeRecipe),
                start: 0.5f,
                skillType: typeof(OilDrillingSkill)
            );
            this.Initialize(
                displayText: Localizer.DoStr("Traffic Cone"),
                recipeType: typeof(TrafficConeRecipe)
            );
            CraftingComponent.AddRecipe(tableType: typeof(InjectionMoldMachineObject), recipeFamily: this);
        }
    }
}
