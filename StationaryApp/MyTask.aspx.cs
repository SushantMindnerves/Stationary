using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StationaryApp
{
    public partial class MyTask : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //txtEndDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
                //txtStartDate.Text = DateTime.Today.AddDays(-7).ToString("dd/MM/yyyy");
                UserInfo userInfo = (UserInfo)Session["UserInfo"];
                this.FillRequistionList(userInfo.DOMAINID, null, null);
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            string id = (sender as Button).CommandArgument;
            UserInfo userInfo = (UserInfo)Session["UserInfo"];
            SiteMaster master = new SiteMaster();
            if (master.IsAdmin(userInfo.DOMAINID))
                Response.Redirect("~/ApproveRequistion.aspx?id=" + id);
            else
                Response.Redirect("~/RequestStationary.aspx?id=" + id);
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEndDate.Text.Trim()))
                txtEndDate.Text = DateTime.Today.ToString("yyyy/MM/dd");

            if (string.IsNullOrEmpty(txtStartDate.Text.Trim()))
                txtStartDate.Text = DateTime.Today.AddDays(-7).ToString("yyyy/MM/dd");

            //Validate dates
            if (Convert.ToDateTime(txtStartDate.Text) > Convert.ToDateTime(txtEndDate.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Start date must be less than end date','Warning - Stationery')", true);
                return;
            }
            UserInfo userInfo = (UserInfo)Session["UserInfo"];
            this.FillRequistionList(userInfo.DOMAINID, Convert.ToDateTime(txtStartDate.Text), Convert.ToDateTime(txtEndDate.Text));
        }
        [WebMethod]
        public static List<ItemInfo> GetRequestInfo(string RequestId)
        {
            List<ItemInfo> Items = new List<ItemInfo>();
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Usp_Get_RequisitionIteminfo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            if (dt.Rows.Count > 0) {
                foreach (DataRow dr in dt.Rows) {
                    ItemInfo Iinfo = new ItemInfo();
                    Iinfo.SrNo = Convert.ToInt32(dr["SrNo"]);
                    Iinfo.ItemDescription = dr["ItemDescription"].ToString();
                    Iinfo.ItemQty = Convert.ToInt32(dr["RequestedQty"]);
                    Items.Add(Iinfo);
                }
            }
            return Items;
        }

        [WebMethod]
        public static string ChangeStatus(long RequestId, bool IsApprove)
        {
            UserInfo userInfo = (UserInfo)HttpContext.Current.Session["UserInfo"];
            string result = string.Empty;
            int res = 0;
            string AdminContact = string.Empty;
            string MailToLink = string.Empty;
            string MailToLabel = string.Empty;
            string MailCC = string.Empty;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Usp_Upd_RequisitionRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@IsApprovedMgr", IsApprove);
                conn.Open();
                res = cmd.ExecuteNonQuery();

                //*********
                DataTable dtContact = new DataTable();
                cmd.Parameters.Clear();
                cmd.CommandText = "Usp_Get_AdminContact";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Location", Convert.ToString(HttpContext.Current.Session["UserLocation"]));

                dtContact.Load(cmd.ExecuteReader());
                if (dtContact.Rows.Count > 0)
                {
                    AdminContact = Convert.ToString(dtContact.Rows[0]["AdminContact"]);
                    MailToLink = Convert.ToString(dtContact.Rows[0]["MailToLink"]);
                    MailToLabel = Convert.ToString(dtContact.Rows[0]["MailToLabel"]);
                    MailCC = Convert.ToString(dtContact.Rows[0]["MailCC"]);
                }
                //*********

                conn.Close();
            }
            if (res > 0)
            {
                MailConfig.ActionMailByManager(userInfo.DISPLAYNAME, RequestId, IsApprove, AdminContact, MailToLink, MailToLabel, MailCC);
                result = "Success";
            }
            return result;
        }

        #region User Defined Methods
        private void FillRequistionList(string DomainId,DateTime? dtStart, DateTime? dtEndDate)
        {
            rptRequisitions.DataSource = null;
            rptRequisitions.DataBind();
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand("Usp_Get_PendingTask", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@StartDate", dtStart);
                    cmd.Parameters.AddWithValue("@EndDate", dtEndDate);
                    cmd.Parameters.AddWithValue("@DomainId", DomainId);
                    conn.Open();
                    dt.Load(cmd.ExecuteReader());
                    conn.Close();
                    rptRequisitions.DataSource = dt;
                    rptRequisitions.DataBind();
                }
            }
        }

        public class ItemInfo {
            public int SrNo { get; set; }
            public string ItemDescription { get; set; }
            public int ItemQty { get; set; }
        }
        #endregion
    }
}