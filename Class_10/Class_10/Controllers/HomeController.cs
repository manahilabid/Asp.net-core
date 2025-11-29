using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Class_10.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;

namespace Class_10.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add("soniabeauty64@gmail.com");
                mail.To.Add("soniaabid806@gmail.com");
                mail.From = new MailAddress("soniabeauty64@gmail.com");
                mail.Subject = "asp.net core mailing";
                mail.Body = "<h1>hello world</h1>";
                mail.IsBodyHtml = true;
                mail.ReplyTo = new MailAddress("soniaabid806@gmail.com");

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl =true;
                smtp.Credentials = new NetworkCredential("soniabeauty64@gmail.com", 
                 "rexn gyed rocn akbk");
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                ViewBag.error = ex.Message;
            }
            return View("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
