using SPOCK.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPOCK.Controllers
{
    public class CreateTaskController : Controller
    {
        // GET: CreateTask
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetTaskDetails(string TaskID)
        {
            string taskid = Request.QueryString["taskid"].ToString();
            ColumnsRepo _task = new ColumnsRepo();
            var lstcolumns = _task.GetCreateActionbytaskid(TaskID);
           // string renderedView = RenderPartialViewToString("CreateTask", lstcolumns);
            // return Json(new { success = true, html = renderedView }, JsonRequestBehavior.AllowGet);
            // Convert to SelectList for the dropdown
            //return View("teask");// Json(lstcolumns, JsonRequestBehavior.AllowGet));
            return RedirectToAction("Index");

        }
    }
}