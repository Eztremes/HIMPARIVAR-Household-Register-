using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System;

public class RegisterController : Controller
{
    private readonly AppDbContext _context;

    public RegisterController(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    // GET: ParivarRegister View
    public IActionResult ParivarRegister()
    {
        var totalParivar = _context.AddParivar.Count(); // Count total records
        ViewBag.TotalParivar = totalParivar;
        return View();
    }
   
    // GET: Get Total Parivar Count via AJAX
    [HttpGet]
    public JsonResult GetTotalParivar()
    {
        var totalParivar = _context.AddParivar.Count();
        return Json(totalParivar);
    }

    // GET: AddParivar Form with Relations and Occupations
    public async Task<IActionResult> AddParivar()
    {
        var relations = await _context.Relations.ToListAsync();
        var occupations = await _context.Occupations.ToListAsync();

        ViewBag.Relations = relations ?? new List<Relation>();
        ViewBag.Occupations = occupations ?? new List<Occupation>();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddParivar(RegisterTable registerTable, IFormFile DocumentPath, IFormFile BonofideDocumentPath)
    {
        if (string.IsNullOrWhiteSpace(registerTable.HeadNameHindi) || BonofideDocumentPath == null || BonofideDocumentPath.Length == 0)
        {
            return Json(new { success = false, message = "Please provide all required fields." });
        }

        try
        {
            // Generate unique ParivarId
            var random = new Random();
            int parivarId;
            do
            {
                parivarId = random.Next(10000000, 99999999);
            } while (_context.RegisterTable.Any(u => u.ParivarId == parivarId));

            registerTable.ParivarId = parivarId;

            // Save Documents
            if (DocumentPath != null && DocumentPath.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await DocumentPath.CopyToAsync(memoryStream);
                registerTable.DocumentPath = memoryStream.ToArray();
            }

            // Save Bonafide Document
            using (var memoryStream = new MemoryStream())
            {
                await BonofideDocumentPath.CopyToAsync(memoryStream);
                registerTable.BonofideDocumentPath = memoryStream.ToArray();
            }

            _context.RegisterTable.Add(registerTable);
            await _context.SaveChangesAsync();

            var member = new Member
            {
                ParivarId = registerTable.ParivarId,
                EnglishName = registerTable.HeadNameEnglish,
                HindiName = registerTable.HeadNameHindi,
                RelatedPersonName = registerTable.GuardianName,
                RelationType = registerTable.GuardianRelation,
                IsHead = "मुखिया",
                Gender = registerTable.Gender,
                LiteracyStatus = registerTable.EducationQualification,
                Occupation = registerTable.Occupation,
                CasteCategory = registerTable.CasteCategory,
                SupportDocumentPath = registerTable.BonofideDocumentPath,
                RegistrationBasis = registerTable.RegistrationBasis,
                RegistrationReference = registerTable.RefrenceNumber,
                Mobile = registerTable.FamilyMobileNumber,
                Aadhaar = registerTable.AadharNumber,
                RationCard = registerTable.RationCardNumber,
                Religion = registerTable.Religion,
                DateOfBirth = registerTable.DateOfBirth
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Internal error: " + ex.Message });
        }
    }

    // View Document for a Specific ParivarId
    public IActionResult ViewDocument(int parivarId)
    {
        var user = _context.RegisterTable.FirstOrDefault(x => x.ParivarId == parivarId);
        if (user == null || user.BonofideDocumentPath == null)
        {
            return NotFound();
        }

        return File(user.BonofideDocumentPath, "application/pdf", enableRangeProcessing: true);
    }

    // GET: Fetch and Display Users (EditParivar)
    public IActionResult ViewUsers()
    {
        List<RegisterTable> users = _context.RegisterTable.ToList(); // Fetch all users
        return View("EditParivar", users); // Pass data to EditParivar.cshtml
    }

    // GET: EditParivar Form
    [HttpGet]
    public IActionResult EditParivar()
    {
        var users = _context.RegisterTable.ToList(); // Fetch all users
        return View(users);
    }

    // GET: Fetch User Details via AJAX for Edit
    [HttpGet]
    public IActionResult GetUserDetails(int parivarId)
    {
        var user = _context.RegisterTable.FirstOrDefault(u => u.ParivarId == parivarId);
        if (user == null)
        {
            return NotFound();
        }

        return Json(new
        {
            parivarId = user.ParivarId,
            familyhead = user.HeadNameHindi,
            mobileNumber = user.MobileNumber,
            houseNumber = user.HouseNumber,
            economicsStatus = user.EconomicsStatus,
            category = user.Category,
            subCategory = user.SubCategory,
            aadharNumber= user.AadharNumber,
            rationCardNumber = user.RationCardNumber,
            comments = user.Comments,
            bonofideDocumentPath = user.BonofideDocumentPath,
            village = user.Village,
            address = user.Address
        });
    }





    // POST: Update User Details (via EditParivar)
    [HttpPost]
    public async Task<IActionResult> UpdateUserDetails([FromForm] RegisterTable model, IFormFile BonofideDocumentPath)
    {
        if (model == null || model.ParivarId == 0)
        {
            return Json(new { success = false, message = "Invalid request data." });
        }

        var user = await _context.RegisterTable.FirstOrDefaultAsync(u => u.ParivarId == model.ParivarId);
        if (user == null)
        {
            return Json(new { success = false, message = "User not found." });
        }

        // Update RegisterTable
        user.HeadNameHindi = model.HeadNameHindi;
        user.FamilyMobileNumber = model.FamilyMobileNumber;
        user.HouseNumber = model.HouseNumber;
        user.Category = model.Category;
        user.SubCategory = model.SubCategory;
        user.RationCardNumber = model.RationCardNumber;
        user.AadharNumber = model.AadharNumber;
        user.Address = model.Address;
        user.Comments = model.Comments;

        user.Village = model.Village;

        if (BonofideDocumentPath != null && BonofideDocumentPath.Length > 0)
        {
            using var memoryStream = new MemoryStream();
            await BonofideDocumentPath.CopyToAsync(memoryStream);
            user.BonofideDocumentPath = memoryStream.ToArray();
        }

        if (model.EconomicsStatus == "BPL")
        {
            if (string.IsNullOrWhiteSpace(model.BPLNumber) || model.BPLSameekshaYear == null)
            {
                return Json(new { success = false, message = "बीपीएल चुना गया है, कृपया बीपीएल संख्या और समीक्षा वर्ष भरें।" });
            }
        }
        if (model.EconomicsStatus == "APL")
        {
            model.BPLNumber = null;
            model.BPLSameekshaYear = null;
        }

        user.EconomicsStatus = model.EconomicsStatus;
        user.BPLNumber = model.BPLNumber;
        user.BPLSameekshaYear = model.BPLSameekshaYear;

        // ✅ Update the head of the family in MemberRegister
        var headMember = await _context.Members
            .FirstOrDefaultAsync(m => m.ParivarId == model.ParivarId && m.IsHead == "मुखिया");

        if (headMember != null)
        {
            headMember.HindiName = model.HeadNameHindi;
            headMember.Aadhaar = model.AadharNumber;

        }

        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "परिवार का विवरण सफलतापूर्वक अपडेट कर दिया गया है।" });
    }



    public IActionResult HeadAndMembers()
    {
        var heads = _context.Members
            .Where(m => m.IsHead == "मुखिया")
            .Select(m => new SelectListItem
            {
                Value = m.ParivarId.ToString(),
                Text = m.HindiName + " (ID: " + m.ParivarId + ")"
            }).ToList();

        ViewBag.HeadList = heads;
        return View();
    }

    [HttpGet]
    public JsonResult GetMembersByParivarId(int parivarId)
    {
        var members = _context.Members
            .Where(m => m.ParivarId == parivarId)
            .Select(m => new
            {
                m.MemberId,  // Add MemberId here
                m.EnglishName,
                m.HindiName,
                m.RelationType,
                m.RelatedPersonName,
                m.Gender,
                m.Religion,
                m.LiteracyStatus,
                m.SupportDocumentPath,
                m.Aadhaar
            }).ToList();

        return Json(members);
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


 



}
