using Newtonsoft.Json;
using SPOCK.Interface;
using SPOCK.Models;
using SPOCK.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SPOCK.Controllers
{
    public class HomeController : Controller
    {
        private readonly ItaskService _task;

        public HomeController(ItaskService Task)
        {
            _task = Task;
        }
        public ActionResult Index()
        {

            return View();
        }
        public JsonResult GetColumnsForSearchIN()
        {
            
            List<Columns> lstcolumns = _task.GetColumns();

            // Convert to SelectList for the dropdown
            return Json(lstcolumns, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetColumnsForSearchBy()
        {
           
            var lstcolumns = _task.GetColumnsForSearchBy();

            // Convert to SelectList for the dropdown
            return Json(lstcolumns, JsonRequestBehavior.AllowGet);


        }
        public JsonResult GetColumnsForServiceArea()
        {
            
            var lstcolumns = _task.GetColumnsForServiceArea();

            // Convert to SelectList for the dropdown
            return Json(lstcolumns, JsonRequestBehavior.AllowGet);


        }
        public JsonResult GetContractActionSearchResults()
        {
           
            var lstContractaction = _task.GetContractActionSearchResults();

            // Convert to SelectList for the dropdown
            return Json(lstContractaction, JsonRequestBehavior.AllowGet);


        }

        public JsonResult GetContractActionSearchResultsnew(Pagination pagination, String SearchIn)
        {
           
            DataTable dt = _task.GetContractActionSearchResultsnew(pagination);
            DTResponse DTResponse = new DTResponse();
            if (dt.Rows.Count > 0)
            {
                DTResponse.recordsTotal = dt.Rows.Count;
                DTResponse.recordsFiltered = Convert.ToInt32(dt.Rows[0][0]);
                DTResponse.data = JsonConvert.SerializeObject(dt);
            }

            // Convert to SelectList for the dropdown
            return Json(DTResponse, JsonRequestBehavior.AllowGet);


        }
        public JsonResult GetContractsData()
        {
            var allData = _task.GetContractActionSearchResults();
            // Example dummy data – replace with your real database fetch
        //    var allData = new List<ContractAction>()
        //{
        //    new ContractAction { Id = 1, ServiceArea = "IT", ContractNumber = "CN001", ContractType = "TypeA", SupplierID="S001", SupplierName="SupplierOne", SupplierEmail="one@supplier.com", SupplierAddress="Addr1" },
        //    new ContractAction { Id = 2, ServiceArea = "HR", ContractNumber = "CN002", ContractType = "TypeB", SupplierID="S002", SupplierName="SupplierTwo", SupplierEmail="two@supplier.com", SupplierAddress="Addr2" },
        //    new ContractAction { Id = 3, ServiceArea = "Finance", ContractNumber = "CN003", ContractType = "TypeC", SupplierID="S003", SupplierName="SupplierThree", SupplierEmail="three@supplier.com", SupplierAddress="Addr3" },
        //    // … add more as needed
        //};

            // Read DataTables parameters
            var draw = Request.Form["draw"];
            var start = Convert.ToInt32(Request.Form["start"]);
            var length = Convert.ToInt32(Request.Form["length"]);

            // Read per‑column search values
            string search0 = Request.Form["columns[0][search][value]"];
            string search1 = Request.Form["columns[1][search][value]"];
            string search2 = Request.Form["columns[2][search][value]"];
            string search3 = Request.Form["columns[3][search][value]"];
            string search4 = Request.Form["columns[4][search][value]"];
            string search5 = Request.Form["columns[5][search][value]"];
            string search6 = Request.Form["columns[6][search][value]"];
            string search7 = Request.Form["columns[7][search][value]"];

            var filtered = allData.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search0))
                filtered = filtered.Where(x => x.id.ToString().Contains(search0.Trim()));
            if (!string.IsNullOrWhiteSpace(search1))
                filtered = filtered.Where(x => x.ServiceArea.Contains(search1.Trim()));
            if (!string.IsNullOrWhiteSpace(search2))
                filtered = filtered.Where(x => x.ContractNumber.Contains(search2.Trim()));
            if (!string.IsNullOrWhiteSpace(search3))
                filtered = filtered.Where(x => x.ContractType.Contains(search3.Trim()));
            if (!string.IsNullOrWhiteSpace(search4))
                filtered = filtered.Where(x => x.SupplierID.Contains(search4.Trim()));
            if (!string.IsNullOrWhiteSpace(search5))
                filtered = filtered.Where(x => x.SupplierName.Contains(search5.Trim()));
            if (!string.IsNullOrWhiteSpace(search6))
                filtered = filtered.Where(x => x.SupplierEmail.Contains(search6.Trim()));
            if (!string.IsNullOrWhiteSpace(search7))
                filtered = filtered.Where(x => x.SupplierAddress.Contains(search7.Trim()));

            int recordsTotal = allData.Count;
            int recordsFiltered = filtered.Count();

            var dataPage = filtered.Skip(start).Take(length).ToList();

            return Json(new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = dataPage
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetContractActionSearchResultsnewonload()
        {
            
            DataTable dt = _task.GetContractActionSearchResultsonload();
            DTResponse DTResponse = new DTResponse();
            DTResponse.recordsTotal = dt.Rows.Count;
            DTResponse.recordsFiltered = Convert.ToInt32(dt.Rows[0][0]);
            DTResponse.data = JsonConvert.SerializeObject(dt);
            // Convert to SelectList for the dropdown
            return Json(DTResponse, JsonRequestBehavior.AllowGet);


        }
        public JsonResult GetVideDatils(Pagination pagination)
        {
            
            DataTable dt = _task.GetViewDtails(pagination.data.ViewName);
            DTResponse DTResponse = new DTResponse();
            DTResponse.recordsTotal = dt.Rows.Count;
            if (dt.Rows.Count > 0)
            {
                DTResponse.recordsFiltered = Convert.ToInt32(dt.Rows[0][0]);
                DTResponse.data = JsonConvert.SerializeObject(dt);
            }
            // Convert to SelectList for the dropdown
            return Json(DTResponse, JsonRequestBehavior.AllowGet);


        }
        public JsonResult GetSearchPrams(string ViewName)
        {
            
            List<SearchParams> lstsearchparams = _task.GetlistSearchParams(ViewName);

            // Convert to SelectList for the dropdown
            return Json(lstsearchparams, JsonRequestBehavior.AllowGet);
        }
        //public JsonResult GetSearchPrams(string ViewName)
        //{
        //    ColumnsRepo _task = new ColumnsRepo();
        //    DataTable dt = _task.GetSearchParams(ViewName);
        //    DTResponse DTResponse = new DTResponse();
        //    DTResponse.recordsTotal = dt.Rows.Count;
        //    DTResponse.recordsFiltered = Convert.ToInt32(dt.Rows[0][0]);
        //    DTResponse.data = JsonConvert.SerializeObject(dt);
        //    // Convert to SelectList for the dropdown
        //    return Json(dt, JsonRequestBehavior.AllowGet);


        //}
        public JsonResult GetViewNamesbyUserid(string userid)
        {
            DTResponse DTResponse = new DTResponse();
            
            DataTable dt = _task.GetViewNamesbyUserid(userid);
            // DTResponse.recordsTotal = dt.Rows.Count;
            // DTResponse.recordsFiltered = Convert.ToInt32(dt.Rows[0][0]);
            DTResponse.data = JsonConvert.SerializeObject(dt);
            // Convert to SelectList for the dropdown
            return Json(DTResponse, JsonRequestBehavior.AllowGet);


        }

        public string SaveViewScript(string[] SearchIn, string[] SearchBy, string[] SearchValue, string ViewName, string UserId)
        {
            
            string res = _task.SaveViewScript(SearchIn, SearchBy, SearchValue, ViewName, UserId);
            return res;
        }

        public ActionResult CreateTask()
        {

            return View();
        }


        public int PostContractAction(string servicearea,
            string ContractNumber,
            string ContractType,
            string BriefDescription,
            string ExtendedDescription,
            string RequestExecutionTimeStamp,
            string SupplierID,
            string UserID,
            string ViewName,
            string SupplierName,
            string SupplierEmail,
            string SupplierAddress,
            string isDraft,
            string TaskID,
            string SupplierFaxNumber,
            string ContactTitle,
            string ContactPerson,
            string ContactPhoneNumber,
            string ContractActionRequest,
            string NewContractRequest,
            string SolistationRequest,
            string SolicitationDraftAttached,
            string PriceAnalasysAttached,
            string GrantDocumentAttached,
            string Scoringguidelinesattached,
            string SolicitationDraft,
            string PriceAnalasys,
            string GrantDocument,
            string Scoringguidelines
            )
        {
            ContractAction objContractAction = new ContractAction();
            objContractAction.ServiceArea = servicearea;
            objContractAction.ContractNumber = ContractNumber;
            objContractAction.ContractType = ContractType;
            objContractAction.BriefDescription = BriefDescription;
            objContractAction.ExtendedDescription = ExtendedDescription;
            objContractAction.RequestExecutionTimeStamp = RequestExecutionTimeStamp;
            objContractAction.SupplierID = SupplierID;
            objContractAction.UserID = UserID;
            objContractAction.SupplierName = SupplierName;
            objContractAction.SupplierEmail = SupplierEmail;
            objContractAction.SupplierAddress = SupplierAddress;
            objContractAction.isDraft = "yes";
            objContractAction.TaskID = TaskID;
            objContractAction.SupplierFaxNumber = SupplierFaxNumber;
            objContractAction.ContactTitle = ContactTitle;
            objContractAction.ContactPerson = ContactPerson;
            objContractAction.ContactPhoneNumber = ContactPhoneNumber;
            objContractAction.ContractActionRequest = ContractActionRequest;
            objContractAction.NewContractRequest = NewContractRequest;
            objContractAction.SolistationRequest = SolistationRequest;
            objContractAction.SolicitationDraftAttached = SolicitationDraftAttached;
            objContractAction.PriceAnalasysAttached = PriceAnalasysAttached;
            objContractAction.GrantDocumentAttached = GrantDocumentAttached;
            objContractAction.Scoringguidelinesattached = Scoringguidelinesattached;
            objContractAction.SolicitationDraft = SolicitationDraft;
            objContractAction.PriceAnalasys = PriceAnalasys;
            objContractAction.GrantDocument = GrantDocument;
            objContractAction.Scoringguidelines = Scoringguidelines;

            
            int res =_task .PostContractAction(objContractAction);

            return res;
        }
        public int PostFunding(string Action, string Fund, string CostCenter, string Expenditure,
            string Projects, string Task, string SubTask, string Award, string Organization, string
            FiscalYear, string Amount, string TaskID)
        {
            Funding objFunding = new Funding();
            objFunding.Action = Action;
            objFunding.Fund = Fund;
            objFunding.CostCenter = CostCenter;
            objFunding.Expenditure = Expenditure;
            objFunding.Projects = Projects;
            objFunding.Task = Task;
            objFunding.SubTask = SubTask;
            objFunding.Award = Award;
            objFunding.Organization = Organization;
            objFunding.FiscalYear = FiscalYear;
            objFunding.Amount = Amount;
            objFunding.TaskID = TaskID;
           
            int res = _task.PostFunding(objFunding);

            return res;
        }

        public int PostDocNotes(string ContractMonitor, string Attachments, string Comments, string TaskID,
            string CreatedTimestamp, string UpdatedTimestamp, string CreatedBy, string UpdatedBy, string status, string Action)
        {
            DocNotes objDocNotes = new DocNotes();
            objDocNotes.ContractMonitor = ContractMonitor;
            objDocNotes.Attachments = Attachments;
            objDocNotes.Comments = Comments;
            objDocNotes.TaskID = TaskID;
            objDocNotes.CreatedTimestamp = DateTime.Now.ToString();
            objDocNotes.UpdatedTimestamp = DateTime.Now.ToString();
            objDocNotes.CreatedBy = CreatedBy;
            objDocNotes.UpdatedBy = UpdatedBy;
            objDocNotes.status = status;
            objDocNotes.Action = "1";
           
            int res = _task.PostDocNotes(objDocNotes);

            return res;
        }
        private string RenderPartialViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }
        public JsonResult GetTaskDetails(string TASKID)
        {
            //string taskid= Request.QueryString["taskid"].ToString();
            
            List<ContractAction> lst = _task.GetCreateActionbytaskidnew(TASKID);
            return Json(lst, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetDocNotes(string TASKID)
        {
            //string taskid= Request.QueryString["taskid"].ToString();
            
            List<DocNotes> lst = _task.GetNotes(TASKID);
            return Json(lst, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetFundingDetails(string TASKID)
        {
            //string taskid= Request.QueryString["taskid"].ToString();
           
            List<Funding> lst = _task.Getfunding(TASKID);
            return Json(lst, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetUsersbyusername(string username)
        {
            //string taskid= Request.QueryString["taskid"].ToString();
            
            Users lstUsersbyroleid = _task.GetUsers(username);
            return Json(lstUsersbyroleid, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase imageFile)
        {
            if (imageFile != null && imageFile.ContentLength > 0)
            {
                // Define the folder path
                string folderPath = Server.MapPath("~/UploadedFiles");

                // Create the folder if it doesn't exist
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Save the file
                string filePath = Path.Combine(folderPath, Path.GetFileName(imageFile.FileName));
                imageFile.SaveAs(filePath);

                return Json(new { success = true, message = "Image uploaded successfully!" });
            }

            return Json(new { success = false, message = "No file uploaded." });
        }

        public int SubmittoReviewer(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename, string username)
        {
            
            int res = _task.SubmittoReviewer(isdraft, submittedRoleid, submittedRoleName, TaskID, assignedtoRoleid, assignedtoRolename);
            Users lstUsersbyusername = _task.GetUsers(username);
            Users lstUsersbyroleid = _task.GetUsersByRole(1);
            ContractAction objcontractAction = _task.GetTaskDetailsBytaskid(TaskID);
            SendEmail(lstUsersbyusername, lstUsersbyroleid, objcontractAction);
            return res;
        }
        public int SubmittoASC(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename, string username)
        {
            
            int res = _task.SubmittoASC(isdraft, submittedRoleid, submittedRoleName, TaskID, assignedtoRoleid, assignedtoRolename);
            Users lstUsersbyusername = _task.GetUsers(username);
            Users lstUsersbyroleid = _task.GetUsersByRole(2);
            ContractAction objcontractAction = _task.GetTaskDetailsBytaskid(TaskID);
            SendEmail(lstUsersbyusername, lstUsersbyroleid, objcontractAction);
            return res;
        }
        public ActionResult Approvals()
        {

            return View();
        }

        public JsonResult GetRequests()
        {
            var requests = new List<object>
        {
            new { Id = 1, Title = "Leave Request", Description = "Annual leave for 5 days" },
            new { Id = 2, Title = "Budget Approval", Description = "Budget request for project X" }
        };
            return Json(requests, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult UpdateStatus(int id, string actionType, string comments)
        {
            // Update DB here
            return Json(new { success = true });
        }



        public void SendEmail(Users lstUsers, Users lstusersbyroleid, ContractAction objContractaction)
        {
            var mail = new MailMessage();
            mail.From = new MailAddress(lstUsers.UserName, "myapp");
            mail.To.Add(lstusersbyroleid.UserName);
            mail.Subject = "submitted for Review Task No: " + objContractaction.id;
            mail.Body = $@"
                <p>Dear {lstusersbyroleid.fname},</p>
                <p>The task <b>#{objContractaction.id}</b> Service Area 
                <b>{objContractaction.ServiceArea}</b> has been submitted for your review.</p>

                <p>Please review it before <strong>{DateTime.Now}</strong> 
                or it will be auto-approved.</p>
               <p>Click<a href='http://localhost:49387/Home/CreateTask/?key1={objContractaction.TaskID}'> here </a> to review</p>
                <p>Submitted by: {lstUsers.fname}</p>
                <p>Regards,<br><strong>MyApp Team</strong></p>
            ";//"Dear user task submitted for your review. Please review and within the sheduled time othewise it will auto approve.";
            mail.IsBodyHtml = true;
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("srini.08it1243@gmail.com", "oayc rwjz hunk lkou"); // your 16-char App Password
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtp.Send(mail);
            }
        }



    }
}