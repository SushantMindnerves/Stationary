using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace StationaryApp
{
    public partial class RequestStationary : System.Web.UI.Page
    {
        public DataTable dtMaterial = null;
        Stationary_Main ObjMainCLS = new Stationary_Main();
        public static string UserLocation = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["UserInfo"] != null)
                {
                    UserInfo obj = (UserInfo)Session["UserInfo"];
                    txtEMail.Text = obj.EMAILID;
                    txtExtensionNo.Text = obj.PHONENO;

                    this.GetEMPData(obj.EMAILID, obj.EMPID, obj.DOMAINID);
                    if (Request.QueryString["id"] != null)
                    {
                        this.GetRequestItemInfo(Convert.ToInt64(Request.QueryString["id"]));
                        ViewRequestStatus.Visible = true;
                        NewRequest.Visible = false;
                    }
                    Session["tblOrder"] = null;
                }
            }
            if (Session["tblOrder"] != null)
            {
                DataTable dtOrder = (DataTable)Session["tblOrder"];
                this.BindOrderGrid(dtOrder);
            }
            txtDate.Text = DateTime.Today.ToString("dd.MM.yyyy");
            UserLocation = Convert.ToString(Session["UserLocation"]);
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["tblOrder"] != null)
            {
                DataTable dtOrder = (DataTable)Session["tblOrder"];
                Button btnDelete = (Button)sender;
                string itemId = btnDelete.CommandArgument;

                for (int i = dtOrder.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow dr = dtOrder.Rows[i];
                    if (dr["ItemId"].ToString().Equals(itemId))
                        dr.Delete();
                }

                Session["tblOrder"] = dtOrder;
                this.BindOrderGrid(dtOrder);
            }
        }

        protected void GetEMPData(string Email, string Empcode, string DomainId)
        {
            try
            {
                UserInfo obj = (UserInfo)Session["UserInfo"];
                using (SqlConnection conn = new SqlConnection())
                {

                    conn.ConnectionString = ConfigurationManager.ConnectionStrings["AuthenticateConnectionString"].ConnectionString;
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "GetEmployeeBasic";
                        cmd.Parameters.Add("@emailId", SqlDbType.VarChar, 100).Value = Email;
                        cmd.Connection = conn;
                        conn.Open();

                        DataSet ds = new DataSet();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);

                        if (ds != null)
                        {
                            DataTable dtEmp = new DataTable();
                            dtEmp = ds.Tables[0];
                            if (dtEmp != null && dtEmp.Rows.Count > 0)
                            {
                                DataRow dr = dtEmp.Rows[0];
                                txtDesignation.Text = Convert.ToString(dr["Designation"]);
                                txtDepartment.Text = Convert.ToString(dr["DeptName"]);
                                txtCostCenter.Text = Convert.ToString(dr["CostCenterCode"]);
                                txtEmployeeCode.Text = Convert.ToString(dr["EmpCode"]);
                                txtApplicantName.Text = Convert.ToString(dr["EmpName"]);
                                txtCompany.Text = Convert.ToString(dr["CompanyName"]);
                                txtLocation.Text = Convert.ToString(Session["UserLocation"]); // Convert.ToString(dr["EmpLocation"]);
                                txtMobileNo.Text = Convert.ToString(dr["MobileNo"]);
                                txtGrade.Text = Convert.ToString(dr["EmpGrade"]);
                            }
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Stationary::StationaryEmployeeDeatils::Error occured.", ex);
            }
        }

        private UserInfo GetReportingManager(long empcode) {
            UserInfo MgrInfo = new UserInfo();
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn=new SqlConnection(ConfigurationManager.ConnectionStrings["AuthenticateConnectionString"].ConnectionString)) {
                    SqlCommand cmd = new SqlCommand("GetReportingLine", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@empCode", empcode);
                    conn.Open();
                    dt.Load(cmd.ExecuteReader());
                    conn.Close();
                }
                var RptMgr = dt.Select("Level = 2").FirstOrDefault();
                if (RptMgr != null){
                    MgrInfo.EMPID = RptMgr["Employeenumber"].ToString();
                    MgrInfo.DISPLAYNAME = RptMgr["Firstname"].ToString() + " "+ RptMgr["Lastname"].ToString();
                    MgrInfo.EMAILID = RptMgr["Emailid"].ToString();
                    MgrInfo.DOMAINID = RptMgr["Usrid"].ToString();
                }
            }
            catch (Exception ex) {
            }
            return MgrInfo;
        }

        [WebMethod]
        public static string[] GetItems(string prefix)
        {
            List<string> customers = new List<string>();
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "Usp_Get_Searched_Items";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Location", UserLocation);
                    cmd.Parameters.AddWithValue("@SearchText", prefix);

                    //cmd.CommandText = "SELECT ID, ItemDescription FROM TblItemMaster WHERE IsActive = '1' AND ItemDescription like '%' + @SearchText + '%'";
                    //cmd.Parameters.AddWithValue("@SearchText", prefix);
                    cmd.Connection = conn;
                    conn.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            customers.Add(string.Format("{0}${1}", sdr["ItemDescription"], sdr["ID"]));
                        }
                    }
                    conn.Close();
                }
            }
            return customers.ToArray();

            //Testing code..
            //List<string> customers = new List<string>();
            //Foundation.ObjectHydrator.Hydrator<AutoCompleteData> hydrator = new Foundation.ObjectHydrator.Hydrator<AutoCompleteData>();
            //var q = hydrator.GetList(20).ToList();

            //foreach (AutoCompleteData item in q.ToList())
            //    customers.Add(item.ItemName);

            //return customers.ToArray();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtParticular.Text == "" || txtQty.Text == "" || txtQty.Text == "0")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.info('Please enter Particular and Quantity', 'Info-Stationery')", true);
            }
            else if (hdfItemID.Value == "0" || hdfItemID.Value == "") {
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Please select valid item from the list provided in system, Manual typed item will not be considered.','Warning-Stationery')", true);
                txtParticular.Text = "";
            }
            else
            {
                DataTable dtOrder = new DataTable();
                if (Session["tblOrder"] == null)
                {
                    //Add columns
                    dtOrder.Columns.Add(new DataColumn("Srno", typeof(Int32)));
                    dtOrder.Columns.Add(new DataColumn("ItemId", typeof(string)));
                    dtOrder.Columns.Add(new DataColumn("ItemName", typeof(string)));
                    dtOrder.Columns.Add(new DataColumn("Quantity", typeof(string)));

                    DataRow dr = dtOrder.NewRow();
                    dr["Srno"] = 1;
                    dr["ItemId"] = hdfItemID.Value;
                    dr["ItemName"] = txtParticular.Text.Trim();
                    dr["Quantity"] = txtQty.Text.Trim();

                    dtOrder.Rows.Add(dr);
                }
                else
                {
                    dtOrder = (DataTable)Session["tblOrder"];
                    DataRow dr = dtOrder.NewRow();
                    dr["Srno"] = dtOrder.Rows.Count + 1;
                    dr["ItemId"] = hdfItemID.Value;
                    dr["ItemName"] = txtParticular.Text.Trim();
                    dr["Quantity"] = txtQty.Text.Trim();

                    dtOrder.Rows.Add(dr);
                }

                Session["tblOrder"] = dtOrder;
                this.BindOrderGrid(dtOrder);

                hdfItemID.Value = string.Empty;
                txtParticular.Text = string.Empty;
                txtQty.Text = string.Empty;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (gvStationary2.Rows.Count <= 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Please Select atleast one item for requisition','Warning-Stationery')", true);
                return;
            }
            var dt = this.getItemInfofromGrid(gvStationary2);
            UserInfo ManagerInfo = new UserInfo();
            if (!(txtGrade.Text.Trim() == "S3" || txtGrade.Text.Trim() == "S4" || txtGrade.Text.Trim() == "DO" || txtGrade.Text.Trim() == "Director"))
            {
                var count = dt.Select("RequestedQty > " + 1 + " OR ItemName like '%cartridge%'").Count();
                if (count > 0)
                    ManagerInfo = this.GetReportingManager(Convert.ToInt64(txtEmployeeCode.Text.Trim()));
            }

            int RequestId = 0;
            string itemlist = string.Empty;
            string AdminContact = string.Empty;
            string MailToLink = string.Empty;
            string MailToLabel = string.Empty;
            string MailCC = string.Empty;

            UserInfo obj = (UserInfo)Session["UserInfo"];
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "InserStationaryRequest";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InitiatedBy", obj.DOMAINID);
                    cmd.Parameters.AddWithValue("@InitiatedEmailid", txtEMail.Text.Trim());
                    cmd.Parameters.AddWithValue("@RequestedDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ApplicantName", txtApplicantName.Text.Trim());
                    cmd.Parameters.AddWithValue("@EmployeeCode", txtEmployeeCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@Designation", txtDesignation.Text.Trim());
                    cmd.Parameters.AddWithValue("@Remark", "");
                    cmd.Parameters.AddWithValue("@ApprovedBy", "");
                    cmd.Parameters.AddWithValue("@ApprovedDate", "");
                    cmd.Parameters.AddWithValue("@ApproverRemark", "");
                    cmd.Parameters.AddWithValue("@Status", 1);
                    cmd.Parameters.AddWithValue("@Grade", txtGrade.Text.Trim());
                    cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                    cmd.Parameters.AddWithValue("@Company", txtCompany.Text.Trim());
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());
                    cmd.Parameters.AddWithValue("@MobileNo", txtMobileNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@ExtensionNo", txtExtensionNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Costcenter", txtCostCenter.Text.Trim());
                    cmd.Parameters.AddWithValue("@ManagerName", ManagerInfo.DISPLAYNAME);
                    cmd.Parameters.AddWithValue("@ManagerDomain", ManagerInfo.DOMAINID);
                    cmd.Connection = conn;
                    conn.Open();
                    RequestId = Convert.ToInt32(cmd.ExecuteScalar());

                    int i = 1;
                    foreach (DataRow dr in dt.Rows)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "InsertItemDetails";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RequestId", RequestId);
                        cmd.Parameters.AddWithValue("@ItemId", dr["ItemId"]);
                        cmd.Parameters.AddWithValue("@RequestedQty", dr["RequestedQty"]);
                        cmd.ExecuteNonQuery();
                        itemlist += "<tr><td>" + i + "</td><td>" + dr["ItemName"] + "</td><td>" + dr["RequestedQty"] + "</td></tr>";
                        i++;
                    }

                    //***
                    DataTable dtContact = new DataTable();
                    cmd.Parameters.Clear();
                    cmd.CommandText = "Usp_Get_AdminContact";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Location", txtLocation.Text.Trim());

                    dtContact.Load(cmd.ExecuteReader());
                    if (dtContact.Rows.Count > 0)
                    {
                        AdminContact = Convert.ToString(dtContact.Rows[0]["AdminContact"]);
                        MailToLink = Convert.ToString(dtContact.Rows[0]["MailToLink"]);
                        MailToLabel = Convert.ToString(dtContact.Rows[0]["MailToLabel"]);
                        MailCC = Convert.ToString(dtContact.Rows[0]["MailCC"]);
                    }
                    //***
                    conn.Close();
                }
            }
            
            if (RequestId > 0)
            {
                string bodyTxt = string.Empty;
                if (txtGrade.Text.Trim() == "S3" || txtGrade.Text.Trim() == "S4" || txtGrade.Text.Trim() == "DO" || txtGrade.Text.Trim() == "Director")
                    MailConfig.HighGradeApprovedBody(txtApplicantName.Text.Trim(), txtEMail.Text.Trim(), itemlist, AdminContact, MailToLink, MailToLabel, MailCC);
                else
                {
                    if (ManagerInfo.DOMAINID == null)
                        MailConfig.LowGradeApprovedBody(txtApplicantName.Text.Trim(), txtEMail.Text.Trim(), itemlist, AdminContact, MailToLink, MailToLabel, MailCC);
                    else
                        MailConfig.ApprovalLevelMail(txtApplicantName.Text, txtEMail.Text, ManagerInfo.DISPLAYNAME, ManagerInfo.EMAILID, itemlist, AdminContact, MailToLink, MailToLabel);
                }
            }

            ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.success('Request Raised Successfully','Success-Stationery')", true);
            Session["tblOrder"] = null;
            gvStationary2.DataSource = null;
            gvStationary2.DataBind();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ViewRequisition.aspx");
        }

        private void BindOrderGrid(DataTable dtOrder)
        {
            //Bind to gridview                
            gvStationary2.DataSource = dtOrder;
            gvStationary2.DataBind();
        }

        private void GetRequestItemInfo(long RequestId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString)) {
                SqlCommand cmd = new SqlCommand("Usp_Get_RequisitionIteminfo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            rptRequisitions.DataSource = dt;
            rptRequisitions.DataBind();
        }

        private DataTable getItemInfofromGrid(GridView gv)
        {
            DataTable dt = new DataTable();
            dt.Clear();
            dt.Columns.Add("ItemId", typeof(int));
            dt.Columns.Add("RequestedQty", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));

            foreach (GridViewRow gvRow in gvStationary2.Rows)
            {
                if (!((HiddenField)gvRow.FindControl("hdItemID")).Value.Equals("0") &&
                    !((Label)gvRow.FindControl("lblQty")).Text.Trim().Equals("0"))
                {
                    DataRow dr = dt.NewRow();
                    dr["ItemId"] = ((HiddenField)gvRow.FindControl("hdItemID")).Value;
                    dr["RequestedQty"] = ((Label)gvRow.FindControl("lblQty")).Text;
                    dr["ItemName"] = ((Label)gvRow.FindControl("lblItemName")).Text;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

    }

    public class ReqData
    {
        public int ID { get; set; }
        public int Qty { get; set; }
    }
}