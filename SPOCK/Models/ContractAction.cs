using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace SPOCK.Models
{

    public class Funding
    {
        public int id { get; set; }
        public string Action { get; set; }
        public string Fund { get; set; }
        public string CostCenter { get; set; }
        public string Expenditure { get; set; }
        public string Projects { get; set; }
        public string Task { get; set; }
        public string SubTask { get; set; }
        public string Award { get; set; }
        public string Organization { get; set; }
        public string FiscalYear { get; set; }
        public string Amount { get; set; }
        public string TaskID { get; set; }

    }
    public class ContractActionAudit
    {
        public int Taskid { get; set; }
        public int submittedRoleid { get; set; }
        public string submittedRoleName { get; set; }
        public int assignedtoRoleid { get; set; }
        public string assignedtoRolename { get; set; }
        public string Timestamp { get; set; }
    }
    public class ContractAction
    {
        public int id { get; set; }
        public string ServiceArea { get; set; }
        public string ContractNumber { get; set; }
        public string ContractType { get; set; }
        public string BriefDescription { get; set; }
        public string ExtendedDescription { get; set; }
        public string RequestExecutionTimeStamp { get; set; }
        public string SupplierID { get; set; }
        public string UserID { get; set; }
        public string ViewName { get; set; }
        public string SupplierName { get; set; }
        public string SupplierEmail { get; set; }
        public string SupplierAddress { get; set; }
        public string isDraft { get; set; }
        public string TaskID { get; set; }
        public string SupplierFaxNumber { get; set; }
        public string ContactTitle { get; set; }
        public string ContactPerson { get; set; }
        public string ContactPhoneNumber { get; set; }
        public string ContractActionRequest { get; set; }
        public string NewContractRequest { get; set; }
        public string SolistationRequest { get; set; }
        public string SolicitationDraftAttached { get; set; }
        public string PriceAnalasysAttached { get; set; }
        public string GrantDocumentAttached { get; set; }
        public string Scoringguidelinesattached { get; set; }
        public string SolicitationDraft { get; set; }
        public string PriceAnalasys { get; set; }
        public string GrantDocument { get; set; }
        public string Scoringguidelines { get; set; }
        public int submittedRoleid { get; set; }
        public string submittedRoleName { get; set; }
        public string currentreviewer { get; set; }
        public string CreatedTimestamp { get; set; }
        public string UpdatedTimestamp { get; set; }
        public string Reviewer { get; set; }
        public string Asc { get; set; }
        public string toroleid { get; set; }
        public string torolename { get; set; }
    }

    public class DocNotes
    {
        public string Action { get; set; }
        public string ContractMonitor { get; set; }
        public string Attachments { get; set; }
        public string Comments { get; set; }
        public string TaskID { get; set; }
        public string CreatedTimestamp { get; set; }
        public string UpdatedTimestamp { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public string status { get; set; }


    }
}