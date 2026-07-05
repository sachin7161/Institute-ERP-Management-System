using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
//using System.Net.Mail;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class ExtraServices : IExtraServices
    {
        EmailSettingDto _Setting;
        public ExtraServices(IOptions<EmailSettingDto> settings)
        {
            _Setting = settings.Value;
        }
        public async Task<string> GenerateOtp(int size)
        {
            string data = "0123456789";
            string otp = "";
            Random r = new Random();
            for (int i = 1; i <= size; i++)
            {
                int p = r.Next(0, data.Length - 1);
                otp += data[p];
            }
            return otp;
        }

        public async Task<string> GeneratePassword(int size)
        {
            string data = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789@#$";
            string password = "";
            Random r = new Random();
            for (int i = 1; i <= size; i++)
            {

                int p = r.Next(0, data.Length - 1);
                password += data[p];

            }
            return password;
        }

        public async Task SendMail(EmailDto email)
        {

            MailboxAddress fromMail;
            
            fromMail = new MailboxAddress(_Setting.EmployeeName, _Setting.EmailAddress);
           
            MailboxAddress toMail;
           
            toMail = new MailboxAddress(email.EmployeeName, email.EmailAddress);
            MimeMessage message = new MimeMessage();
            message.From.Add(fromMail);
            message.To.Add(toMail);

            message.Subject = email.Subject;
            
            BodyBuilder body = new BodyBuilder();

            body.HtmlBody = email.Message;

            message.Body = body.ToMessageBody();

                SmtpClient smtp = new SmtpClient();
                smtp.Connect(_Setting.Host, _Setting.Port, _Setting.UseSSL);
                smtp.Authenticate(_Setting.EmailAddress, _Setting.Password);
                smtp.Send(message);
                smtp.Disconnect(true);
                smtp.Dispose();

        }

        public async Task<string> GenerateEmployeeCode()
        {
            
            int year = DateTime.Now.Year;

           
            string code =
                "EMP" + year + "001";

            using (SqlConnection con =
                new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd =
                    new SqlCommand(

                        "select top 1 EmployeeCode " +
                        "from tblEmployees " +
                        "where EmployeeCode like @code " +
                        "order by EmployeeId desc",

                        con);

                cmd.Parameters.AddWithValue("@code","EMP" + year + "%");

                object result = await cmd.ExecuteScalarAsync();

                if (result != null)
                {
                    string lastCode =result.ToString();


                    string numberPart =lastCode.Substring(7);

                    int number =Convert.ToInt32(numberPart);
                    number++;

                    code ="EMP" +year + number.ToString("D3");
                }
            }

            return code;
        }
    }
}