namespace BunWulfEducational
{
    using Eco.Mods.TechTree;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Localization;

    [RequiresSkill(typeof(LibrarianSkill), 1)]
    public partial class LibrarianAgricultureResearchPaperBasicRecipe : AgricultureResearchPaperBasicRecipe
    {
        public LibrarianAgricultureResearchPaperBasicRecipe()
            : base()
        {
            this.Initialize(
                displayText: Localizer.DoStr("Librarian Agriculture Research Paper Basic"),
                recipeType: typeof(LibrarianAgricultureResearchPaperBasicRecipe)
            );
        }
    }
}
