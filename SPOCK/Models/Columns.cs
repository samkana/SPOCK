using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SPOCK.Models
{
    public class Users
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string fname { get; set; }
        public string lname { get; set; }
        public int roleid { get; set; }
    }
    public class SearchParams
    {
        public int id { get; set; }
        public string searchin { get; set; }
        public string searchby { get; set; }
        public string searchText { get; set; }
        public string relationship { get; set; }
        public string viewname { get; set; }
    }
    public class ServiceArea
    {
        public int id { get; set; }
        public string value { get; set; }
    }
    public class Columns
    {
        public int ColumnID { get; set; }
        public string ColumnName { get; set; }
    }
    public class Pagination
    {
        public DatatablePostData data { get; set; }
    }
    public class DatatablePostData
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public List<Column> columns { get; set; }
        public Search search { get; set; }
        public List<Order> order { get; set; }
        public string [] SearchIn { get; set; }
        public string[] SearchBy { get; set; }
        public string[] SearchValue { get; set; }
        public string UserId { get; set; }
        public string ViewName { get; set; }
    }

    public class Column
    {
        public string data { get; set; }
        public string name { get; set; }
        public string searchable { get; set; }
        public string orderable { get; set; }
        public Search search { get; set; }
    }

    public class Search
    {
        public string value { get; set; }
        public string regex { get; set; }
    }
    public class Order
    {
        public int column { get; set; }
        public string dir { get; set; }
    }
    public class SearchIN
    {
        public string SearchIn { get; set; }
        
    }
    public class Searchby
    {
        public string SearchBy { get; set; }
       
    }

    public class Searchvalue
    {
        public string SearchValue { get; set; }
    }
    public class DTResponse
    {
        public int recordsTotal { get; set; }
        public int recordsFiltered { get; set; }
        public string data { get; set; }
    }
}