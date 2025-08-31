using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MyApp.Controllers
{
    public class SeparationController : Controller
    {
        private readonly AppDbContext _context;

        public SeparationController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult ParivarSeparation()
        {
            ViewBag.ParivarList = _context.RegisterTable
                .Select(p => new SelectListItem
                {
                    Value = p.ParivarId.ToString(),
                    Text = $"{p.HeadNameEnglish}, {p.GuardianName}, {p.ParivarId}"
                }).ToList();

            return View();
        }


        [HttpGet]
        public JsonResult GetMembersByParivarId(string parivarId)
        {
            if (!int.TryParse(parivarId, out int id))
                return Json(new List<object>());

            var members = _context.Members
                .Where(m => m.ParivarId == id)
                .Select(m => new
                {
                    m.MemberId,
                    m.EnglishName
                })
                .ToList();

            return Json(members);
        }



        // CONTROLLER FOR FIRST FORM TO CONNECT DROPDOWN OF EDITPARIVAR AND PARIVARSEPARATION

        [HttpGet]
        public JsonResult GetParivarDetails(int parivarId)
        {
            var parivar = _context.RegisterTable.FirstOrDefault(p => p.ParivarId == parivarId);

            if (parivar == null)
                return Json(null);

            return Json(new
            {
                village = parivar.Village,
                economicsStatus = parivar.EconomicsStatus,
                bplNumber = parivar.BPLNumber,
                houseNumber = parivar.HouseNumber,
                category = parivar.Category,
                registrationBasis = parivar.RegistrationBasis,
                rationCardNumber = parivar.RationCardNumber,
                address = parivar.Address
            });
        }


        // CONTROLLER FOR 3RD FORM TO GET THE DETAILS OF MEMBERS 

        [HttpGet]
        public JsonResult GetMembersDetailsByParivarId(int parivarId)
        {
            var members = _context.Members
                .Where(m => m.ParivarId == parivarId)
                .Select(m => new
                {
                    memberId = m.MemberId,
                    parivarId = m.ParivarId,
                    hindiName = m.HindiName,
                    relationType = m.RelationType,
                    relatedPersonName = m.RelatedPersonName,
                    isHead = m.IsHead
                })
                .ToList();

            return Json(members);
        }

        // separation post method 

        [HttpPost]
        public async Task<IActionResult> SeparateParivarData(
    List<int> SelectedMemberIds,
    string Village,
    string HouseNumber,
    string Category,
    string RegistrationBasis,
    string Address,
    string RationCardNumber,
    byte BonofideDocumentPath,
    string EconomicsStatus)
        {
            if (SelectedMemberIds == null || !SelectedMemberIds.Any())
                return BadRequest("No members selected.");

            // Fetch selected members
            var members = await _context.Members
                                         .Where(m => SelectedMemberIds.Contains(m.MemberId))
                                         .ToListAsync();

            if (!members.Any())
                return NotFound("Selected members not found.");

            // Determine new Mukhya (head)
            var newHead = members.First();
            newHead.IsHead = "हाँ";

            // Generate a new Parivar ID
            int newParivarId = (_context.RegisterTable.Max(r => (int?)r.ParivarId) ?? 1000) + 1;

            // Create a new RegisterTable entry using provided form values
            var newRegister = new RegisterTable
            {
                ParivarId = newParivarId,
                Village = Village,
                HouseNumber = HouseNumber,
                EconomicsStatus = EconomicsStatus,
                RationCardNumber = RationCardNumber,
                Category = Category,
                Address = Address,
                HeadNameEnglish = newHead.EnglishName,
                HeadNameHindi = newHead.HindiName,
                GuardianRelation = newHead.RelationType ?? "N/A",
                GuardianName = newHead.RelatedPersonName ?? "N/A",
                Relation = newHead.RelationType ?? "Self",
                DateOfBirth = newHead.DateOfBirth ?? DateOnly.Parse("1990-01-01"),
                Gender = newHead.Gender ?? "Male",
                Religion = newHead.Religion ?? "Other",
                AadharNumber = newHead.Aadhaar ?? "000000000000",
                FamilyMobileNumber = newHead.Mobile ?? "9999999999",
                MobileNumber = newHead.Mobile ?? "9999999999",
                EducationQualification = newHead.LiteracyStatus ?? "Unknown",
                Occupation = newHead.Occupation ?? "Unknown",
                RegistrationBasis = newHead.RegistrationBasis ?? "Generated",
                CasteCategory = newHead.CasteCategory ?? "General",
                DocumentType = "Auto-Generated",
                DocumentPath = new byte[0],
                BonofideDocumentPath = newHead.SupportDocumentPath,
                Members = new List<Member>()
            };

            // Update each member's ParivarId and Head status
            foreach (var member in members)
            {
                member.ParivarId = newParivarId;
                member.IsHead = (member.MemberId == newHead.MemberId) ? "मुखिया" : "नहीं";
                newRegister.Members.Add(member);
            }

            _context.RegisterTable.Add(newRegister);
            await _context.SaveChangesAsync();

            // ✅ Set TempData message to show on the redirected page
            TempData["SuccessMessage"] = "परिवार सफलतापूर्वक अलग कर दिया गया।";

            return RedirectToAction("ParivarSeparation", "Separation");
        }







    }
}