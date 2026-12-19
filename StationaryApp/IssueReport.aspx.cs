using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StationaryApp
{
    public partial class IssueReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtEndDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
                txtStartDate.Text = DateTime.Today.AddDays(-7).ToString("dd/MM/yyyy");
                this.FillRequistionList(DateTime.Today.AddDays(-7), DateTime.Today);
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            string id = (sender as Button).CommandArgument;

            Response.Redirect("~/ApproveRequistion.aspx?id=" + id);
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
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Start date must be less than end date', 'Warning - Stationery')", true);
                return;
            }

            this.FillRequistionList(Convert.ToDateTime(txtStartDate.Text), Convert.ToDateTime(txtEndDate.Text));
        }

        #region User Defined Methods
        private void FillRequistionList(DateTime dtStart, DateTime dtEndDate)
        {
            rptIssueReport.DataSource = null;
            rptIssueReport.DataBind();           
            UserInfo obj = (UserInfo)Session["UserInfo"];
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "Usp_Get_Requisition_Report";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DomainId", obj.DOMAINID);
                    cmd.Parameters.AddWithValue("@StartDate", dtStart);
                    cmd.Parameters.AddWithValue("@EndDate", dtEndDate); //.AddDays(1)

                    cmd.Connection = conn;
                    conn.Open();
                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);

                    #region "HardCode Query Commented on 20-02-2021"
                    //StringBuilder sql = new StringBuilder();
                    //sql.Append(" SELECT A.Id AS ProcessID,A.EmployeeCode AS EmployeeID,A.ApplicantName AS FirstName,A.Company,A.Costcenter,A.Id AS IndentNo,B.ItemId As Particular,C.ItemCode,C.ItemDescription, A.RequestedDate As reqDate,B.ApprovedQty As Quantity,A.ApprovedBy AS IssuingAuthority ");
                    //sql.Append(" FROM [dbo].[TblStationaryRequests] A INNER JOIN	[dbo].[TblRequestDetails] B ON (A.Id = B.RequestId)  ");
                    //sql.Append(" INNER JOIN [dbo].[TblItemMaster] C ON (B.ItemId = C.Id) ");
                    //sql.Append(" WHERE ISNULL(B.ApprovedQty,0) > 0 AND ISNULL(A.[IsApproved],0) = 1 AND CONVERT(VARCHAR,A.REQUESTEDDATE,112) BETWEEN '" + dtStart.ToString("yyyyMMdd") + "' AND '" + dtEndDate.ToString("yyyyMMdd") + "'");
                    //sql.Append(" ORDER BY A.ID ");

                    //cmd.CommandText = sql.ToString();
                    //cmd.CommandType = CommandType.Text;
                    //cmd.Connection = conn;
                    //conn.Open();

                    //DataSet ds = new DataSet();
                    //SqlDataAdapter da = new SqlDataAdapter(cmd);
                    //da.Fill(ds);
                    #endregion

                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            rptIssueReport.DataSource = ds.Tables[0];
                            rptIssueReport.DataBind();
                        }
                    }
                }
            }
        }
        #endregion

    }
}
