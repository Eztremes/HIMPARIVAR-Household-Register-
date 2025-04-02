
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;

public class RegisterController : Controller
{
    private readonly AppDbContext _context;

    public RegisterController(AppDbContext context)
    {
       
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    

    public IActionResult ParivarRegister()
    {
        var totalParivar = _context.AddParivar.Count(); // Count total records
        ViewBag.TotalParivar = totalParivar;
        return View();
    }

    [HttpGet]
    public JsonResult GetTotalParivar()
    {
        var totalParivar = _context.AddParivar.Count();
        return Json(totalParivar);
    }


    public async Task<IActionResult> AddParivar()
    {
        // Fetch relations from the database
        var relations = await _context.Relations.ToListAsync();
        var occupations = await _context.Occupations.ToListAsync();
        if (relations == null)
        {
            // Log error or handle appropriately
            ViewBag.Relations = new List<Relation>();
            ViewBag.Occupations = new List<Occupation>();

        }
        else
        {
            ViewBag.Relations = relations;
            ViewBag.Occupations = occupations;
        }
        return View();


    }



    [HttpPost]
    public IActionResult AddParivar(RegisterTable registerTable)
    {
        if (ModelState.IsValid)
        {
            _context.RegisterTable.Add(registerTable);
            _context.SaveChanges();
            ViewBag.SucessMessage = "Data Entered Sucessfully";
            return View();
        }
        return View(registerTable);
    }

    // ✅ Fetch users and pass to EditParivar.cshtml
    public IActionResult ViewUsers()
    {
        List<RegisterTable> users = _context.RegisterTable.ToList(); // Fetch all users
        return View("EditParivar", users); // Pass data to EditParivar.cshtml
    }

    // ✅ Ensure EditParivar action passes users to the view
    public IActionResult EditParivar()
    {
        var users = _context.RegisterTable.ToList(); // Fetch all users
        return View(users);
    }
    [HttpPost]
    public async Task<IActionResult> Register(RegisterTable model,
                                              IFormFile DocumentPath)
    {
        if (DocumentPath != null && DocumentPath.Length > 0)
        {
            // Define the upload folder path
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            // Ensure the directory exists
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            // Generate a unique filename
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(DocumentPath.FileName);
            string filePath = Path.Combine(uploadFolder, fileName);

            // Save file to server
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await DocumentPath.CopyToAsync(stream);
            }

            // Store the file path in the database
            model.DocumentPath = "/uploads/" + fileName; // Store relative path

            _context.RegisterTable.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("registertable"); // Redirect after saving
        }

        ModelState.AddModelError("", "File upload failed");
        return View(model);
    }
    public IActionResult DownloadFile(int id)
    {
        var Addparivar = _context.RegisterTable.Find(id);
        if (Addparivar == null || Addparivar.DocumentPath == null)
        {
            return NotFound();
        }

        return File(Addparivar.DocumentPath, "application/pdf", "BonafideDocument.pdf");
    }


    [HttpGet]
    public IActionResult GetUserDetails(int id)
    {
        var user = _context.RegisterTable.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        return Json(new


        {
            id = user.Id,
            familyhead = user.HeadNameEnglish,
            mobileNumber = user.MobileNumber,
            houseNumber = user.HouseNumber,
            economicsStatus = user.EconomicsStatus,
            category = user.Category,
            subCategory = user.SubCategory,
            rationCardNumber = user.RationCardNumber,
            comments = user.Comments,
            documentPath = user.DocumentPath,
            village = user.Village,
            address = user.Address


        });



    }

    [HttpPost]
    public IActionResult UpdateUserDetails([FromForm] RegisterTable model)
    {
        if (model == null || model.Id == 0)
        {
            return Json(new { success = false, message = $"Invalid user data. Received Id: {model?.Id}" });
        }

        var user = _context.RegisterTable.FirstOrDefault(u => u.Id == model.Id);
        if (user == null)
        {
            return Json(new { success = false, message = $"User not found. Id: {model.Id}" });
        }
        user.HeadNameEnglish = model.HeadNameEnglish;
        user.MobileNumber = model.MobileNumber;
        user.HouseNumber = model.HouseNumber;
        user.EconomicsStatus = model.EconomicsStatus;
        user.Category = model.Category;
        user.SubCategory = model.SubCategory;
        user.RationCardNumber = model.RationCardNumber;
        user.Comments = model.Comments;
        user.DocumentPath = model.DocumentPath;
        user.Village = model.Village;
        user.Address= model.Address;

        _context.SaveChanges();

        return Json(new { success = true, message = "परिवार के लिए विवरण अद्यतन कर दिया गया है|" });
    }

}