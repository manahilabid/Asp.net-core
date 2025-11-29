using crud.Controllers;
using crud.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace crud.Controllers
{
    
    public class StudentController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["condb"].ConnectionString;
        // GET: Student
        public ActionResult Index()
        {
            List<student> students = new List<student>();
            SqlConnection con = new SqlConnection(cs);
            string query = "Select * from students";
            SqlCommand queryrun = new SqlCommand(query, con);
            con.Open();
            var fetch = queryrun.ExecuteReader();

            while (fetch.Read())
            {

                students.Add(new student
                {
                    Id = Convert.ToInt32(fetch["Id"]),
                    Name = fetch["Name"].ToString(),
                    Age = Convert.ToInt32(fetch["Age"]),
                    stdAddress = fetch["Stdaddresss"].ToString()
                });
            }

            return View(students);
        }


        // GET: Student/Create
        public ActionResult Create()
        {
            student std = null;
            using(SqlConnection con = new SqlConnection(cs))
            {
                string qurey = "Se " +
                    "           "
            }
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        public ActionResult Create(student std)
        {
            try
            {
                SqlConnection con = new SqlConnection(cs);
                string query = "INSERT into students (Name , Age , Stdaddresss )" +
                "values (@Name , @Age , @Address)";

                SqlCommand queryrun = new SqlCommand(query, con);
                con.Open();
                queryrun.Parameters.AddWithValue("@Name", std.Name);
                queryrun.Parameters.AddWithValue("@Age", std.Age);
                queryrun.Parameters.AddWithValue("@Address", std.stdAddress);

                queryrun.ExecuteNonQuery();
                return RedirectToAction("Index");
            }
            catch (SqlException er)
            {
                ViewBag.error = er.Message;
                return View();
            }
        }

        // GET: Student/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Student/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Student/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Student/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
