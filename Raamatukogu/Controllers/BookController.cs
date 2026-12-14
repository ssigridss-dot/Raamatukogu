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

            return View("CreateUpdate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookCreateUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("CreateUpdate", vm);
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

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            BookCreateUpdateViewModel vm = new()
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear
            };

            return View("CreateUpdate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(BookCreateUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("CreateUpdate", vm);
            }

            BookDto dto = new()
            {
                Id = vm.Id,
                Title = vm.Title
            };

            var result = await _bookServices.Update(dto);

            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            BookDetailsViewModel vm = new()
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            BookDetailsViewModel vm = new()
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _bookServices.Delete(id);

            if (result == null)
            {
                TempData["Error"] = "The book does not exist or is borrowed.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}