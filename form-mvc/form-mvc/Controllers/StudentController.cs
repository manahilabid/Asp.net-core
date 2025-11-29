using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using form_mvc.Models;

namespace form_mvc.Controllers
{
    public class StudentController : Controller
        // GET: Student
        public ActionResult Index()
        {
        var Student = new students
        {
            Id = 1,
            Name = "sara",
            Age = 23,
            address = "abc"
        };
            return View(student);
        }
    }
}