using Microsoft.AspNetCore.Mvc;
using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Models.Book;

namespace Raamatukogu.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookServices _bookServices;

        public BookController
            (
                IBookServices bookServices
            )
        {
            _bookServices = bookServices;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            BookCreateUpdateViewModel vm = new();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            BookDto dto = new()
            {
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear
            };

            await _bookServices.Create(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}