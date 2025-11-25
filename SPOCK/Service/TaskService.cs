using SPOCK.Interface;
using SPOCK.Models;
using SPOCK.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace SPOCK.Service
{
    public class TaskService:ItaskService
    {
        private readonly ItaskRepository _taskrepo;

        public TaskService(ItaskRepository Taskrepo)
        {
            _taskrepo = Taskrepo;
        }
      
        public List<Columns> GetColumns()
        {
           return _taskrepo.GetColumns();
        }
        public List<Columns> GetColumnsForSearchBy()
        {
           
            var lstcolumns = _taskrepo.GetColumnsForSearchBy();

            // Convert to SelectList for the dropdown
            return lstcolumns;


        }
        public List<ServiceArea> GetColumnsForServiceArea()
        {
           
            var lstcolumns = _taskrepo.GetColumnsForServiceArea();

            // Convert to SelectList for the dropdown
            return lstcolumns;


        }
        public List<ContractAction> GetContractActionSearchResults()
        {
            var contractactionsearchresults = _taskrepo.GetContractActionSearchResults();

            // Convert to SelectList for the dropdown
            return contractactionsearchresults;
        }
        public DataTable GetContractActionSearchResultsnew(Pagination pagination)
        {
            var contractactionsearchresultsnew = _taskrepo.GetContractActionSearchResultsnew(pagination);

            // Convert to SelectList for the dropdown
            return contractactionsearchresultsnew;
        }
       public DataTable GetContractActionSearchResultsonload()
        {
            return _taskrepo.GetContractActionSearchResultsonload();
        }
       public DataTable GetViewDtails(string ViewName)
        {
            return _taskrepo.GetViewDtails(ViewName);
        }
       public List<SearchParams> GetlistSearchParams(string ViewName)
        {
            return _taskrepo.GetlistSearchParams(ViewName);
        }
       public DataTable GetSearchParams(string ViewName)
        {
            return _taskrepo.GetSearchParams(ViewName);
        }
       public DataTable GetViewNamesbyUserid(string userid)
        {
            return _taskrepo.GetViewNamesbyUserid(userid);
        }
       public string ValidateUser(string Userid, string password)
        {
            return _taskrepo.ValidateUser(Userid, password);
        }
       public string SaveViewScript(string[] SearchIn, string[] SearchBy, string[] SearchValue, string ViewName, string UserId)
        {
            return _taskrepo.SaveViewScript(SearchIn, SearchBy, SearchValue, ViewName, UserId);
        }
       public int PostContractAction(ContractAction objContractAction)
        {
            return _taskrepo.PostContractAction(objContractAction);
        }
       public int PostFunding(Funding objFunding)
        {
            return _taskrepo.PostFunding(objFunding);
        }
        public DataTable GetCreateActionbytaskid(string TaskID)
        {
            return _taskrepo.GetCreateActionbytaskid(TaskID);
        }
       public List<ContractAction> GetCreateActionbytaskidnew(string TaskID)
        {
            return _taskrepo.GetCreateActionbytaskidnew(TaskID);
        }
       public List<Funding> Getfunding(string TaskID)
        {
            return _taskrepo.Getfunding(TaskID);
        }
       public List<DocNotes> GetNotes(string TaskID)
        {
            return _taskrepo.GetNotes(TaskID);
        }
       public int PostDocNotes(DocNotes objDocNotes)
        {
            return _taskrepo.PostDocNotes(objDocNotes);
        }
      public  int SubmittoReviewer(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename)
        {
            return _taskrepo.SubmittoReviewer(isdraft, submittedRoleid, submittedRoleName, TaskID, assignedtoRoleid, assignedtoRolename);
        }
        public int SubmittoASC(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename)
        {
            return _taskrepo.SubmittoASC(isdraft, submittedRoleid, submittedRoleName, TaskID, assignedtoRoleid, assignedtoRolename);
        }
       public Users GetUsers(string UserName)
        {
            return _taskrepo.GetUsers(UserName);
        }
       public Users GetUsersByRole(int roleid)
        {
            return _taskrepo.GetUsersByRole(roleid);
        }
       public ContractAction GetTaskDetailsBytaskid(string Taskid)
        {
            return _taskrepo.GetTaskDetailsBytaskid(Taskid);
        }
    }
}