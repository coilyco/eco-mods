namespace BunWulfBioChemical
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Bonuses;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Items.Recipes;
    using Eco.Gameplay.Modules;
    using Eco.Gameplay.Skills;
    using Eco.Mods.TechTree;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;

    [RequiresSkill(typeof(BiochemistSkill), 7)]
    [Ecopedia("Upgrade Modules", "Specialty Upgrades", subPageName: "Biochemist Upgrade Item")]
    public partial class BiochemistUpgradeRecipe : RecipeFamily
    {
        public BiochemistUpgradeRecipe()
        {
            Recipe recipe = new();
            recipe.Init(
                name: "BiochemistUpgrade",
                displayName: Localizer.DoStr("Biochemist Upgrade"),
                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(ModernUpgradeLvl4Item), 1, true),
                },
                items: new List<CraftingElement> { new CraftingElement<BiochemistUpgradeItem>() }
            );
            Recipes = new List<Recipe> { recipe };
            ExperienceOnCraft = 4; // Defines how much experience is gained when crafted.
            LaborInCalories = CreateLaborInCaloriesValue(9000, typeof(BiochemistSkill));
            CraftMinutes = CreateCraftTimeValue(
                beneficiary: typeof(BiochemistUpgradeRecipe),
                start: 18,
                skillType: typeof(BiochemistSkill),
                typeof(BiochemistParallelSpeedTalent)
            );
            Initialize(
                displayText: Localizer.DoStr("Biochemist Upgrade"),
                recipeType: typeof(BiochemistUpgradeRecipe)
            );
            CraftingComponent.AddRecipe(
                tableType: typeof(ChemicalLaboratoryObject),
                recipeFamily: this
            );
        }
    }

    [Serialized]
    [LocDisplayName("Biochemist Upgrade")]
    [LocDescription(
        "Modern Upgrade that greatly increases efficiency when crafting Biochemist recipes."
    )]
    [Weight(1)]
    [Ecopedia("Upgrade Modules", "Specialty Upgrades", createAsSubPage: true)] //_If_EcopediaPage_
    [Tag("Upgrade")]
    [Tag("SpecialtyModule")]
    [Eco.Gameplay.Items.SalvageCost(typeof(Eco.Mods.TechTree.Trash), 1f)]
    public partial class BiochemistUpgradeItem : EfficiencyModule
    {
        // Eco 14 specialty-upgrade shape, matching vanilla: the pre-14 constructor gave a 0.5 craft-time factor, -50% against vanilla's -25%.
        public BiochemistUpgradeItem() : base(ModuleTypes.None, 1f) { }

        public override float MaterialTierBump => 0f;

        public override IEnumerable<Bonus> Bonuses => new[]
        {
            new Bonus
            {
                Causes = new List<BonusCause> { new CraftBonusCause { Action = BonusAction.ResourceCost, SkillTypes = new HashSet<Type> { typeof(BiochemistSkill) } } },
                Effects = new List<BonusEffect> { new BonusEffectAdditivePercent { Percent = -0.05f, LowerIsBetter = true } },
            },
            new Bonus
            {
                Causes = new List<BonusCause> { new CraftBonusCause { Action = BonusAction.CraftTime, SkillTypes = new HashSet<Type> { typeof(BiochemistSkill) } } },
                Effects = new List<BonusEffect> { new BonusEffectMultiplicative { Value = 0.75f, LowerIsBetter = true } },
            },
        };
    }
}
