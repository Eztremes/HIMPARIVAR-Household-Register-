using System;
using System.ComponentModel.DataAnnotations;

namespace MyApp.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Required")]
        public string UserID { get; set; }

        [Required(ErrorMessage = "Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public int CaptchaNumber1 { get; set; }
        public int CaptchaNumber2 { get; set; }

        [Required(ErrorMessage = "Required")]
        public int? CaptchaAnswer { get; set; }

        public void GenerateCaptcha()
        {
            Random rnd = new Random();
            CaptchaNumber1 = rnd.Next(1, 20);
            CaptchaNumber2 = rnd.Next(1, 20);
        }
    }
}