using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Controllers
{
    public class AddMembersController : Controller
    {
        private readonly AppDbContext _context;

        public AddMembersController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public JsonResult GetTotalMember()
        {
            var totalMember = _context.Members.Count(); // or RegisterMembers if that's the correct DbSet
            return Json(totalMember);
        }





        // GET: RegisterMembers
        public async Task<IActionResult> RegisterMembersAsync()
        {
            var occupations = await _context.Occupations.ToListAsync();
            var relations = await _context.Relations.ToListAsync(); // <-- new line

            ViewBag.Occupations = occupations ?? new List<Occupation>();
            ViewBag.Relations = relations ?? new List<Relation>(); // <-- new line
            ViewBag.ParivarList = new SelectList(_context.RegisterTable, "ParivarId", "HeadNameEnglish");

            return View();
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> RegisterMembers(Member member, IFormFile supportDocument)
{
    if (!ModelState.IsValid)
    {
        return Json(new { success = false, message = "कृपया सभी आवश्यक फ़ील्ड्स भरें।" });
    }

    if (supportDocument != null && supportDocument.Length > 0)
    {
        if (supportDocument.Length > 2 * 1024 * 1024)
        {
            return Json(new { success = false, message = "फ़ाइल का आकार 2MB से अधिक है।" });
        }

        if (supportDocument.ContentType != "application/pdf")
        {
            return Json(new { success = false, message = "केवल PDF फ़ाइलें ही स्वीकार की जाती हैं।" });
        }

        using var memoryStream = new MemoryStream();
        await supportDocument.CopyToAsync(memoryStream);
        member.SupportDocumentPath = memoryStream.ToArray();
    }

    _context.Add(member);
    await _context.SaveChangesAsync();

    return Json(new { success = true, message = "सदस्य सफलतापूर्वक जोड़ा गया।" });
}

        // You can add other actions (e.g., ListMembers, EditMember, etc.) as needed


        [HttpGet]
        public JsonResult GetMembersByParivarId(string parivarId)
        {
            if (!int.TryParse(parivarId, out int id))
                return Json(new List<object>());

            var members = _context.Members
                .Where(m => m.ParivarId == id)
                .Select(m => new { m.MemberId, m.HindiName }) // ✅ use correct property
                .ToList();

            return Json(members);
        }



        public IActionResult ViewSupportDocument(int id)
        {
            var member = _context.Members.FirstOrDefault(m => m.MemberId == id);
            if (member == null || member.SupportDocumentPath == null)
            {
                return NotFound();
            }

            return File(member.SupportDocumentPath, "application/pdf");
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberDetailsById(int memberId)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
                return NotFound();

            return Json(new
            {
                hindiName = member.HindiName,
                relatedPersonName = member.RelatedPersonName,
                dateOfBirth = member.DateOfBirth?.ToString("dd/MM/yyyy"),
                gender = member.Gender,
                registrationBasis = member.RegistrationBasis,
                registrationReference = member.RegistrationReference,
                occupation = member.Occupation,
                casteCategory = member.CasteCategory,
                rationCard = member.RationCard,
                religion = member.Religion,
                aadhaar = member.Aadhaar,
                remarks = member.Remarks
            });
        }
        public JsonResult GetMemberById(int id)
        {
            var member = _context.Members.FirstOrDefault(x => x.MemberId == id);
            if (member == null)
                return Json(null);

            return Json(member);
        }


        [HttpPost]
        public IActionResult EditMember(Member model)
        {
            var existing = _context.Members.FirstOrDefault(x => x.MemberId == model.MemberId);
            if (existing == null)
                return NotFound();

            existing.HindiName = model.HindiName;
            existing.RelatedPersonName = model.RelatedPersonName; // name-based for now
            existing.DateOfBirth = model.DateOfBirth;
            existing.Gender = model.Gender;
            existing.RegistrationBasis = model.RegistrationBasis;
            existing.RegistrationReference = model.RegistrationReference;
            existing.CasteCategory = model.CasteCategory;
            existing.RationCard = model.RationCard;
            existing.Religion = model.Religion;
            existing.Aadhaar = model.Aadhaar;
            existing.Remarks = model.Remarks;
            existing.Occupation = model.Occupation;

            _context.SaveChanges();

            return RedirectToAction("EditParivar");
        }


        [HttpGet]
        public JsonResult GetOccupations()
        {
            var occupations = _context.Occupations
                .Select(o => new { o.Name, o.EnglishName })
                .ToList();
            return Json(occupations);
        }

        public IActionResult GetGenderStats()
        {
            var maleCount = _context.Members.Count(m => m.Gender != null && m.Gender.Trim().Contains("पुरुष"));
            var femaleCount = _context.Members.Count(m => m.Gender != null && m.Gender.Trim().Contains("स्त्री"));
            var otherCount = _context.Members.Count(m => m.Gender != null && m.Gender.Trim().Contains("अन्य"));

            var total = maleCount + femaleCount + otherCount;

            return Json(new
            {
                MaleCount = maleCount,
                FemaleCount = femaleCount,
                OtherCount = otherCount,
                Total = total
            });
        }


        [HttpGet]
        public IActionResult GetTotalMemberAadhaar()
        {
            // Count members with non-null and non-empty Aadhaar numbers
            int count = _context.Members.Count(m => !string.IsNullOrEmpty(m.Aadhaar));

            return Json(count);
        }



    }


}
