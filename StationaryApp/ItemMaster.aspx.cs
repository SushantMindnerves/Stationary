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
    public partial class ItemMaster : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.BindItemMaster();
                ViewState["action"] = "add";
                hdfID.Value = "0";
                divMsg.Visible = false;
            }
        }

        protected void btnSave_OnClick(object sender, EventArgs e)
        {
            Int64 id = 0;
            int res = 0;
            try
            {
                if (ViewState["action"].ToString().Equals("edit"))
                {
                    id = Convert.ToInt64(hdfID.Value);
                }
                UserInfo obj = (UserInfo)Session["UserInfo"];
                using (SqlConnection conn = new SqlConnection())
                {
                    conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Usp_Ins_UpdTblItemMaster";
                        cmd.Parameters.AddWithValue("@ItemId", id);
                        cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@ItemDescription", txtItemDescription.Text.ToUpper());
                        cmd.Parameters.AddWithValue("@BusinessUnit", ddlBusinessUnit.SelectedItem.Text);
                        cmd.Parameters.AddWithValue("@IsActive", rbYes.Checked);
                        cmd.Parameters.AddWithValue("@IsReturnable", chkIsReturnable.Checked);
                        cmd.Parameters.AddWithValue("@Location", Convert.ToString(Session["UserLocation"]));
                        cmd.Parameters.AddWithValue("@DomainId", obj.DOMAINID);
                        cmd.Connection = conn;
                        conn.Open();
                        res = cmd.ExecuteNonQuery();
                        this.BindItemMaster();
                        //lblMessage.Text = "Item details saved successfully";
                        divMsg.Visible = true;
                    }
                }

                ClearFields();
                if(res > 0)
                {
                    if(id > 0)
                        ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.success('Stationery item info updated successfully','Success-Stationery')", true);
                    else
                        ClientScript.RegisterStartupScript(this.GetType(), "toastr_message", "toastr.success('Stationery item info added successfully','Success-Stationery')", true);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void ClearFields()
        {
            ViewState["action"] = "add";
            hdfID.Value = "0";
            txtItemCode.Text = string.Empty;
            txtItemDescription.Text = string.Empty;
            ddlBusinessUnit.SelectedIndex  = 0;
            rbYes.Checked = false; rbNo.Checked = true;
            chkIsReturnable.Checked = false;
        }

        protected void btnEdit_OnClick(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            txtItemCode.Text = (btn.FindControl("lblItemCode") as Label).Text.Trim();
            txtItemDescription.Text = (btn.FindControl("lblItemDescription") as Label).Text.Trim();
            ddlBusinessUnit.SelectedValue = (btn.FindControl("lblBusinessUnit") as Label).Text.Trim();
            rbYes.Checked = false; rbNo.Checked = false;
            if ((btn.FindControl("lblIsActive") as Label).Text.Trim().ToLower().Equals("yes"))
                rbYes.Checked = true;
            else
                rbNo.Checked = true;
            if ((btn.FindControl("lblIsReturnable") as Label).Text.Trim().ToLower().Equals("yes"))
                chkIsReturnable.Checked = true;
            else
                chkIsReturnable.Checked = false;
            ViewState["action"] = "edit";
            hdfID.Value = Convert.ToInt64(btn.CommandArgument).ToString();
        }

        private void BindItemMaster()
        {
            rptItemMaster.DataSource = null;
            rptItemMaster.DataBind();

            UserInfo obj = (UserInfo)Session["UserInfo"];

            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.CommandText = "Usp_Get_Items";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Location", Convert.ToString(Session["UserLocation"]));

                    #region "HardCode Query Commented on 20-02-2021"
                    //StringBuilder sql = new StringBuilder();
                    //sql.Append(" SELECT ID,ItemCode,ItemDescription,BusinessUnit,IsActive, IsRecoverable ");
                    //sql.Append(" FROM [dbo].[TblItemMaster] ");
                    //sql.Append(" ORDER BY ItemCode ");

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
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            rptItemMaster.DataSource = ds.Tables[0];
                            rptItemMaster.DataBind();
                        }
                    }
                }
            }
        }
    }

}