using SPOCK.Models;
using SPOCK.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SPOCK.Controllers
{
    public class MasterController : Controller
    {
        // GET: Master
        public ActionResult Index()
        {
            ColumnsRepo _task = new ColumnsRepo();
            List<Columns> lstcolumns = _task.GetColumns();

            // Convert to SelectList for the dropdown
            ViewBag.Columns = new SelectList(lstcolumns, "ColumnID", "ColumnName");

            return View();
        }

        public ActionResult GetColumnsForSearchBy()
        {
            ColumnsRepo _task = new ColumnsRepo();
            List<Columns> lstcolumns = _task.GetColumnsForSearchBy();

            // Convert to SelectList for the dropdown
            ViewBag.ColumnsSearchBY = new SelectList(lstcolumns, "ColumnID", "ColumnName");

            return View();
        }
    }
}