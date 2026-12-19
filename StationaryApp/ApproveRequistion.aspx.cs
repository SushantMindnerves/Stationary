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
    public partial class ApproveRequistion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int id = 0;
                    int.TryParse(Request.QueryString["id"].ToString(), out id);

                    this.ShowRequistionDetails(id);
                }
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            long ReqId=0;
            int qtyTotal = 0;
            string mailgrid = string.Empty;
            foreach (RepeaterItem item in rptRequisitions.Items)
            {
                int qty = (string.IsNullOrEmpty((item.FindControl("txtApprovedQty") as TextBox).Text.Trim()) ? 0 : int.Parse((item.FindControl("txtApprovedQty") as TextBox).Text.Trim()) );
                    qtyTotal += qty;
                ReqId = Convert.ToInt64((item.FindControl("hdfRequestId") as HiddenField).Value);
            }

            if (qtyTotal <= 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Enter quantity to approve','Warning - Stationery')", true);
                return;
            }

            UserInfo obj = (UserInfo)Session["UserInfo"];
            foreach (RepeaterItem item in rptRequisitions.Items)
            {
                using (SqlConnection conn = new SqlConnection())
                {
                    conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        string id = (item.FindControl("hdfID") as HiddenField).Value;
                        string requestId = (item.FindControl("hdfRequestId") as HiddenField).Value;
                        string approvedQty = (item.FindControl("txtApprovedQty") as TextBox).Text;
                        string remarks = (item.FindControl("txtRemarks") as TextBox).Text;

                        cmd.CommandText = "Usp_Upd_Requisition_Approve";
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        cmd.Parameters.AddWithValue("@ApprovedQnty", approvedQty);
                        cmd.Parameters.AddWithValue("@Remarks", remarks);
                        cmd.Parameters.AddWithValue("@DetailsId", id);
                        cmd.Parameters.AddWithValue("@RequestId", requestId);
                        cmd.Parameters.AddWithValue("@DomainId", obj.DOMAINID);

                        #region "HardCode Query Commented on 20-02-2021"
                        //StringBuilder sql = new StringBuilder();

                        //sql.Append(" UPDATE TblRequestDetails ");
                        //sql.Append(" SET ApprovedQty = " +  (string.IsNullOrEmpty(approvedQty) ? "0" : approvedQty));
                        //sql.Append(", Remarks = '" + (item.FindControl("txtRemarks") as TextBox).Text + "'");
                        //sql.Append(" WHERE ID = " + id);

                        //sql.Append("; UPDATE TblStationaryRequests ");
                        //sql.Append(" SET IsApproved = '1'");
                        //sql.Append(" , ApprovedBy = '" + (Session["UserInfo"] as StationaryApp.UserInfo).DOMAINID + "'");
                        //sql.Append(" , ApprovedDate = GETDATE()");
                        //sql.Append(" WHERE ID = " + requestId);

                        //cmd.CommandText = sql.ToString();
                        //cmd.CommandType = CommandType.Text;
                        #endregion

                        cmd.Connection = conn;
                        conn.Open();

                        cmd.ExecuteNonQuery();
                    }
                }
                mailgrid += "<tr><td>" + ((Label)item.FindControl("lblSrNo")).Text + "</td><td>" + ((Label)item.FindControl("lblItemDesc")).Text + "</td><td>" + ((Label)item.FindControl("lblRequestedQty")).Text + "</td><td>" + ((TextBox)item.FindControl("txtApprovedQty")).Text + "</td><td>" + ((TextBox)item.FindControl("txtRemarks")).Text + "</td></tr>";
            }
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ToString()))
            {
                SqlCommand cmd = new SqlCommand("Usp_Get_TblStationaryRequests", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@RequestId", ReqId);
                con.Open();
                dt.Load(cmd.ExecuteReader());
                con.Close();
            }
            if (dt.Rows.Count > 0)
            {
                string bodyTxt = MailConfig.StationeryIssuedBody(dt.Rows[0]["ApplicantName"].ToString(), mailgrid);
                MailConfig.sendMail(null, bodyTxt, dt.Rows[0]["InitiatedEmailid"].ToString(), ConfigurationManager.AppSettings["MailCC"].ToString().Trim());
                //MailConfig.sendMail(null, bodyTxt, ConfigurationManager.AppSettings["MailTo"].ToString(), ConfigurationManager.AppSettings["MailCC"].ToString());
            }

            ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.success('Stationery material is issued successfully','Success - Stationery');window.location='ViewRequisition.aspx';", true);         
        }

        private void ShowRequistionDetails(int id)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "Usp_Get_Requisition_Details";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RequestID", id);

                    #region "HardCode query Commented on 20-02-2021"
                    //StringBuilder sql = new StringBuilder();
                    //sql.Append(" SELECT ROW_NUMBER() OVER (ORDER BY ID) SrNo, Id,InitiatedBy,InitiatedEmailid,RequestedDate,ApplicantName,EmployeeCode,Designation,Remark,ApprovedBy,ApprovedDate,ApproverRemark,[Status],Grade,Department,Company,[Location],MobileNo,ExtensionNo,Costcenter,ISNULL(IsApproved,0) AS IsApproved ");
                    //sql.Append(" FROM [DBO].[TBLSTATIONARYREQUESTS]  ");
                    //sql.Append(" WHERE ID = " + id.ToString());
                    //sql.Append(" ORDER BY ID; ");

                    //sql.Append(" SELECT ROW_NUMBER() OVER (ORDER BY A.ID) SrNo,A.Id, A.RequestId, A.ItemId, A.RequestedQty, A.ApprovedQty,A.Remarks, B.ItemDescription ");
                    //sql.Append(" FROM [dbo].[TblRequestDetails] A INNER JOIN [dbo].[TblItemMaster] B ON (A.ItemId = B.Id) ");
                    //sql.Append(" WHERE A.RequestId = " + id.ToString());

                    //cmd.CommandText = sql.ToString();
                    //cmd.CommandType = CommandType.Text;
                    #endregion

                    cmd.Connection = conn;
                    conn.Open();

                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);

                    if (ds != null)
                    {
                        //Show Requistion Master
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            txtDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["RequestedDate"]).ToString("dd.MM.yyyy");
                            txtApplicantName.Text = ds.Tables[0].Rows[0]["ApplicantName"].ToString();
                            txtEmployeeCode.Text = ds.Tables[0].Rows[0]["EmployeeCode"].ToString();
                            txtDesignation.Text = ds.Tables[0].Rows[0]["Designation"].ToString();
                            txtGrade.Text = ds.Tables[0].Rows[0]["Grade"].ToString();
                            txtDepartment.Text = ds.Tables[0].Rows[0]["Department"].ToString();
                            txtCompany.Text = ds.Tables[0].Rows[0]["Company"].ToString();
                            txtLocation.Text = ds.Tables[0].Rows[0]["Location"].ToString();
                            txtEMail.Text = ds.Tables[0].Rows[0]["InitiatedEmailid"].ToString();
                            txtMobileNo.Text = ds.Tables[0].Rows[0]["MobileNo"].ToString();
                            txtExtensionNo.Text = ds.Tables[0].Rows[0]["ExtensionNo"].ToString();
                            txtCostCenter.Text = ds.Tables[0].Rows[0]["Costcenter"].ToString();
                        }
                        //Show Requistion Details
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            rptRequisitions.DataSource = ds.Tables[1];
                            rptRequisitions.DataBind();

                            //Disable textbox and approve button if Request is approved..
                            if (ds.Tables[0].Rows[0]["IsApproved"].ToString().ToLower().Equals("true"))
                            {
                                btnApprove.Attributes["disabled"] = "disabled";

                                foreach (RepeaterItem item in rptRequisitions.Items)
                                {
                                    (item.FindControl("txtApprovedQty") as TextBox).Attributes["disabled"] = "disabled";
                                    (item.FindControl("txtRemarks") as TextBox).Attributes["disabled"] = "disabled";
                                }
                            }
                        }
                    }

                }
            }
        }        
    }
}