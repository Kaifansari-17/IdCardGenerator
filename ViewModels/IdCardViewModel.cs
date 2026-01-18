using IdCardGenerator.Models;

namespace IdCardGenerator.ViewModels
{
    public class IdCardViewModel
    {
        public List<IdCardModel> Cards { get; set; }
        public ThemeModel Theme { get; set; }
        public int IdsPerPage { get; set; }

        // ✅ NEW
        public int CardWidth { get; set; }   // in px
        public int CardHeight { get; set; }  // in px
    }



}
