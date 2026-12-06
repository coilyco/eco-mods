namespace BunWulfBioChemical
{
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;

    // Biochemist routes to Oil Drilling's plastic outdoor furniture: 12 plastic each, same skill levels, at the Chemical Laboratory.
    public static class BiochemistPlasticFurniture
    {
        public static Recipe Build<TItem>(string name, string display)
            where TItem : Item, new()
        {
            Recipe recipe = new();
            recipe.Init(
                name: name,
                displayName: Localizer.DoStr(display),
                ingredients: new List<IngredientElement>
                {
                    new(
                        typeof(PlasticItem),
                        12,
                        typeof(BiochemistSkill),
                        typeof(BiochemistLavishResourcesTalent)
                    ),
                },
                items: new List<CraftingElement> { new CraftingElement<TItem>() }
            );
            return recipe;
        }
    }

    [RequiresSkill(typeof(BiochemistSkill), 2)]
    public partial class BiochemistPlasticOutdoorChairRecipe : RecipeFamily
    {
        public BiochemistPlasticOutdoorChairRecipe()
        {
            Recipes = new List<Recipe> { BiochemistPlasticFurniture.Build<PlasticOutdoorChairItem>("BiochemistPlasticOutdoorChair", "Plastic Outdoor Chair") };
            ExperienceOnCraft = 0.5f;
            LaborInCalories = CreateLaborInCaloriesValue(120, typeof(BiochemistSkill));
            CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(BiochemistPlasticOutdoorChairRecipe),
                start: 1,
                skillType: typeof(BiochemistSkill),
                typeof(BiochemistParallelSpeedTalent)
            );
            Initialize(
                displayText: Localizer.DoStr("Plastic Outdoor Chair"),
                recipeType: typeof(BiochemistPlasticOutdoorChairRecipe)
            );
            CraftingComponent.AddRecipe(tableType: typeof(ChemicalLaboratoryObject), recipeFamily: this);
        }
    }

    [RequiresSkill(typeof(BiochemistSkill), 3)]
    public partial class BiochemistPlasticOutdoorBenchRecipe : RecipeFamily
    {
        public BiochemistPlasticOutdoorBenchRecipe()
        {
            Recipes = new List<Recipe> { BiochemistPlasticFurniture.Build<PlasticOutdoorBenchItem>("BiochemistPlasticOutdoorBench", "Plastic Outdoor Bench") };
            ExperienceOnCraft = 0.5f;
            LaborInCalories = CreateLaborInCaloriesValue(120, typeof(BiochemistSkill));
            CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(BiochemistPlasticOutdoorBenchRecipe),
                start: 1,
                skillType: typeof(BiochemistSkill),
                typeof(BiochemistParallelSpeedTalent)
            );
            Initialize(
                displayText: Localizer.DoStr("Plastic Outdoor Bench"),
                recipeType: typeof(BiochemistPlasticOutdoorBenchRecipe)
            );
            CraftingComponent.AddRecipe(tableType: typeof(ChemicalLaboratoryObject), recipeFamily: this);
        }
    }

    [RequiresSkill(typeof(BiochemistSkill), 4)]
    public partial class BiochemistPlasticOutdoorTableRecipe : RecipeFamily
    {
        public BiochemistPlasticOutdoorTableRecipe()
        {
            Recipes = new List<Recipe> { BiochemistPlasticFurniture.Build<PlasticOutdoorTableItem>("BiochemistPlasticOutdoorTable", "Plastic Outdoor Table") };
            ExperienceOnCraft = 0.5f;
            LaborInCalories = CreateLaborInCaloriesValue(120, typeof(BiochemistSkill));
            CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(BiochemistPlasticOutdoorTableRecipe),
                start: 1,
                skillType: typeof(BiochemistSkill),
                typeof(BiochemistParallelSpeedTalent)
            );
            Initialize(
                displayText: Localizer.DoStr("Plastic Outdoor Table"),
                recipeType: typeof(BiochemistPlasticOutdoorTableRecipe)
            );
            CraftingComponent.AddRecipe(tableType: typeof(ChemicalLaboratoryObject), recipeFamily: this);
        }
    }
}
