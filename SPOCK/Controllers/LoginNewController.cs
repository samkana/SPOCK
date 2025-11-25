using SPOCK.Models;
using SPOCK.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPOCK.Controllers
{
    public class LoginNewController : Controller
    {
        // GET: LoginNew
        public ActionResult Index()
        {
            return View("Loginnew1");
        }

        // GET: LoginNew/Details/5
        public string ValidateUser(string id,string Password)
        {
            ColumnsRepo _task = new ColumnsRepo();
            string isvaliduser = _task.ValidateUser(id, Password);

            return isvaliduser;
        }

        // GET: LoginNew/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LoginNew/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: LoginNew/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: LoginNew/Edit/5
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

        // GET: LoginNew/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: LoginNew/Delete/5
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
