using SPOCK.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPOCK.Interface
{
    public interface ItaskRepository
    {
         List<Columns> GetColumns();
        List<Columns> GetColumnsForSearchBy();
        List<ServiceArea> GetColumnsForServiceArea();
        List<ContractAction> GetContractActionSearchResults();
        DataTable GetContractActionSearchResultsnew(Pagination pagination);
        DataTable GetContractActionSearchResultsonload();
        DataTable GetViewDtails(string ViewName);
        List<SearchParams> GetlistSearchParams(string ViewName);
        DataTable GetSearchParams(string ViewName);
        DataTable GetViewNamesbyUserid(string userid);
        string ValidateUser(string Userid, string password);
        string SaveViewScript(string[] SearchIn, string[] SearchBy, string[] SearchValue, string ViewName, string UserId);
        int PostContractAction(ContractAction objContractAction);
        int PostFunding(Funding objFunding);
        DataTable GetCreateActionbytaskid(string TaskID);
        List<ContractAction> GetCreateActionbytaskidnew(string TaskID);
        List<Funding> Getfunding(string TaskID);
        List<DocNotes> GetNotes(string TaskID);
        int PostDocNotes(DocNotes objDocNotes);
        int SubmittoReviewer(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename);
        int SubmittoASC(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename);
        Users GetUsers(string UserName);
        Users GetUsersByRole(int roleid);
        ContractAction GetTaskDetailsBytaskid(string Taskid);












    }
}
