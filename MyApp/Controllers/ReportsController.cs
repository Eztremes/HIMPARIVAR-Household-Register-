using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Controllers
{
    public class ReportsController : Controller

    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public IActionResult BPLReports()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetVillages()
        {
            var villages = _context.RegisterTable
                .Select(r => r.Village)
                .Distinct()
                .ToList();

            return Json(villages);
        }

        [HttpGet]
        public IActionResult GetBPLParivarsByVillage(string village)
        {
            var bplParivars = _context.RegisterTable
                .Where(r => r.Village == village && r.EconomicsStatus == "BPL")
                .Select(r => new
                {
                    r.ParivarId,
                    r.HeadNameHindi,
                    r.Village,
                    r.EconomicsStatus,
                    r.BPLNumber
                })
                .ToList();

            return Json(bplParivars);
        }



        public IActionResult ParivarReport()
        {
            return View(); // ParivarByVillage.cshtml
        }
        [HttpGet]
        public JsonResult GetParivarsByVillage(string village)
        {
            var parivars = _context.RegisterTable
                .Where(r => r.Village == village)
                .Select(r => new
                {
                    r.ParivarId,
                    r.HeadNameHindi,
                    r.Village,
                    r.EconomicsStatus,
                    r.Category,
                    r.Address,
                    r.MobileNumber
                })
                .ToList();

            return Json(parivars);
        }
        public IActionResult Goshwara()
        {
            return View(); // ParivarByVillage.cshtml
        }
        [HttpGet]
        public JsonResult GetVillageCasteGenderReport(string village)
        {
            var data = (from member in _context.Members
                        join register in _context.RegisterTable
                            on member.ParivarId equals register.ParivarId
                        where register.Village == village
                        group member by new { member.CasteCategory, member.Gender } into g
                        select new
                        {
                            Cast = g.Key.CasteCategory,
                            Gender = g.Key.Gender,
                            Count = g.Count()
                        }).ToList();

            var result = new
            {
                Village = village,
                सामान्य_पुरुष = data.FirstOrDefault(x => x.Cast == "सामान्य" && x.Gender == "पुरुष")?.Count ?? 0,
                सामान्य_स्त्री = data.FirstOrDefault(x => x.Cast == "सामान्य" && x.Gender == "स्त्री")?.Count ?? 0,
                अनुसूचित_जाति_पुरुष = data.FirstOrDefault(x => x.Cast == "अनुसूचित जाति" && x.Gender == "पुरुष")?.Count ?? 0,
                अनुसूचित_जाति_स्त्री = data.FirstOrDefault(x => x.Cast == "अनुसूचित जाति" && x.Gender == "स्त्री")?.Count ?? 0,
                अनुसूचित_जन_जाति_पुरुष = data.FirstOrDefault(x => x.Cast == "अनुसूचित जन जाति" && x.Gender == "पुरुष")?.Count ?? 0,
                अनुसूचित_जन_जाति_स्त्री = data.FirstOrDefault(x => x.Cast == "अनुसूचित जन जाति" && x.Gender == "स्त्री")?.Count ?? 0,
                अल्पसंख्यक_पुरुष = data.FirstOrDefault(x => x.Cast == "अल्पसंख्यक" && x.Gender == "पुरुष")?.Count ?? 0,
                अल्पसंख्यक_स्त्री = data.FirstOrDefault(x => x.Cast == "अल्पसंख्यक" && x.Gender == "स्त्री")?.Count ?? 0,
                अन्य_पिछड़ा_वर्ग_पुरुष = data.FirstOrDefault(x => x.Cast == "अन्य पिछड़ा वर्ग" && x.Gender == "पुरुष")?.Count ?? 0,
                अन्य_पिछड़ा_वर्ग_स्त्री = data.FirstOrDefault(x => x.Cast == "अन्य पिछड़ा वर्ग" && x.Gender == "स्त्री")?.Count ?? 0
            };

            return Json(result);
        }

       
    public IActionResult SearchParivarMember()
        {
            return View();
        }

        // GET: /Reports/GetMemberById?memberId=1
        [HttpGet]
        public IActionResult GetMemberById(string memberId)
        {
            if (!int.TryParse(memberId, out int id))
                return Json(new { success = false, message = "Invalid Member ID." });

            var member = _context.Members
                .Where(m => m.MemberId == id)
                .Select(m => new
                {
                    memberId = m.MemberId,
                    hindiName = m.HindiName,
                    englishName = m.EnglishName,
                    gender = m.Gender,
                    mobile = m.Mobile,
                    parivarId = m.ParivarId
                })
                .FirstOrDefault();

            if (member == null)
            {
                return Json(new { success = false, message = "कोई सदस्य नहीं मिला।" });
            }

            return Json(new { success = true, data = member });
        }


        public IActionResult CattleReport()
        {
            return View();
        }


    }
}

