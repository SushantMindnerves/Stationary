using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

namespace StationaryApp
{
    public partial class UpdateEMP_SAPDetails : System.Web.UI.Page
    {
        Stationary_Main ObjMainCLS = new Stationary_Main();
        protected void Page_Load(object sender, EventArgs e)
        {

            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.Append(" select id,InitiatedEmailid,InitiatedBy from [dbo].[TblStationaryRequests] where EmployeeCode like '' and Costcenter like '' ");

                    cmd.CommandText = sql.ToString();
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    conn.Open();

                    DataSet ds = new DataSet();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);

                    foreach (DataRow item in ds.Tables[0].Rows)
                    {
                        string id = "", InitiatedEmailid = "", InitiatedBy = "";

                        id = item["id"].ToString();
                        InitiatedEmailid = item["InitiatedEmailid"].ToString();
                        InitiatedBy = item["InitiatedBy"].ToString();


                        GetSAPEMPData(InitiatedEmailid, InitiatedBy, id);

                    }
                }
            }

        }

        protected void GetSAPEMPData(string Email, string DomainId, string id)
        {
            try
            {
                string designation = "", department = "", costCenter = "", employeeCode = "", applicantName = "", companyName = "", grade = "", location = "", mobileNo = ""; ;

                UserInfo obj = (UserInfo)Session["UserInfo"];
                using (SqlConnection connn = new SqlConnection())
                {

                    connn.ConnectionString = ConfigurationManager.ConnectionStrings["AuthenticateConnectionString"].ConnectionString;
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "GetEmployeeBasic";
                        cmd.Parameters.Add("@emailId", SqlDbType.VarChar, 100).Value = Email;
                        cmd.Connection = connn;
                        connn.Open();

                        DataSet ds = new DataSet();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);

                        if (ds != null)
                        {
                            DataTable dtEmp = new DataTable();
                            dtEmp = ds.Tables[0];
                            {
                                DataRow dr = dtEmp.Rows[0];
                                designation = Convert.ToString(dr["Designation"]);
                                department = Convert.ToString(dr["DeptName"]);
                                costCenter = Convert.ToString(dr["CostCenterCode"]);
                                employeeCode = Convert.ToString(dr["EmpCode"]);
                                applicantName = Convert.ToString(dr["EmpName"]);
                                companyName = Convert.ToString(dr["CompanyName"]);
                                grade = Convert.ToString(dr["EmpGrade"]);
                                location = Convert.ToString(dr["EmpLocation"]);
                                mobileNo = Convert.ToString(dr["MobileNo"]);
                            }
                        }
                    }

                    using (SqlConnection conn = new SqlConnection())
                    {
                        conn.ConnectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

                        using (SqlCommand cmd = new SqlCommand())
                        {
                            string sql = "update [TblStationaryRequests] set ApplicantName = '" + applicantName + "', EmployeeCode = '" + employeeCode + "', designation = '" + designation + "', Grade = '" + grade + "', Department = '" + department + "',Company = '" + companyName + "', Location = '" + location + "',MobileNo = '" + mobileNo + "', Costcenter ='" + costCenter + "' where id = " + id;
                            cmd.CommandType = CommandType.Text;
                            cmd.CommandText = sql;
                            cmd.Connection = conn;
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            finally
            {
            }
        }
    }
}