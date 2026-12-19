namespace BunWulfEducational
{
    using Eco.Mods.TechTree;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Localization;

    [RequiresSkill(typeof(LibrarianSkill), 3)]
    public partial class LibrarianGatheringResearchPaperAdvancedRecipe : GatheringResearchPaperAdvancedRecipe
    {
        public LibrarianGatheringResearchPaperAdvancedRecipe()
            : base()
        {
            this.Initialize(
                displayText: Localizer.DoStr("Librarian Gathering Research Paper Advanced"),
                recipeType: typeof(LibrarianGatheringResearchPaperAdvancedRecipe)
            );
        }
    }
}
