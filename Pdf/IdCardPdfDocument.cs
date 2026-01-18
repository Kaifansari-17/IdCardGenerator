//using IdCardGenerator.Models;
//using QuestPDF.Fluent;
//using QuestPDF.Helpers;
//using QuestPDF.Infrastructure;

//public class IdCardPdfDocument : IDocument
//{
//    private readonly List<IdCardModel> _cards;
//    private readonly ThemeModel _theme;
//    private readonly int _idsPerPage;

//    public IdCardPdfDocument(
//        List<IdCardModel> cards,
//        ThemeModel theme,
//        int idsPerPage)
//    {
//        _cards = cards;
//        _theme = theme;
//        _idsPerPage = idsPerPage;
//    }

//    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

//    public void Compose(IDocumentContainer container)
//    {
//        container.Page(page =>
//        {
//            page.Size(PageSizes.A4);
//            page.Margin(20);

//            page.Content().Column(col =>
//            {
//                for (int i = 0; i < _cards.Count; i += _idsPerPage)
//                {
//                    col.Item().Grid(grid =>
//                    {
//                        grid.Columns(3);

//                        foreach (var card in _cards.Skip(i).Take(_idsPerPage))
//                        {
//                            grid.Item()
//                                .Border(1)
//                                .BorderColor(_theme.BorderColor)
//                                .Background(_theme.BackgroundColor)
//                                .Padding(10)
//                                .AlignCenter()
//                                .Column(c =>
//                                {
//                                    if (card.PhotoBytes != null)
//                                    {
//                                        c.Item()
//                                         .Height(60)
//                                         .Image(card.PhotoBytes, ImageScaling.FitArea);
//                                    }
//                                    else
//                                    {
//                                        c.Item().Text("NO PHOTO").FontSize(8);
//                                    }

//                                    c.Item().Text(card.Name)
//                                        .Bold()
//                                        .FontColor(_theme.TextColor);

//                                    c.Item().Text(card.EmployeeId)
//                                        .FontColor(_theme.TextColor);

//                                    c.Item().Text(card.Department)
//                                        .FontColor(_theme.TextColor);
//                                });
//                        }
//                    });

//                    if (i + _idsPerPage < _cards.Count)
//                        col.Item().PageBreak();
//                }
//            });
//        });
//    }
//}
