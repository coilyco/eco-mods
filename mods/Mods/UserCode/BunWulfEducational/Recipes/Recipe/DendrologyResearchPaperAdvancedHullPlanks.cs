namespace BunWulfEducational
{
    using Eco.Mods.TechTree;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Localization;

    [RequiresSkill(typeof(LibrarianSkill), 3)]
    public partial class LibrarianDendrologyResearchPaperAdvancedHullPlanksRecipe : DendrologyResearchPaperAdvancedHullPlanksRecipe
    {
        public LibrarianDendrologyResearchPaperAdvancedHullPlanksRecipe()
            : base()
        {
            this.Initialize(
                displayText: Localizer.DoStr("Librarian Dendrology Research Paper Advanced Hull Planks"),
                recipeType: typeof(LibrarianDendrologyResearchPaperAdvancedHullPlanksRecipe)
            );
        }
    }
}
