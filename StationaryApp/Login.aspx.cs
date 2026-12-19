using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.DirectoryServices;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Threading;
using System.Security.Principal;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Text;

namespace StationaryApp
{
    public partial class Login : System.Web.UI.Page
    {
       // private HttpClient _client;
        //The URL of the WEB API Service - CommonRestUrl
        private string _url = "http://localhost/commonServices/";
        //ConfigurationManager.AppSettings["CommonRestUrl"].ToString();
        
        protected void Page_Load(object sender, EventArgs e)
        {
            //_client = new HttpClient();
            //_client.BaseAddress = new Uri(_url);
            //_client.DefaultRequestHeaders.Accept.Clear();
            //_client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            if (ValidateUser(txtUsername.Text, txtPassword.Text))
            {
                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(txtUsername.Text), new string[0]);
                System.Web.HttpContext.Current.User = new GenericPrincipal(new GenericIdentity(txtUsername.Text), new string[0]);

                UserInfo userInfo = (UserInfo) Session["UserInfo"];
                //***********
                //Session["UserInfo"] = usInfo;

                using (SqlConnection conn = new SqlConnection())
                {
                    conn.ConnectionString = ConfigurationManager.ConnectionStrings["AuthenticateConnectionString"].ConnectionString;
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "GetEmployeeBasic";
                        cmd.Parameters.Add("@domainId", SqlDbType.VarChar, 100).Value = userInfo.DOMAINID;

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

                                Session["UserLocation"] = Convert.ToString(dr["EmpLocation"]);
                            }
                        }
                    }
                    conn.Close();
                }

                //**********
                if (this.IsAdmin(userInfo.DOMAINID))
                   Response.Redirect("~/ViewRequisition.aspx");
                else
                    Response.Redirect("~/RequestStationary.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid user Name or Password ";
            }
        }

        public bool ValidateUser(string UserName, string Password)
        {
            try
            {
                string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                DirectorySearcher mySearcher;
                SearchResult resEnt;
                string ADUserAccess = UserName;
                string SecurityPwd = Password;
                if (ConfigurationManager.AppSettings["MasterPwd"].ToString().Equals(Password))
                {
                    ADUserAccess = ConfigurationManager.AppSettings["LDAPUSer"].ToString();
                    SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                }
                DirectoryEntry de = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd,
                    AuthenticationTypes.Secure);
                mySearcher = new DirectorySearcher(de);

                string adFilter = "(sAMAccountName=" + UserName + ")";
                mySearcher.Filter = adFilter;
                resEnt = mySearcher.FindOne();
                ResultPropertyValueCollection mailvalue = resEnt.Properties["mail"];
               
                string mail = "";
                if (mailvalue.Count > 0)
                {
                    foreach (object r in mailvalue)
                    {
                        mail = r.ToString();
                    }
                }
                
                UserInfo usInfo = null;
                if (GetProperty(resEnt, "mail").Length > 0)
                {
                    usInfo = new UserInfo()
                    {
                        DOMAINID = GetProperty(resEnt, "sAMAccountName"),
                        DISPLAYNAME = GetProperty(resEnt, "displayName"),
                        COMPANY = GetProperty(resEnt, "company"),
                        TITLE = GetProperty(resEnt, "title"),
                        EMAILID = GetProperty(resEnt, "mail"),
                        PHONENO = GetProperty(resEnt, "telephoneNumber")
                    };
                    Session["UserInfo"] = usInfo;
                    return true;
                }                
                              
                return true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
                return false;
            }
        }

        public static string GetProperty(SearchResult searchResult, string PropertyName)
        {
            if (searchResult.Properties.Contains(PropertyName) && searchResult.Properties[PropertyName].Count > 0)
                return searchResult.Properties[PropertyName][0].ToString();
            else
                return string.Empty;
        }

        private bool IsAdmin(string domainID)
        {
            bool flag = false;

            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.Append(" SELECT EmployeeCode FROM TblEmployeeMaster WHERE EmployeeCode = '" + domainID + "'");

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
