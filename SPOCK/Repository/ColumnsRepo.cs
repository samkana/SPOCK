using Newtonsoft.Json;
using SPOCK.Interface;
using SPOCK.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.DynamicData;
using System.Web.Mvc;
using System.Web.UI.WebControls;



namespace SPOCK.Repository
{
    public class ColumnsRepo:ItaskRepository

    {
        //private string connectionString = ConfigurationManager.ConnectionStrings["Data Source=.;Initial Catalog=SPOCK;Integrated Security=True;"].ConnectionString;
        SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
        public List<Columns> GetColumns()
        {
            List<Columns> lstColumns = new List<Columns>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblColumns", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstColumns.Add(new Columns
                    {
                        ColumnID = (int)reader["ColumnID"],
                        ColumnName = reader["ColumnName"].ToString()
                    });
                }
            }

            return lstColumns;
        }

        public List<Columns> GetColumnsForSearchBy()
        {
            List<Columns> lstColumns = new List<Columns>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblColumnSearchBy", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstColumns.Add(new Columns
                    {
                        ColumnID = (int)reader["ColumnID"],
                        ColumnName = reader["ColumnName"].ToString()
                    });
                }
            }

            return lstColumns;
        }
        public List<ServiceArea> GetColumnsForServiceArea()
        {
            List<ServiceArea> lstColumns = new List<ServiceArea>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblServiceArea", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstColumns.Add(new ServiceArea
                    {
                        id = (int)reader["id"],
                        value = reader["value"].ToString()
                    });
                }
            }

            return lstColumns;
        }

        public List<ContractAction> GetContractActionSearchResults()
        {
            List<ContractAction> lstContractAction = new List<ContractAction>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM ContractAction", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstContractAction.Add(new ContractAction
                    {
                        id = (int)reader["id"],
                        ServiceArea = reader["ServiceArea"].ToString(),
                        ContractNumber = reader["ContractNumber"].ToString(),
                        ContractType = reader["ContractType"].ToString(),

                        BriefDescription = reader["BriefDescription"].ToString(),
                        ExtendedDescription = reader["ExtendedDescription"].ToString(),
                        SupplierID = reader["SupplierID"].ToString(),
                        SupplierName = reader["SupplierName"].ToString(),

                        SupplierEmail = reader["SupplierEmail"].ToString(),

                        SupplierAddress = reader["SupplierAddress"].ToString()

                    });
                }
            }

            return lstContractAction;
        }

        [HttpPost]
        public DataTable GetContractActionSearchResultsnew(Pagination pagination)
        {
            DataTable ds = new DataTable();
            DataTable destinationTable = new DataTable();

            for (int i = 0; i < pagination.data.SearchIn.Count(); i++)
            {
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();

                DTResponse DTResponse = new DTResponse();
                try
                {
                    using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;")) ;
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = con;
                        cmd.Parameters.Clear();
                        cmd.CommandText = "getContractionnew";
                        if (con.State != System.Data.ConnectionState.Open)
                        {
                            con.Open();
                        }

                        //cmd.Parameters.AddWithValue("@sort",
                        //pagination.data.columns[pagination.data.order[0].column].name == null ?
                        //"id asc" : pagination.data.columns[pagination.data.order[0].column].name + " " +
                        //    pagination.data.order[0].dir);
                        //cmd.Parameters.AddWithValue("@size", pagination.data.length);
                        //cmd.Parameters.AddWithValue("@page", pagination.data.start);
                        //cmd.Parameters.AddWithValue("@totalrow", pagination.data.length);
                        cmd.Parameters.AddWithValue("@SearchIn", pagination.data.SearchIn[i].Replace(" ", ""));
                        cmd.Parameters.AddWithValue("@ServiceBy", pagination.data.SearchBy[i]);
                        cmd.Parameters.AddWithValue("@SearchValue", pagination.data.SearchValue[i]);
                        // cmd.Parameters.AddWithValue("@P_Search", pagination.data.search.value);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        sqlDataAdapter.SelectCommand = cmd;
                        sqlDataAdapter.Fill(ds);
                        //DataTable sourceTable = new DataTable();
                        destinationTable = ds.Clone(); // Copies structure only
                        //int id = 0;
                        foreach (DataRow row in ds.Rows)
                        {
                            //id = Convert.ToInt32(row["id"]);
                            destinationTable.ImportRow(row);
                        }

                        //string insertCommand = "insert into tblSearchParams values(@id,@searchin,@searchby,@searchtext,@relationship)";

                        //SqlCommand cmdinsertcommand = new SqlCommand(insertCommand, con);
                        //cmdinsertcommand.Parameters.AddWithValue("@id", id);
                        //cmdinsertcommand.Parameters.AddWithValue("@searchin", pagination.data.SearchIn[i].Replace(" ", ""));
                        //cmdinsertcommand.Parameters.AddWithValue("@searchby", pagination.data.SearchBy[i]);
                        //cmdinsertcommand.Parameters.AddWithValue("@searchtext", pagination.data.SearchValue[i]);
                        //cmdinsertcommand.Parameters.AddWithValue("@relationship", pagination.data.SearchValue[i]);
                        //cmdinsertcommand.ExecuteNonQuery();

                    }

                }
                catch (Exception ex)
                {

                }
            }
            // Return JSON as a result
            return destinationTable;
        }
        public DataTable GetContractActionSearchResultsonload()
        {
            DataTable ds = new DataTable();



            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();

            DTResponse DTResponse = new DTResponse();
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;")) ;
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "select * from ContractAction";
                    //  cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlDataAdapter.SelectCommand = cmd;
                    sqlDataAdapter.Fill(ds);
                    //DataTable sourceTable = new DataTable();


                }

            }
            catch (Exception ex)
            {

            }








            // Return JSON as a result
            return ds;
        }

        public DataTable GetViewDtails(string ViewName)
        {
            DataTable ds = new DataTable();

            DataTable dt = new DataTable();
            DataTable resultTable = new DataTable();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();

            //DTResponse DTResponse = new DTResponse();
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;")) ;
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "select * from " + ViewName + " ";
                    //  cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlDataAdapter.SelectCommand = cmd;
                    sqlDataAdapter.Fill(ds);
                    //DataTable sourceTable = new DataTable();
                    //SqlCommand cmdsearchparams = new SqlCommand();
                    //cmdsearchparams.Connection = con;
                    //cmdsearchparams.Parameters.Clear();
                    //cmdsearchparams.CommandText = "select * from tblsearchparams ";
                    ////  cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    //sqlDataAdapter.SelectCommand = cmdsearchparams;
                    //sqlDataAdapter.Fill(dt);

                    //var query = from t1 in ds.AsEnumerable()
                    //                       join t2 in dt.AsEnumerable()
                    //                       on t1.Field<int>("id") equals t2.Field<int>("id")
                    //                       select new
                    //                       {
                    //                           ID = t1.Field<int>("id"),
                    //                           ServiceArea = t1.Field<string>("ServiceArea"),
                    //                           ContractNumber = t1.Field<string>("ContractNumber"),

                    //                           ContractType = t1.Field<string>("ContractType"),
                    //                           BriefDescription = t1.Field<string>("BriefDescription"),
                    //                           ExtendedDescription = t1.Field<string>("ExtendedDescription"),

                    //                           SupplierID = t1.Field<string>("SupplierID"),
                    //                           SupplierName = t1.Field<string>("SupplierName"),
                    //                           SupplierEmail = t1.Field<string>("SupplierEmail"),
                    //                           SupplierAddress = t1.Field<string>("SupplierAddress"),
                    //                           UserID = t1.Field<string>("UserID"),
                    //                           ViewName = t1.Field<string>("ViewName"),

                    //                           searchin = t2.Field<string>("searchin"),
                    //                           searchby = t2.Field<string>("searchby"),
                    //                           searchtext = t2.Field<string>("searchtext"),
                    //                           relationship = t2.Field<string>("relationship"),
                    //                       };


                    //resultTable.Columns.Add("id", typeof(int));
                    //resultTable.Columns.Add("ServiceArea", typeof(string));
                    //resultTable.Columns.Add("ContractNumber", typeof(string));

                    //resultTable.Columns.Add("ContractType", typeof(string));
                    //resultTable.Columns.Add("BriefDescription", typeof(string));
                    //resultTable.Columns.Add("ExtendedDescription", typeof(string));

                    //resultTable.Columns.Add("SupplierID", typeof(string));
                    //resultTable.Columns.Add("SupplierName", typeof(string));
                    //resultTable.Columns.Add("SupplierEmail", typeof(string));

                    //resultTable.Columns.Add("SupplierAddress", typeof(string));
                    //resultTable.Columns.Add("UserID", typeof(string));
                    //resultTable.Columns.Add("ViewName", typeof(string));

                    //resultTable.Columns.Add("searchin", typeof(string));

                    //resultTable.Columns.Add("searchby", typeof(string));
                    //resultTable.Columns.Add("searchtext", typeof(string));
                    //resultTable.Columns.Add("relationship", typeof(string));


                    //foreach (var row in query)
                    //{
                    //    resultTable.Rows.Add(row.ID, row.ServiceArea, row.ContractNumber,row.ContractType,row.BriefDescription,row.ExtendedDescription,row.SupplierID,
                    //        row.SupplierName,row.SupplierEmail,row.SupplierAddress,row.UserID,row.ViewName,row.searchin,row.searchby,row.searchtext,row.relationship
                    //        );
                    //}
                }

            }
            catch (Exception ex)
            {

            }








            // Return JSON as a result
            return ds;
        }
        public List<SearchParams> GetlistSearchParams(string ViewName)
        {
            List<SearchParams> lstSearchParams = new List<SearchParams>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblsearchparams where viewname='" + ViewName + "' ", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstSearchParams.Add(new SearchParams
                    {
                        id = (int)reader["id"],
                        searchin = reader["searchin"].ToString(),
                        searchby = reader["searchby"].ToString(),
                        searchText = reader["searchtext"].ToString(),
                        relationship = reader["relationship"].ToString(),
                        viewname = reader["viewname"].ToString()
                    });
                }
            }

            return lstSearchParams;
        }
        public DataTable GetSearchParams(string ViewName)
        {
            DataTable dt = new DataTable();
            //DataTable resultTable = new DataTable();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            SqlCommand cmdsearchparams = new SqlCommand();
            cmdsearchparams.Connection = con;
            cmdsearchparams.Parameters.Clear();
            cmdsearchparams.CommandText = "select * from tblsearchparams where viewname='" + ViewName + "' ";
            //  cmd.CommandType = System.Data.CommandType.StoredProcedure;
            sqlDataAdapter.SelectCommand = cmdsearchparams;
            sqlDataAdapter.Fill(dt);
            return dt;

        }

        public DataTable GetViewNamesbyUserid(string userid)
        {
            DataTable ds = new DataTable();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;")) ;
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "select * from tblviews where userid=@userid ";
                    //  cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userid", userid);
                    sqlDataAdapter.SelectCommand = cmd;
                    sqlDataAdapter.Fill(ds);
                    //DataTable sourceTable = new DataTable();


                }

            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        public string ValidateUser(string Userid, string password)
        {
            string returnvalue = "";
            int TransactionResult;
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users where username=@username and password=@password", con);
                    cmd.Parameters.AddWithValue("@username", Userid);
                    cmd.Parameters.AddWithValue("@Password", password);
                    TransactionResult = (int)cmd.ExecuteScalar();
                    if (TransactionResult == 0)
                    {
                        returnvalue = "";
                    }
                    else
                    {
                        returnvalue = TransactionResult.ToString();
                    }

                    con.Close();
                }

            }
            catch (Exception ex)
            {

            }
            return returnvalue;
        }

        public string SaveViewScript(string[] SearchIn, string[] SearchBy, string[] SearchValue, string ViewName, string UserId)
        {
            DataTable ds = new DataTable();
            DataTable destinationTable = new DataTable();

            for (int j = 0; j < SearchIn.Count(); j++)
            {
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();

                DTResponse DTResponse = new DTResponse();

                SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");

                SqlCommand cmdgetcontraction = new SqlCommand();
                cmdgetcontraction.Connection = con;
                cmdgetcontraction.Parameters.Clear();
                cmdgetcontraction.CommandText = "getContractionnew";
                if (con.State != System.Data.ConnectionState.Open)
                {
                    con.Open();
                }

                //cmd.Parameters.AddWithValue("@sort",
                //pagination.data.columns[pagination.data.order[0].column].name == null ?
                //"id asc" : pagination.data.columns[pagination.data.order[0].column].name + " " +
                //    pagination.data.order[0].dir);
                //cmd.Parameters.AddWithValue("@size", pagination.data.length);
                //cmd.Parameters.AddWithValue("@page", pagination.data.start);
                //cmd.Parameters.AddWithValue("@totalrow", pagination.data.length);
                cmdgetcontraction.Parameters.AddWithValue("@SearchIn", SearchIn[j].Replace(" ", ""));
                cmdgetcontraction.Parameters.AddWithValue("@ServiceBy", SearchBy[j]);
                cmdgetcontraction.Parameters.AddWithValue("@SearchValue", SearchValue[j]);
                // cmd.Parameters.AddWithValue("@P_Search", pagination.data.search.value);
                cmdgetcontraction.CommandType = System.Data.CommandType.StoredProcedure;
                sqlDataAdapter.SelectCommand = cmdgetcontraction;
                sqlDataAdapter.Fill(ds);
                //DataTable sourceTable = new DataTable();
                destinationTable = ds.Clone(); // Copies structure only
                int id = 0;
                foreach (DataRow row in ds.Rows)
                {
                    id = Convert.ToInt32(row["id"]);
                    destinationTable.ImportRow(row);
                }

                string insertCommand = "insert into tblSearchParams values(@id,@searchin,@searchby,@searchtext,@relationship,@viewname)";

                SqlCommand cmdinsertcommand = new SqlCommand(insertCommand, con);
                cmdinsertcommand.Parameters.AddWithValue("@id", id);
                cmdinsertcommand.Parameters.AddWithValue("@searchin", SearchIn[j].Replace(" ", ""));
                cmdinsertcommand.Parameters.AddWithValue("@searchby", SearchBy[j]);
                cmdinsertcommand.Parameters.AddWithValue("@searchtext", SearchValue[j]);
                cmdinsertcommand.Parameters.AddWithValue("@relationship", SearchValue[j]);
                cmdinsertcommand.Parameters.AddWithValue("@viewname", ViewName);
                cmdinsertcommand.ExecuteNonQuery();


            }

            string createViewQuery = "";
            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;")) ;
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                for (int j = 0; j < SearchIn.Length; j++)
                {

                    string temp = @"CREATE VIEW " + ViewName + " AS SELECT * from Contractaction WHERE ";
                    if (j == SearchIn.Count() - 1)
                    {
                        if (SearchIn.Count() == 1)
                        {
                            createViewQuery += temp + SearchIn[j].Replace(" ", "") + "= '" + SearchValue[j] + "'";
                        }
                        else
                        {
                            createViewQuery += " " + SearchIn[j].Replace(" ", "") + "= '" + SearchValue[j] + "'";
                        }

                    }
                    else
                    {
                        if (j == 0)
                        {
                            createViewQuery += temp + SearchIn[j].Replace(" ", "") + "= '" + SearchValue[j] + "'" + " or";
                        }
                        else
                        {
                            createViewQuery += " " + SearchIn[j].Replace(" ", "") + "= '" + SearchValue[j] + "'" + " or";
                        }
                    }


                }
            }

            SqlCommand sqlCommand = new SqlCommand(createViewQuery, con);
            int i = sqlCommand.ExecuteNonQuery();

            SqlCommand cmd = new SqlCommand("insert into tblViews values(@userid,@viewname,@viewsccript)", con);
            cmd.Parameters.AddWithValue("@userid", UserId);
            cmd.Parameters.AddWithValue("@viewname", ViewName);
            cmd.Parameters.AddWithValue("@viewsccript", ViewName);
            cmd.ExecuteNonQuery();


            return ViewName;
        }

        public int PostContractAction(ContractAction objContractAction)
        {
            int i = 3;
            if (objContractAction.TaskID == "")
            {
                SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                string insertquery = "insert into ContractAction values(@id,@ServiceArea,@ContractNumber,@ContractType,@BriefDescription," +
                "@ExtendedDescription,@SupplierID,@SupplierName,@SupplierEmail,@SupplierAddress,@UserID,@ViewName,@RequestExecutionTimeStamp," +
                "@SupplierFaxNumber,@ContactTitle,@ContactPerson,@ContactPhoneNumber,@ContractActionRequest,@NewContractRequest,@SolistationRequest," +
                "@SolicitationDraftAttached,@PriceAnalasysAttached,@GrantDocumentAttached,@Scoringguidelinesattached,@SolicitationDraft,@PriceAnalasys," +
                "@GrantDocument,@Scoringguidelines,@TaskID,@isDraft)";
                SqlCommand cmd1 = new SqlCommand("select max(id) from contractaction", con);
                int count = (int)cmd1.ExecuteScalar();
                SqlCommand cmd = new SqlCommand(insertquery, con);
                cmd.Parameters.AddWithValue("@id", count + 1);
                cmd.Parameters.AddWithValue("@ServiceArea", objContractAction.ServiceArea);
                cmd.Parameters.AddWithValue("@ContractNumber", objContractAction.ContractNumber);
                cmd.Parameters.AddWithValue("@ContractType", objContractAction.ContractType);
                cmd.Parameters.AddWithValue("@BriefDescription", objContractAction.BriefDescription);
                cmd.Parameters.AddWithValue("@ExtendedDescription", objContractAction.ExtendedDescription);
                cmd.Parameters.AddWithValue("@SupplierID", objContractAction.SupplierID);
                cmd.Parameters.AddWithValue("@SupplierName", objContractAction.SupplierName);
                cmd.Parameters.AddWithValue("@SupplierEmail", objContractAction.SupplierEmail);
                cmd.Parameters.AddWithValue("@SupplierAddress", objContractAction.SupplierAddress);
                cmd.Parameters.AddWithValue("@UserID", objContractAction.UserID);
                cmd.Parameters.AddWithValue("@ViewName", "test");
                cmd.Parameters.AddWithValue("@RequestExecutionTimeStamp", objContractAction.RequestExecutionTimeStamp);
                cmd.Parameters.AddWithValue("@SupplierFaxNumber", objContractAction.SupplierFaxNumber);
                cmd.Parameters.AddWithValue("@ContactTitle", objContractAction.ContactTitle);
                cmd.Parameters.AddWithValue("@ContactPerson", objContractAction.ContactPerson);
                cmd.Parameters.AddWithValue("@ContactPhoneNumber", objContractAction.ContactPhoneNumber);
                cmd.Parameters.AddWithValue("@ContractActionRequest", objContractAction.ContractActionRequest);
                cmd.Parameters.AddWithValue("@NewContractRequest", objContractAction.NewContractRequest);
                cmd.Parameters.AddWithValue("@SolistationRequest", "test");
                cmd.Parameters.AddWithValue("@SolicitationDraftAttached", objContractAction.SolicitationDraftAttached);
                cmd.Parameters.AddWithValue("@PriceAnalasysAttached", objContractAction.PriceAnalasysAttached);
                cmd.Parameters.AddWithValue("@GrantDocumentAttached", objContractAction.GrantDocumentAttached);
                cmd.Parameters.AddWithValue("@Scoringguidelinesattached", objContractAction.Scoringguidelinesattached);
                cmd.Parameters.AddWithValue("@SolicitationDraft", objContractAction.SolicitationDraft);
                cmd.Parameters.AddWithValue("@PriceAnalasys", objContractAction.PriceAnalasys);
                cmd.Parameters.AddWithValue("@GrantDocument", objContractAction.GrantDocument);
                cmd.Parameters.AddWithValue("@Scoringguidelines", objContractAction.Scoringguidelines);
                cmd.Parameters.AddWithValue("@TaskID", objContractAction.TaskID);
                cmd.Parameters.AddWithValue("@isDraft", objContractAction.isDraft);
                i = cmd.ExecuteNonQuery();
                // return i;
            }
            else
            {
                SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                string updatequery = "update  ContractAction set ServiceArea=@ServiceArea,ContractNumber=@ContractNumber,ContractType=@ContractType,BriefDescription=@BriefDescription," +
                "ExtendedDescription=@ExtendedDescription,SupplierID=@SupplierID,SupplierName=@SupplierName,SupplierEmail=@SupplierEmail,SupplierAddress=@SupplierAddress,UserID=@UserID,ViewName=@ViewName,RequestExecutionTimeStamp=@RequestExecutionTimeStamp," +
                "SupplierFaxNumber=@SupplierFaxNumber,ContactTitle=@ContactTitle,ContactPerson=@ContactPerson,ContactPhoneNumber=@ContactPhoneNumber,ContractActionRequest=@ContractActionRequest,NewContractRequest=@NewContractRequest,SolistationRequest=@SolistationRequest," +
                "SolicitationDraftAttached=@SolicitationDraftAttached,PriceAnalasysAttached=@PriceAnalasysAttached,GrantDocumentAttached=@GrantDocumentAttached,Scoringguidelinesattached=@Scoringguidelinesattached,SolicitationDraft=@SolicitationDraft,PriceAnalasys=@PriceAnalasys," +
                "GrantDocument=@GrantDocument,Scoringguidelines=@Scoringguidelines,isDraft=@isDraft where TaskID=@TaskID";
                SqlCommand cmd1 = new SqlCommand("select max(id) from contractaction", con);
                int count = (int)cmd1.ExecuteScalar();
                SqlCommand cmd = new SqlCommand(updatequery, con);
                //cmd.Parameters.AddWithValue("@id", count + 1);
                cmd.Parameters.AddWithValue("@ServiceArea", objContractAction.ServiceArea.Trim());
                cmd.Parameters.AddWithValue("@ContractNumber", objContractAction.ContractNumber);
                cmd.Parameters.AddWithValue("@ContractType", objContractAction.ContractType);
                cmd.Parameters.AddWithValue("@BriefDescription", objContractAction.BriefDescription);
                cmd.Parameters.AddWithValue("@ExtendedDescription", objContractAction.ExtendedDescription);
                cmd.Parameters.AddWithValue("@SupplierID", objContractAction.SupplierID);
                cmd.Parameters.AddWithValue("@SupplierName", objContractAction.SupplierName);
                cmd.Parameters.AddWithValue("@SupplierEmail", objContractAction.SupplierEmail);
                cmd.Parameters.AddWithValue("@SupplierAddress", objContractAction.SupplierAddress);
                cmd.Parameters.AddWithValue("@UserID", objContractAction.UserID);
                cmd.Parameters.AddWithValue("@ViewName", "test");
                cmd.Parameters.AddWithValue("@RequestExecutionTimeStamp", objContractAction.RequestExecutionTimeStamp);
                cmd.Parameters.AddWithValue("@SupplierFaxNumber", objContractAction.SupplierFaxNumber);
                cmd.Parameters.AddWithValue("@ContactTitle", objContractAction.ContactTitle);
                cmd.Parameters.AddWithValue("@ContactPerson", objContractAction.ContactPerson);
                cmd.Parameters.AddWithValue("@ContactPhoneNumber", objContractAction.ContactPhoneNumber);
                cmd.Parameters.AddWithValue("@ContractActionRequest", objContractAction.ContractActionRequest);
                cmd.Parameters.AddWithValue("@NewContractRequest", objContractAction.NewContractRequest);
                cmd.Parameters.AddWithValue("@SolistationRequest", objContractAction.SolistationRequest);
                cmd.Parameters.AddWithValue("@SolicitationDraftAttached", objContractAction.SolicitationDraftAttached);
                cmd.Parameters.AddWithValue("@PriceAnalasysAttached", objContractAction.PriceAnalasysAttached);
                cmd.Parameters.AddWithValue("@GrantDocumentAttached", objContractAction.GrantDocumentAttached);
                cmd.Parameters.AddWithValue("@Scoringguidelinesattached", objContractAction.Scoringguidelinesattached);
                cmd.Parameters.AddWithValue("@SolicitationDraft", objContractAction.SolicitationDraft);
                cmd.Parameters.AddWithValue("@PriceAnalasys", objContractAction.PriceAnalasys);
                cmd.Parameters.AddWithValue("@GrantDocument", objContractAction.GrantDocument);
                cmd.Parameters.AddWithValue("@Scoringguidelines", objContractAction.Scoringguidelines);
                cmd.Parameters.AddWithValue("@TaskID", objContractAction.TaskID);
                cmd.Parameters.AddWithValue("@isDraft", objContractAction.isDraft);
                i = cmd.ExecuteNonQuery();

            }
            return i;
        }

        public int PostFunding(Funding objFunding)
        {
            if (objFunding.Action == "1")
            {
                SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                string insertquery = "insert into funding values(@Fund,@CostCenter,@Expenditure,@Projects,@Task," +
                "@SubTask,@Award,@Organization,@FiscalYear,@Amount,@TaskID,@CreatedBy,@UpdatedBy,@CreatedTimestamp," +
                "@UpdatedTimestamp,@id)";
                SqlCommand cmd1 = new SqlCommand("select max(id) from funding", con);
                int count = (int)cmd1.ExecuteScalar();
                SqlCommand cmd = new SqlCommand(insertquery, con);

                cmd.Parameters.AddWithValue("@Fund", objFunding.Fund);
                cmd.Parameters.AddWithValue("@CostCenter", objFunding.CostCenter);
                cmd.Parameters.AddWithValue("@Expenditure", objFunding.Expenditure);
                cmd.Parameters.AddWithValue("@Projects", objFunding.Projects);
                cmd.Parameters.AddWithValue("@Task", objFunding.Task);
                cmd.Parameters.AddWithValue("@SubTask", objFunding.SubTask);
                cmd.Parameters.AddWithValue("@Award", objFunding.Award);
                cmd.Parameters.AddWithValue("@Organization", objFunding.Organization);
                cmd.Parameters.AddWithValue("@FiscalYear", objFunding.FiscalYear);
                cmd.Parameters.AddWithValue("@Amount", objFunding.Amount);
                cmd.Parameters.AddWithValue("@TaskID", objFunding.TaskID);
                cmd.Parameters.AddWithValue("@CreatedBy", "Santhosh@gmail.com");
                cmd.Parameters.AddWithValue("@UpdatedBy", "Santhosh@gmail.com");
                cmd.Parameters.AddWithValue("@CreatedTimestamp", DateTime.Now.ToString());
                cmd.Parameters.AddWithValue("@UpdatedTimestamp", DateTime.Now.ToString());
                cmd.Parameters.AddWithValue("@id", count + 1);

                int i = cmd.ExecuteNonQuery();
                return i;
            }
            else
            {
                SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                string insertquery = "update funding set fund=@Fund,CostCenter=@CostCenter,Expenditure=@Expenditure,Projects=@Projects,Task=@Task," +
                "SubTask=@SubTask,Award=@Award,Organization=@Organization,FiscalYear=@FiscalYear,Amount=@Amount,TaskID=@TaskID where taskid=@TaskID";

                SqlCommand cmd = new SqlCommand(insertquery, con);

                cmd.Parameters.AddWithValue("@Fund", objFunding.Fund);
                cmd.Parameters.AddWithValue("@CostCenter", objFunding.CostCenter);
                cmd.Parameters.AddWithValue("@Expenditure", objFunding.Expenditure);
                cmd.Parameters.AddWithValue("@Projects", objFunding.Projects);
                cmd.Parameters.AddWithValue("@Task", objFunding.Task);
                cmd.Parameters.AddWithValue("@SubTask", objFunding.SubTask);
                cmd.Parameters.AddWithValue("@Award", objFunding.Award);
                cmd.Parameters.AddWithValue("@Organization", objFunding.Organization);
                cmd.Parameters.AddWithValue("@FiscalYear", objFunding.FiscalYear);
                cmd.Parameters.AddWithValue("@Amount", objFunding.Amount);
                cmd.Parameters.AddWithValue("@TaskID", objFunding.TaskID);


                int i = cmd.ExecuteNonQuery();
                return i;
            }

        }
        public DataTable GetCreateActionbytaskid(string TaskID)
        {
            DataTable ds = new DataTable();



            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();

            DTResponse DTResponse = new DTResponse();
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;")) ;
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.Parameters.Clear();
                    cmd.CommandText = "select * from ContractAction where taskid=@taskid";
                    cmd.Parameters.AddWithValue("@TaskID", TaskID);
                    //  cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlDataAdapter.SelectCommand = cmd;
                    sqlDataAdapter.Fill(ds);
                    //DataTable sourceTable = new DataTable();


                }

            }
            catch (Exception ex)
            {

            }

            // Return JSON as a result
            return ds;
        }
        public List<ContractAction> GetCreateActionbytaskidnew(string TaskID)
        {
            List<ContractAction> lstSearchParams = new List<ContractAction>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("select * from ContractAction where taskid=@taskid", con);
                cmd.Parameters.AddWithValue("@TaskID", TaskID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstSearchParams.Add(new ContractAction
                    {
                        id = (int)reader["id"],
                        ServiceArea = reader["ServiceArea"].ToString(),
                        ContractNumber = reader["ContractNumber"].ToString(),
                        ContractType = reader["ContractType"].ToString(),
                        BriefDescription = reader["BriefDescription"].ToString(),
                        ExtendedDescription = reader["ExtendedDescription"].ToString(),
                        RequestExecutionTimeStamp = reader["RequestExecutionTimeStamp"].ToString(),
                        SupplierID = reader["SupplierID"].ToString(),
                        UserID = reader["UserID"].ToString(),
                        ViewName = reader["ViewName"].ToString(),
                        SupplierName = reader["SupplierName"].ToString(),
                        SupplierEmail = reader["SupplierEmail"].ToString(),
                        SupplierAddress = reader["SupplierAddress"].ToString(),
                        isDraft = reader["isDraft"].ToString(),
                        TaskID = reader["TaskID"].ToString(),
                        SupplierFaxNumber = reader["SupplierFaxNumber"].ToString(),
                        ContactTitle = reader["ContactTitle"].ToString(),
                        ContactPerson = reader["ContactPerson"].ToString(),
                        ContactPhoneNumber = reader["ContactPhoneNumber"].ToString(),
                        ContractActionRequest = reader["ContractActionRequest"].ToString(),
                        NewContractRequest = reader["NewContractRequest"].ToString(),
                        SolistationRequest = reader["SolistationRequest"].ToString(),
                        SolicitationDraftAttached = reader["SolicitationDraftAttached"].ToString(),
                        PriceAnalasysAttached = reader["PriceAnalasysAttached"].ToString(),
                        GrantDocumentAttached = reader["GrantDocumentAttached"].ToString(),
                        Scoringguidelinesattached = reader["Scoringguidelinesattached"].ToString(),
                        SolicitationDraft = reader["SolicitationDraft"].ToString(),
                        PriceAnalasys = reader["PriceAnalasys"].ToString(),
                        GrantDocument = reader["GrantDocument"].ToString(),
                        Scoringguidelines = reader["Scoringguidelines"].ToString(),
                        currentreviewer= reader["currentreviewer"].ToString(),
                        UpdatedTimestamp= reader["UpdatedTimestamp"].ToString(),
                        Reviewer = reader["Reviewer"].ToString(),
                        Asc = reader["Asc"].ToString(),
                        toroleid= reader["toroleid"].ToString(),
                        torolename = reader["torolename"].ToString()
                    });
                }
            }

            return lstSearchParams;
        }
        public List<Funding> Getfunding(string TaskID)
        {
            List<Funding> lstFunding = new List<Funding>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("select * from funding where taskid=@taskid", con);
                cmd.Parameters.AddWithValue("@TaskID", TaskID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstFunding.Add(new Funding
                    {

                        Fund = reader["Fund"].ToString(),
                        CostCenter = reader["CostCenter"].ToString(),
                        Expenditure = reader["Expenditure"].ToString(),
                        Task = reader["Task"].ToString(),
                        SubTask = reader["SubTask"].ToString(),
                        Projects = reader["Projects"].ToString(),
                        Award = reader["Award"].ToString(),
                        Organization = reader["Organization"].ToString(),
                        FiscalYear = reader["FiscalYear"].ToString(),
                        Amount = reader["Amount"].ToString()
                    });
                }
            }

            return lstFunding;
        }

        public List<DocNotes> GetNotes(string TaskID)
        {
            List<DocNotes> lstDocNotes = new List<DocNotes>();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("select * from tblDocNotes where taskid=@taskid", con);
                cmd.Parameters.AddWithValue("@TaskID", TaskID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstDocNotes.Add(new DocNotes
                    {

                        ContractMonitor = reader["ContractMonitor"].ToString(),
                        Attachments = reader["Attachments"].ToString(),
                        Comments = reader["Comments"].ToString(),
                        TaskID = reader["TaskID"].ToString(),
                        CreatedTimestamp = reader["CreatedTimestamp"].ToString(),
                        UpdatedTimestamp = reader["UpdatedTimestamp"].ToString(),
                        CreatedBy = reader["CreatedBy"].ToString(),
                        UpdatedBy = reader["UpdatedBy"].ToString(),
                        status = reader["status"].ToString()

                    });
                }
            }

            return lstDocNotes;
        }
        public int PostDocNotes(DocNotes objDocNotes)
        {

            SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            string insertquery = "insert into tblDocNotes values(@ContractMonitor,@Attachments,@Comments,@TaskID,@CreatedTimestamp," +
            "@UpdatedTimestamp,@CreatedBy,@UpdatedBy,@status)";
            string updatequery = "update tblDocNotes set ContractMonitor=@ContractMonitor,Attachments=@Attachments,Comments=@Comments,TaskID=@TaskID,CreatedTimestamp=@CreatedTimestamp," +
                "UpdatedTimestamp=@UpdatedTimestamp,CreatedBy=@CreatedBy,UpdatedBy=@UpdatedBy,status=@status where taskid=@TaskID";

            SqlCommand cmd1 = new SqlCommand("select count(ContractmONITOR) from tblDocNotes where TaskID=@TaskID", con);
            cmd1.Parameters.AddWithValue("@TaskID", objDocNotes.TaskID);
            int count = (int)cmd1.ExecuteScalar();
            if (count == 0)
            {
                SqlCommand cmd = new SqlCommand(insertquery, con);

                cmd.Parameters.AddWithValue("@ContractMonitor", objDocNotes.ContractMonitor);
                cmd.Parameters.AddWithValue("@Attachments", objDocNotes.Attachments);
                cmd.Parameters.AddWithValue("@Comments", objDocNotes.Comments);
                cmd.Parameters.AddWithValue("@TaskID", objDocNotes.TaskID);
                cmd.Parameters.AddWithValue("@CreatedTimestamp", objDocNotes.CreatedTimestamp);
                cmd.Parameters.AddWithValue("@UpdatedTimestamp", objDocNotes.UpdatedTimestamp);
                cmd.Parameters.AddWithValue("@CreatedBy", objDocNotes.CreatedBy);
                cmd.Parameters.AddWithValue("@UpdatedBy", objDocNotes.UpdatedBy);
                cmd.Parameters.AddWithValue("@status", objDocNotes.status);


                int i = cmd.ExecuteNonQuery();
                return i;

            }
            else
            {


                SqlCommand cmd = new SqlCommand(updatequery, con);

                cmd.Parameters.AddWithValue("@ContractMonitor", objDocNotes.ContractMonitor);
                cmd.Parameters.AddWithValue("@Attachments", objDocNotes.Attachments);
                cmd.Parameters.AddWithValue("@Comments", objDocNotes.Comments);
                cmd.Parameters.AddWithValue("@TaskID", objDocNotes.TaskID);
                cmd.Parameters.AddWithValue("@CreatedTimestamp", objDocNotes.CreatedTimestamp);
                cmd.Parameters.AddWithValue("@UpdatedTimestamp", objDocNotes.UpdatedTimestamp);
                cmd.Parameters.AddWithValue("@CreatedBy", objDocNotes.CreatedBy);
                cmd.Parameters.AddWithValue("@UpdatedBy", objDocNotes.UpdatedBy);
                cmd.Parameters.AddWithValue("@status", objDocNotes.status);


                int i = cmd.ExecuteNonQuery();
                return i;
            }

        }

        public int SubmittoReviewer(string isdraft,string submittedRoleid,string submittedRoleName,string TaskID,string assignedtoRoleid,string assignedtoRolename)
        {

            SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            Users objuser = GetUsersByRole(Convert.ToInt32(assignedtoRoleid));

            string updatequery = "update ContractAction set isdraft=@isdraft,submittedRoleid=@submittedRoleid,submittedRoleName=@submittedRoleName,torolename=@torolename" +
                ",toroleid=@toroleid,currentreviewer=@currentreviewer,Reviewer=@Reviewer,UpdatedTimestamp=@UpdatedTimestamp where taskid=@TaskID";
            SqlCommand cmd = new SqlCommand(updatequery, con);
            cmd.Parameters.AddWithValue("@isdraft", isdraft);
            cmd.Parameters.AddWithValue("@submittedRoleid", submittedRoleid);
            cmd.Parameters.AddWithValue("@submittedRoleName", submittedRoleName);
            cmd.Parameters.AddWithValue("@torolename", "Reviewer");
            cmd.Parameters.AddWithValue("@toroleid", assignedtoRoleid);
            cmd.Parameters.AddWithValue("@currentreviewer",objuser.fname);
            cmd.Parameters.AddWithValue("@Reviewer", objuser.fname);
            cmd.Parameters.AddWithValue("@UpdatedTimestamp",DateTime.Now);
            cmd.Parameters.AddWithValue("@TaskID", TaskID);
            int i = cmd.ExecuteNonQuery();

            string insertquery_ContactActionAudit = "insert into ContactActionAudit values(@taskid,@submittedRoleid,@submittedRoleName,@assignedtoRoleid,@assignedtoRolename,@Timestamp)";
            SqlCommand cmdContactActionAudit = new SqlCommand(insertquery_ContactActionAudit, con);           
            cmdContactActionAudit.Parameters.AddWithValue("@submittedRoleid",submittedRoleid);
            cmdContactActionAudit.Parameters.AddWithValue("@submittedRoleName",submittedRoleName);
            cmdContactActionAudit.Parameters.AddWithValue("@assignedtoRoleid",assignedtoRoleid);
            cmdContactActionAudit.Parameters.AddWithValue("@assignedtoRolename", assignedtoRolename);
            cmdContactActionAudit.Parameters.AddWithValue("@TaskID", TaskID);
            cmdContactActionAudit.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString());
            int j = cmdContactActionAudit.ExecuteNonQuery();


            return j;

        }

        public int SubmittoASC(string isdraft, string submittedRoleid, string submittedRoleName, string TaskID, string assignedtoRoleid, string assignedtoRolename)
        {

            SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;");
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            Users objuser = GetUsersByRole(Convert.ToInt32(assignedtoRoleid));

            string updatequery = "update ContractAction set isdraft=@isdraft,submittedRoleid=@submittedRoleid,submittedRoleName=@submittedRoleName,torolename=@torolename" +
                ",toroleid=@toroleid,currentreviewer=@currentreviewer,[asc]=@asc,UpdatedTimestamp=@UpdatedTimestamp where taskid=@TaskID";
            SqlCommand cmd = new SqlCommand(updatequery, con);
            cmd.Parameters.AddWithValue("@isdraft", isdraft);
            cmd.Parameters.AddWithValue("@submittedRoleid", submittedRoleid);
            cmd.Parameters.AddWithValue("@submittedRoleName", submittedRoleName);
            cmd.Parameters.AddWithValue("@torolename", "asc");
            cmd.Parameters.AddWithValue("@toroleid", assignedtoRoleid);
            cmd.Parameters.AddWithValue("@currentreviewer", objuser.fname);
            cmd.Parameters.AddWithValue("@asc", objuser.fname);
            cmd.Parameters.AddWithValue("@UpdatedTimestamp", DateTime.Now);
            cmd.Parameters.AddWithValue("@TaskID", TaskID);
            int i = cmd.ExecuteNonQuery();

            string insertquery_ContactActionAudit = "insert into ContactActionAudit values(@taskid,@submittedRoleid,@submittedRoleName,@assignedtoRoleid,@assignedtoRolename,@Timestamp)";
            SqlCommand cmdContactActionAudit = new SqlCommand(insertquery_ContactActionAudit, con);
            cmdContactActionAudit.Parameters.AddWithValue("@submittedRoleid", submittedRoleid);
            cmdContactActionAudit.Parameters.AddWithValue("@submittedRoleName", submittedRoleName);
            cmdContactActionAudit.Parameters.AddWithValue("@assignedtoRoleid", assignedtoRoleid);
            cmdContactActionAudit.Parameters.AddWithValue("@assignedtoRolename", assignedtoRolename);
            cmdContactActionAudit.Parameters.AddWithValue("@TaskID", TaskID);
            cmdContactActionAudit.Parameters.AddWithValue("@Timestamp", DateTime.Now.ToString());
            int j = cmdContactActionAudit.ExecuteNonQuery();


            return j;

        }
        public Users GetUsers(string UserName)
        {
            Users lstUsers = new Users();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM users where username=@UserName", con);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    lstUsers.UserName = reader["UserName"].ToString();
                    lstUsers.fname = reader["fname"].ToString();
                    lstUsers.lname = reader["lname"].ToString();
                    lstUsers.roleid = (int)reader["roleid"];
                    lstUsers.Password = reader["Password"].ToString();


                    
                }
            }

            return lstUsers;
        }
        public Users GetUsersByRole(int roleid)
        {
            Users lstUsers = new Users();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM users where roleid=@roleid", con);
                cmd.Parameters.AddWithValue("@roleid", roleid);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    lstUsers.UserName = reader["UserName"].ToString();
                    lstUsers.fname = reader["fname"].ToString();
                    lstUsers.lname = reader["lname"].ToString();
                    lstUsers.roleid = (int)reader["roleid"];
                    lstUsers.Password = reader["Password"].ToString();


                }
            }

            return lstUsers;
        }
        public ContractAction GetTaskDetailsBytaskid(string Taskid)
        {
            ContractAction lstContractAction = new ContractAction();

            using (SqlConnection con = new SqlConnection("Data Source=HHS7B9Z3D3\\MSSQLSERVER01;Initial Catalog=ContractAction;Integrated Security=True;"))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM contractaction where taskid=@taskid", con);
                cmd.Parameters.AddWithValue("@taskid", Taskid);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {

                    lstContractAction.id =(int) reader["id"];
                    lstContractAction.ServiceArea = reader["ServiceArea"].ToString();
                    lstContractAction.ContractNumber = reader["ContractNumber"].ToString();
                    lstContractAction.TaskID= reader["TaskID"].ToString();


                }
            }

            return lstContractAction;
        }
    }
}