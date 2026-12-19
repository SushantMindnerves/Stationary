using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StationaryApp
{
    public partial class ReturnableItemsInfo : System.Web.UI.Page
    {
        public bool IsAdmin = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserInfo"] != null)
            {
                UserInfo obj = (UserInfo)Session["UserInfo"];
                var DomainId = obj.DOMAINID;
                if (Request.QueryString["DomainId"] != null)
                {
                    DomainId = Request.QueryString["DomainId"].ToString();
                    IsAdmin = true;
                }
                if (!Page.IsPostBack)
                {
                    this.ShowReturnableItemInfo(DomainId);
                }
            }
        }
        #region Common function
        private void ShowReturnableItemInfo(string DomainId) {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString)) {
                SqlCommand cmd = new SqlCommand("Usp_Get_ReturnableItemsInfo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", DomainId);
                cmd.Parameters.AddWithValue("@Location", Convert.ToString(Session["UserLocation"]));
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }

            rptReturnable.DataSource = dt;
            rptReturnable.DataBind();
        }
        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int res = 0;
            int qtyTotal = 0;
            foreach (RepeaterItem item in rptReturnable.Items)
            {
                int qty = (string.IsNullOrEmpty((item.FindControl("txtReturnQty") as TextBox).Text.Trim()) ? 0 : int.Parse((item.FindControl("txtReturnQty") as TextBox).Text.Trim()));
                qtyTotal += qty;
            }

            if (qtyTotal <= 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.warning('Please Enter Return Quantity','Success-Stationery')", true);
                return;
            }

            UserInfo obj = (UserInfo)Session["UserInfo"];
            foreach (RepeaterItem item in rptReturnable.Items)
            {
                var IsReturn = (item.FindControl("chkIsReturn") as CheckBox).Checked;
                if (IsReturn)
                {
                    var RequestId = (item.FindControl("hdfRequestItemId") as HiddenField).Value;
                    var ReturnQty = (item.FindControl("txtReturnQty") as TextBox).Text;

                    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString))
                    {
                        SqlCommand cmd = new SqlCommand("Usp_Ins_ReturnableItem", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@ReturnItemId", RequestId);
                        cmd.Parameters.AddWithValue("@ReturnQty", ReturnQty);
                        cmd.Parameters.AddWithValue("@ActionBy", obj.DOMAINID);
                        conn.Open();
                        res += cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
            }
            if (res > 0)
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.success('Item Returned Successfully','Success-Stationery')", true);
            else
                ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.info('Item not Returned.','Info-Stationery')", true);
            this.ShowReturnableItemInfo(Request.QueryString["DomainId"].ToString());
        }
    }
}