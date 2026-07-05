using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class StudentPaymentService : IStudentPaymentService
    {
        public async Task<int> AddPyment(StudentPaymentDto payment)
        {
            int cnt = 0;
                using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@RegistrationId",payment.RegistrationId);
                cmd.Parameters.AddWithValue("@PaymentDate",payment.PaymentDate);
                cmd.Parameters.AddWithValue("@PaymentAmount",payment.PaymentAmount);
                cmd.Parameters.AddWithValue("@PaymentFor",payment.PaymentFor);
                cmd.Parameters.AddWithValue("@PaymentMode",payment.PaymentMode);
                cmd.Parameters.AddWithValue("@PaymentDescription",payment.PaymentDescription);
                cmd.Parameters.AddWithValue("@EmployeeId",payment.EmployeeId);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
                return cnt;
               
        }

        public async Task<int> DeletePyment(int paymentid)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@PaymentId", paymentid);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<StudentPaymentDto>> GetAllPyment()
        {
            List<StudentPaymentDto> lst = new List<StudentPaymentDto>();
            using (SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open() ;
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int pid = Convert.ToInt32(dr["PaymentId"].ToString());
                    int rid = Convert.ToInt32(dr["RegistrationId"].ToString() );
                    DateTime pdate = Convert.ToDateTime(dr["PaymentDate"].ToString());
                    float pamount = (float)Convert.ToDouble(dr["PaymentAmount"].ToString());
                    string pfor = dr["PaymentFor"].ToString();
                    string pmode = dr["PaymentMode"].ToString();
                    string pdescription = dr["PaymentDescription"].ToString();
                    int sid = Convert.ToInt32(dr["StudentId"].ToString());
                    string sname = dr["StudentName"].ToString();
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();

                    StudentPaymentDto st=new StudentPaymentDto() 
                    { 
                    PaymentId=pid,
                    RegistrationId=rid,
                    PaymentDate=pdate,
                    PaymentAmount=pamount,
                    PaymentFor=pfor,
                    PaymentMode=pmode,
                    PaymentDescription=pdescription,
                    StudentId=sid,
                    StudentName=sname,
                    EmployeeId=eid,
                    EmployeeName=ename

                    };
                    lst.Add(st);
                }
            }
            return lst;
        }

        public async Task<StudentPaymentDto> GetByIdStudent(int payment)
        {
            StudentPaymentDto st=null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@PaymentId", payment);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int pid = Convert.ToInt32(dr["PaymentId"].ToString());
                    int rid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    DateTime pdate = Convert.ToDateTime(dr["PaymentDate"].ToString());
                    float pamount = (float)Convert.ToDouble(dr["PaymentAmount"].ToString());
                    string pfor = dr["PaymentFor"].ToString();
                    string pmode = dr["PaymentMode"].ToString();
                    string pdescription = dr["PaymentDescription"].ToString();
                    int sid = Convert.ToInt32(dr["StudentId"].ToString());
                    string sname = dr["StudentName"].ToString();
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();

                     st = new StudentPaymentDto()
                    {
                        PaymentId = pid,
                        RegistrationId = rid,
                        PaymentDate = pdate,
                        PaymentAmount = pamount,
                        PaymentFor = pfor,
                        PaymentMode = pmode,
                        PaymentDescription = pdescription,
                        StudentId = sid,
                        StudentName = sname,
                        EmployeeId = eid,
                        EmployeeName = ename

                    };
                    
                }
            }
            return st;
        }

        public async Task<List<StudentPaymentDto>> GetDeletePyement()
        {
            List<StudentPaymentDto> lst = new List<StudentPaymentDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int pid = Convert.ToInt32(dr["PaymentId"].ToString());
                    int rid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    DateTime pdate = Convert.ToDateTime(dr["PaymentDate"].ToString());
                    float pamount = (float)Convert.ToDouble(dr["PaymentAmount"].ToString());
                    string pfor = dr["PaymentFor"].ToString();
                    string pmode = dr["PaymentMode"].ToString();
                    string pdescription = dr["PaymentDescription"].ToString();
                    int sid = Convert.ToInt32(dr["StudentId"].ToString());
                    string sname = dr["StudentName"].ToString();
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();

                    StudentPaymentDto st = new StudentPaymentDto()
                    {
                        PaymentId = pid,
                        RegistrationId = rid,
                        PaymentDate = pdate,
                        PaymentAmount = pamount,
                        PaymentFor = pfor,
                        PaymentMode = pmode,
                        PaymentDescription = pdescription,
                        StudentId = sid,
                        StudentName = sname,
                        EmployeeId = eid,
                        EmployeeName = ename

                    };
                    lst.Add(st);
                }
            }
            return lst;
        }

        public async Task<int> RestorePyment(int paymentid)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@PaymentId", paymentid);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdatePyment(StudentPaymentDto payment)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentPayments", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@PaymentId", payment.PaymentId);
                cmd.Parameters.AddWithValue("@RegistrationId", payment.RegistrationId);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                cmd.Parameters.AddWithValue("@PaymentAmount", payment.PaymentAmount);
                cmd.Parameters.AddWithValue("@PaymentFor", payment.PaymentFor);
                cmd.Parameters.AddWithValue("@PaymentMode", payment.PaymentMode);
                cmd.Parameters.AddWithValue("@PaymentDescription", payment.PaymentDescription);
                cmd.Parameters.AddWithValue("@EmployeeId", payment.EmployeeId);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }
    }
}
