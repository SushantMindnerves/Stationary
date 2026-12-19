using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StationaryApp
{
    public class Stationary_Main
    {
        public Int32 ID { get; set; }
        public string InitiatedBy { get; set; }
        public string InitiatedEmailid { get; set; }
        public DateTime RequestedDate { get; set; }
        public string ApplicantName { get; set; }
        public string EmployeeCode { get; set; }
        public string Designation { get; set; }
        public string Remark { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime ApprovedDate { get; set; }
        public string ApproverRemark { get; set; }
        public string Status { get; set; }
        public string Grade { get; set; }
        public string Department { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string MobileNo { get; set; }
        public string ExtensionNo { get; set; }

        public string Costcenter { get; set; }
    }
}