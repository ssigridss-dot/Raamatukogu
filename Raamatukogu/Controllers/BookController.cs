using Microsoft.AspNetCore.Mvc;
using Raamatukogu.Core.Domain;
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
        public async Task<IActionResult> Index(int? year, string? title, bool borrowed = false)
        {
            List<Book> books = new();

            if (year.HasValue)
            {
                books = await _bookServices.GetByPublishedYear(year.Value);
            }
            else if (!string.IsNullOrWhiteSpace(title))
            {
                var book = await _bookServices.GetByTitle(title.Trim());

                if (book != null)
                {
                    books.Add(book);
                }
            }
            else if (borrowed)
            {
                books = await _bookServices.GetBorrowedBooks();
            }
            else
            {
                books = await _bookServices.GetAll();
            }

            var result = books.Select(x => new BookIndexViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Author = x.Author,
                PublishedYear = x.PublishedYear,
                IsAvailable = x.IsAvailable
            }).ToList();

            return View(result);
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