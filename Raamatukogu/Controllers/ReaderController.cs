using Microsoft.AspNetCore.Mvc;
using Raamatukogu.Core.Dto;
using Raamatukogu.Core.ServiceInterface;
using Raamatukogu.Models.Reader;

namespace Raamatukogu.Controllers
{
    public class ReaderController : Controller
    {
        private readonly IReaderServices _readerServices;

        public ReaderController
            (
                IReaderServices readerServices
            )
        {
            _readerServices = readerServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var readers = await _readerServices.GetAll();

            var result = readers.Select(x => new ReaderIndexViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email
            }).ToList();

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ReaderCreateUpdateViewModel vm = new();

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReaderCreateUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            ReaderDto dto = new()
            {
                FullName = vm.FullName,
                Email = vm.Email
            };

            await _readerServices.Create(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}