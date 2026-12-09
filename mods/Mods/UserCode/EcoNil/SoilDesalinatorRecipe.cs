namespace EcoNil
{
    using System.Collections.Generic;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;

    // First-pass balance, mirroring DirectCarbonCapture's fan and cartridge. Vanilla-only ingredients so EcoNil
    // keeps no dependency on BunWulf (DCC's cartridge needs the BunWulf Chemical Laboratory).
    [RequiresSkill(typeof(MechanicsSkill), 2)]
    public partial class SoilDesalinatorRecipe : RecipeFamily
    {
        public SoilDesalinatorRecipe()
        {
            Recipe recipe = new();
            recipe.Init(
                name: "Soil Desalinator",
                displayName: Localizer.DoStr("Soil Desalinator"),
                ingredients: new List<IngredientElement>
                {
                    new(typeof(DesalinatorItem), 1, staticIngredient: true),
                    new(typeof(ElectricMotorItem), 1, staticIngredient: true),
                    new(typeof(SteelPipeItem), 8, typeof(MechanicsSkill)),
                },
                items: new List<CraftingElement> { new CraftingElement<SoilDesalinatorItem>() }
            );
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 25;
            this.LaborInCalories = this.CreateLaborInCaloriesValue(100, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(SoilDesalinatorRecipe),
                start: 20,
                skillType: typeof(MechanicsSkill)
            );
            this.Initialize(
                displayText: Localizer.DoStr("Soil Desalinator"),
                recipeType: typeof(SoilDesalinatorRecipe)
            );
            CraftingComponent.AddRecipe(tableType: typeof(AssemblyLineObject), recipeFamily: this);
        }
    }

    [RequiresSkill(typeof(MechanicsSkill), 2)]
    public partial class SaltFilterCartridgeRecipe : RecipeFamily
    {
        public SaltFilterCartridgeRecipe()
        {
            Recipe recipe = new();
            recipe.Init(
                name: "Salt Filter Cartridge",
                displayName: Localizer.DoStr("Salt Filter Cartridge"),
                ingredients: new List<IngredientElement>
                {
                    new(typeof(PlasticItem), 4, typeof(MechanicsSkill)),
                    new(typeof(PaperItem), 6, typeof(MechanicsSkill)),
                    new(typeof(SandItem), 2, typeof(MechanicsSkill)),
                },
                items: new List<CraftingElement> { new CraftingElement<SaltFilterCartridgeItem>() }
            );
            this.Recipes = new List<Recipe> { recipe };
            this.ExperienceOnCraft = 1;
            this.LaborInCalories = this.CreateLaborInCaloriesValue(20, typeof(MechanicsSkill));
            this.CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(SaltFilterCartridgeRecipe),
                start: 1,
                skillType: typeof(MechanicsSkill)
            );
            this.Initialize(
                displayText: Localizer.DoStr("Salt Filter Cartridge"),
                recipeType: typeof(SaltFilterCartridgeRecipe)
            );
            CraftingComponent.AddRecipe(tableType: typeof(MachinistTableObject), recipeFamily: this);
        }
    }
}
