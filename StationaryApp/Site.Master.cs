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
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserInfo"] == null)
            {
                Response.Redirect("~/login");
            }

            divForAdmin.Visible = false;
            UserInfo userInfo = (UserInfo) Session["UserInfo"];
            if (this.IsAdmin(userInfo.DOMAINID))
                divForAdmin.Visible = true;
            else
                divForUser.Visible = true;
        }

        internal bool IsAdmin(string domainID)
        {
            bool flag = false;

            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.Append(" SELECT EmployeeCode FROM TblEmployeeMaster WHERE EmployeeCode = '" + domainID  + "'");

                    cmd.CommandText = sql.ToString();
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    conn.Open();

                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);

                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            flag = true;
                        }
                    }
                }
            }

            return flag;
        }

    }
}