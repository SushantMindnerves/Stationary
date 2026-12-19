using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace StationaryApp
{
    public static class MailConfig
    {
        static string mailTo = ConfigurationManager.AppSettings["MailTo"].ToString();
        static string mailcc = ConfigurationManager.AppSettings["MailCC"].ToString();
        public static bool sendMail(string subject, string body, string mailTO, string mailCC)
        {
            try
            {
                if(String.IsNullOrEmpty(subject))
                {
                    subject = ConfigurationManager.AppSettings["MailSubject"].ToString();
                }
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), "Corporate Stationery");
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i]).Trim());
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO).Trim());
                }

                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i]).Trim());
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC).Trim());
                }

                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void LowGradeApprovedBody(string Requester, string RequesterEmail, string gridBody, string adminContact,string MailToLink,string MailToLabel,string Mail_CC)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/EmailTemplate/LowGradeApproved.html")))
            {
                body = reader.ReadToEnd();
            }
            if (string.IsNullOrEmpty(Requester))
                Requester = "Sir";
            body = body.Replace("{Requester}", Requester);
            body = body.Replace("{ItemLists}", gridBody);
            body = body.Replace("{AdminContact}", adminContact);
            body = body.Replace("{MailToLink}","\"mailto:"+ MailToLink+"\"");
            body = body.Replace("{MailToLabel}", MailToLabel);

            sendMail(null, body, RequesterEmail, Mail_CC + "," + mailcc.ToString());
            //sendMail(null, body, mailTo.Trim(), mailcc.Trim());
        }

        public static void ApprovalLevelMail(string InitiatorName,string InitiatorEmail,string ManagerName,string ManagerEmail, string itemlist,
                                                string adminContact,string MailToLink,string MailToLabel)
        {
            DataTable dt = new DataTable();
            dt = GetEmailTemplate(1);
            if (dt.Rows.Count > 0){
                foreach (DataRow dr in dt.Rows) {
                    string htmlbody = dr["Body"].ToString();
                    htmlbody = htmlbody.Replace("#Initiator#", InitiatorName.Trim());
                    htmlbody = htmlbody.Replace("#Manager#", ManagerName.Trim());
                    htmlbody = htmlbody.Replace("#RequestItemTbl#", itemlist);
                    htmlbody = htmlbody.Replace("#AdminContact#", adminContact);
                    if (dr["Action"].ToString() == "Initiator")
                        sendMail(null, htmlbody, InitiatorEmail.Trim(), mailcc.Trim());
                    if (dr["Action"].ToString() == "Manager")
                        sendMail(null, htmlbody, ManagerEmail.Trim(), mailcc.Trim());
                }
            }
        }

        public static void ActionMailByManager(string Manager, long RequestId, bool IsApprove, string AdminContact, string MailToLink, string MailToLabel, string MailCC)
        {
            string itemlist = string.Empty;
            string action = string.Empty;
            DataTable dt = new DataTable();
            if (IsApprove)
            {
                action = "Approve";
                DataTable items = GetRequestItem(RequestId);
                int i = 1;
                foreach (DataRow item in items.Rows)
                {
                    itemlist += "<tr><td>" + i + "</td><td>" + item["ItemDescription"] + "</td><td>" + item["RequestedQty"] + "</td></tr>";
                    i++;
                }
            }
            else
                action = "Reject";
            dt = GetEmailTemplate(2, RequestId, action);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                string htmlbody = dr["Body"].ToString();
                htmlbody = htmlbody.Replace("#Initiator#", dr["ApplicantName"].ToString().Trim());
                htmlbody = htmlbody.Replace("#Manager#", Manager.Trim());
                htmlbody = htmlbody.Replace("#RequestItemTbl#", itemlist);
                htmlbody = htmlbody.Replace("#AdminContact#", AdminContact);
                htmlbody = htmlbody.Replace("#MailToLink#", "\"mailto:" + MailToLink + "\"");
                htmlbody = htmlbody.Replace("#MailToLabel#", MailToLabel);

                sendMail(null,htmlbody,dr["ApplicantEmail"].ToString().Trim(), mailcc.Trim());
                //sendMail(null, htmlbody, mailTo.Trim(), mailcc.Trim());
            }
        }

        public static void HighGradeApprovedBody(string Requester, string RequesterEmail, string itemList, string adminContact,string MailToLink,string MailToLabel, string Mail_CC)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/EmailTemplate/HighGradeApproved.html")))
            {
                body = reader.ReadToEnd();
            }
            if (string.IsNullOrEmpty(Requester))
                Requester = "Sir";
            body = body.Replace("{Requester}", Requester);
            body = body.Replace("{ItemLists}", itemList);
            body = body.Replace("{AdminContact}", adminContact);
            body = body.Replace("{MailToLink}", "\"mailto:" + MailToLink + "\"");
            body = body.Replace("{MailToLabel}", MailToLabel);
            //sendMail(null, body, mailTo.Trim(), mailcc.Trim());
            sendMail(null, body, RequesterEmail.Trim(), Mail_CC + "," + mailcc.Trim());
        }

        public static string StationeryIssuedBody(string Requester, string gridBody)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/EmailTemplate/StationeryIssued.html")))
            {
                body = reader.ReadToEnd();
            }
            if (string.IsNullOrEmpty(Requester))
                Requester = "Sir";
            body = body.Replace("{Requester}", Requester);
            body = body.Replace("{ItemLists}", gridBody);
            return body;
        }

        private static DataTable GetEmailTemplate(int level,long RequestId=0,string action=null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["constr"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Usp_Get_TblEmailTemplate", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Level", level);
                cmd.Parameters.AddWithValue("@RequestId", RequestId);
                cmd.Parameters.AddWithValue("@Action", action);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        private static DataTable GetRequestItem(long RequestId)
        {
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
            return dt;
        }
    }
}