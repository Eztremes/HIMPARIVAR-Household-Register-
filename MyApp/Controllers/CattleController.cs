using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
  // Your EF Core context namespace
using MyApp.Models;

namespace MyApp.Controllers
{
    public class CattleController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor to inject DbContext
        public CattleController(AppDbContext context)
        {
            _context = context;
        }

        private List<SelectListItem> GetParivarList()
        {
            // Query RegisterTable to get parivar entries
            var parivarList = _context.RegisterTable
                .Select(r => new SelectListItem
                {
                    Value = r.ParivarId.ToString(),  // assuming RegisterTable has ParivarId field
                    Text = r.HeadNameHindi  // or any meaningful name from RegisterTable
                })
                .ToList();

            return parivarList;
        }

        public IActionResult AddCattle()
        {
            ViewBag.ParivarList = GetParivarList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddCattle(Cattle model)
        {
            if (ModelState.IsValid)
            {
                _context.Cattles.Add(model);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "पशु सफलतापूर्वक दर्ज किया गया।";
                return RedirectToAction("AddCattle");
            }

            ViewBag.ParivarList = GetParivarList();
            return View(model);
        }

    }
}
