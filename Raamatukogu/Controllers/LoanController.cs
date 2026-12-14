using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Models.Loan;

namespace Raamatukogu.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanServices _loanServices;
        private readonly IBookServices _bookServices;
        private readonly IReaderServices _readerServices;

        public LoanController
            (
                ILoanServices loanServices,
                IBookServices bookServices,
                IReaderServices readerServices
            )
        {
            _loanServices = loanServices;
            _bookServices = bookServices;
            _readerServices = readerServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? readerId)
        {
            var loans = readerId.HasValue
                ? await _loanServices.GetByReaderId(readerId.Value)
                : await _loanServices.GetAll();

            var readers = await _readerServices.GetAll();

            ViewBag.Readers = new SelectList(
                readers, "Id", "FullName", readerId);

            var result = loans.Select(x => new LoanIndexViewModel
            {
                Id = x.Id,
                BookTitle = x.Book.Title,
                ReaderName = x.Reader.FullName,
                LoanDate = x.LoanDate,
                ReturnDate = x.ReturnDate
            }).ToList();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            LoanCreateViewModel vm = new();

            await GetDropdownLists(vm);

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoanCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await GetDropdownLists(vm);
                return View(vm);
            }

            LoanDto dto = new()
            {
                BookId = vm.BookId,
                ReaderId = vm.ReaderId
            };

            var result = await _loanServices.Create(dto);

            if (result == null)
            {
                ModelState.AddModelError("", "Unable to create loan.");

                await GetDropdownLists(vm);
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var result = await _loanServices.ReturnBook(id);

            if (result == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task GetDropdownLists(LoanCreateViewModel vm)
        {
            var books = await _bookServices.GetAll();
            var readers = await _readerServices.GetAll();

            vm.Books = books
                .Where(x => x.IsAvailable == true)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Title
                }).ToList();

            vm.Readers = readers
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.FullName
                }).ToList();
        }
    }
}