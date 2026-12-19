using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Text;
using System.Security.Policy;

namespace StationaryApp
{
    public partial class ViewRequisition : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtEndDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
                txtStartDate.Text = DateTime.Today.AddDays(-7).ToString("dd/MM/yyyy");
                UserInfo userInfo = (UserInfo)Session["UserInfo"];
                this.FillRequistionList(DateTime.Today.AddDays(-7), DateTime.Today, userInfo.DOMAINID);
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
                Response.Redirect("~/RequestStationary.aspx?id="+ id);
            //Response.Redirect("~/ApproveRequistion.aspx?id=" + id);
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
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Start date must be less than end date','Warning-Stationery')", true);
                return;
            }
            UserInfo userInfo = (UserInfo)Session["UserInfo"];
            this.FillRequistionList(Convert.ToDateTime(txtStartDate.Text) , Convert.ToDateTime(txtEndDate.Text),userInfo.DOMAINID);
        }        

        #region User Defined Methods
        private void FillRequistionList(DateTime dtStart, DateTime dtEndDate, string DomainId)
        {
            rptRequisitions.DataSource = null;
            rptRequisitions.DataBind();
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand("Usp_Get_Requisition", conn))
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
                    //StringBuilder sql = new StringBuilder();
                    //sql.Append(" SELECT ROW_NUMBER() OVER (ORDER BY A.ID DESC) SrNo, A.Id,A.InitiatedBy,A.InitiatedEmailid,A.RequestedDate,A.ApplicantName,A.EmployeeCode,A.Designation,A.Remark,A.ApprovedBy,A.ApprovedDate,A.ApproverRemark,A.[Status],A.Grade,A.Department,A.Company,A.[Location],A.MobileNo,A.ExtensionNo,A.Costcenter ");
                    //sql.Append(" FROM [DBO].[TBLSTATIONARYREQUESTS] A ");
                    //sql.Append(" WHERE CONVERT(VARCHAR,A.REQUESTEDDATE,112) BETWEEN '"+ dtStart.ToString("yyyyMMdd") + "' AND '" + dtEndDate.ToString("yyyyMMdd") + "'");
                    //sql.Append(" AND A.ID IN (SELECT REQUESTID FROM [dbo].[TblRequestDetails]) ");
                    //sql.Append(" ORDER BY A.ID ");

                    //cmd.CommandText = sql.ToString();
                    //cmd.CommandType = CommandType.Text;
                    //cmd.Connection = conn;
                    //conn.Open();

                    //DataSet ds = new DataSet();
                    //SqlDataAdapter da = new SqlDataAdapter(cmd);
                    //da.Fill(ds);

                    //if (ds != null)
                    //{
                    //    if (ds.Tables[0].Rows.Count > 0)
                    //    {
                    //        rptRequisitions.DataSource = ds.Tables[0];
                    //        rptRequisitions.DataBind();
                    //    }
                    //}

                }
            }
        }
        #endregion

    }
}