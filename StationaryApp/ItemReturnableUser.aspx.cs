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
    public partial class ItemReturnableUser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                this.FillReturnableUsers();
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            string DomainId = (sender as Button).CommandArgument;
            Response.Redirect("~/ReturnableItemsInfo.aspx?DomainId=" + DomainId);
        }

        private void FillReturnableUsers(string ApplicantDomain=null, string ApplicantName=null)
        {
            rptReturnableUser.DataSource = null;
            rptReturnableUser.DataBind();
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand("Usp_Get_ItemReturnableUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@DomainId", ApplicantDomain);
                    cmd.Parameters.AddWithValue("@ApplicantName", ApplicantName);
                    cmd.Parameters.AddWithValue("@Location", Convert.ToString(Session["UserLocation"]));
                    conn.Open();
                    dt.Load(cmd.ExecuteReader());
                    conn.Close();
                    rptReturnableUser.DataSource = dt;
                    rptReturnableUser.DataBind();
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            this.FillReturnableUsers(txtApplicantDomain.Text, txtApplicantName.Text);
        }
    }
}