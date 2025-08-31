using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using MyApp.Models;

namespace MyApp.Controllers
{
    public class AccountController : Controller
    {
       
        [HttpGet]
        public IActionResult Login()
        {
            int num1 = new Random().Next(1, 10);
            int num2 = new Random().Next(1, 10);

            HttpContext.Session.SetInt32("CaptchaNumber1", num1);
            HttpContext.Session.SetInt32("CaptchaNumber2", num2);

            ViewBag.CaptchaQuestion = $"{num1} + {num2} =";
            return View();
        }


        [HttpPost]
        public IActionResult Login(Login model)
        {
            if (ModelState.IsValid)
            {
                // Retrieve CAPTCHA from session
                int? captcha1 = HttpContext.Session.GetInt32("CaptchaNumber1");
                int? captcha2 = HttpContext.Session.GetInt32("CaptchaNumber2");

                int expectedCaptchaResult = (captcha1 ?? 0) + (captcha2 ?? 0);
                if (model.CaptchaAnswer != expectedCaptchaResult)
                {
                    ModelState.AddModelError("CaptchaAnswer", "Incorrect Captcha Answer");
                    return View(model);
                }

                if (model.UserID == "Test_User" && model.Password == "UserTest@123")
                {
                    return RedirectToAction("Dashboard", "Home");
                }
                ModelState.AddModelError("", "Invalid UserID or Password");
            }
            return View(model);
        }
    }
}