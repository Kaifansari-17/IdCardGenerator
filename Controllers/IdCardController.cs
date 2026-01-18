using IdCardGenerator.Models;
using IdCardGenerator.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IdCardGenerator.Controllers
{
    public class IdCardController : Controller
    {
        private readonly ExcelReaderService _excelService;

        public IdCardController()
        {
            _excelService = new ExcelReaderService();
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Upload(IFormFile excelFile, ThemeModel theme, int IdsPerPage)
        //{
        //    var cards = _excelService.ReadExcel(excelFile);

        //    var vm = new IdCardViewModel
        //    {
        //        Cards = cards,
        //        Theme = theme,
        //        IdsPerPage = IdsPerPage
        //    };

        //    return View("Preview", vm);
        //}

        public async Task<IActionResult> Upload( IFormFile excelFile,ThemeModel theme, int IdsPerPage,  int CardWidth,  int CardHeight)
        {
            var cards = _excelService.ReadExcel(excelFile);

            var vm = new IdCardViewModel
            {
                Cards = cards,
                Theme = theme,
                IdsPerPage = IdsPerPage,
                CardWidth = CardWidth,
                CardHeight = CardHeight
            };

            //var html = await _razorRenderer.RenderViewToStringAsync(
            //    this, "PdfPreview", vm);

            //var pdfBytes = _pdfService.GeneratePdfFromHtml(html);

            // return File(pdfBytes, "application/pdf", "CodeSniffs_ID_Cards.pdf");
            return View("Preview", vm);

        }

    }

}
