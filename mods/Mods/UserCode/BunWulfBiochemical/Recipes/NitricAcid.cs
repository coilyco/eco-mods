namespace BunWulfBioChemical
{
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;

    // Biochemist route to Oil Drilling's nitric acid, same inputs and output, so a Biochemist never needs the forbidden skill.
    [RequiresSkill(typeof(BiochemistSkill), 1)]
    public partial class BiochemistNitricAcidRecipe : RecipeFamily
    {
        public BiochemistNitricAcidRecipe()
        {
            Recipe recipe = new();
            recipe.Init(
                name: "BiochemistNitricAcid",
                displayName: Localizer.DoStr("Nitric Acid"),
                ingredients: new List<IngredientElement>
                {
                    new(
                        typeof(CompostFertilizerItem),
                        3,
                        typeof(BiochemistSkill),
                        typeof(BiochemistLavishResourcesTalent)
                    ),
                    new(
                        typeof(CrushedCopperOreItem),
                        2,
                        typeof(BiochemistSkill),
                        typeof(BiochemistLavishResourcesTalent)
                    ),
                },
                items: new List<CraftingElement> { new CraftingElement<NitricAcidItem>(1) }
            );
            Recipes = new List<Recipe> { recipe };
            ExperienceOnCraft = 1;
            LaborInCalories = CreateLaborInCaloriesValue(50, typeof(BiochemistSkill));
            CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(BiochemistNitricAcidRecipe),
                start: 1,
                skillType: typeof(BiochemistSkill),
                typeof(BiochemistParallelSpeedTalent)
            );
            Initialize(
                displayText: Localizer.DoStr("Nitric Acid"),
                recipeType: typeof(BiochemistNitricAcidRecipe)
            );
            CraftingComponent.AddRecipe(
                tableType: typeof(ChemicalLaboratoryObject),
                recipeFamily: this
            );
        }
    }
}
