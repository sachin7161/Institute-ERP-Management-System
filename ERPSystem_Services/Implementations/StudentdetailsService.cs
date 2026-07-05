using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class StudentdetailsService : IStudentdetailsService
    {
        public async Task<int> AddStudentDetails(StudentDetailDto sdetails)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "Insert");
                cmd.Parameters.AddWithValue("@StudentName", sdetails.StudentName);
                cmd.Parameters.AddWithValue("@Gender", sdetails.Gender);
                cmd.Parameters.AddWithValue("@EmailAddress", sdetails.EmailAddress);
                cmd.Parameters.AddWithValue("@MobileNumber", sdetails.MobileNumber);
                cmd.Parameters.AddWithValue("@BirthDate", sdetails.BirthDate);
                cmd.Parameters.AddWithValue("@AlternateNumber", sdetails.AlternateNumber);
                cmd.Parameters.AddWithValue("@ParentName", sdetails.ParentName);
                cmd.Parameters.AddWithValue("@ParentMobileNumber", sdetails.ParentMobileNumber);
                cmd.Parameters.AddWithValue("@CityId", sdetails.CityId);
                cmd.Parameters.AddWithValue("@PermenantIdentitficationNumber", sdetails.PermenantIdentitficationNumber);
                cmd.Parameters.AddWithValue("@Password", sdetails.Password);
                cmd.Parameters.AddWithValue("@BranchId", sdetails.BranchId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteStudentDetails(int studentId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@StudentId",studentId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<StudentDetailDto>> GetAllStudentDetails()
        {
            List<StudentDetailDto> lst = new List<StudentDetailDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr= await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int studentid = Convert.ToInt32(dr["StudentId"].ToString());
                    string studentname = dr["StudentName"].ToString();
                    string Gender = dr["Gender"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime Birthdate = Convert.ToDateTime(dr["Birthdate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    string ParentName = dr["PArentName"].ToString();
                    string ParentMobileNumber = dr["ParentMobileNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    int BranchId = Convert.ToInt32(dr["BRanchId"].ToString());
                    string BranchName = dr["BranchName"].ToString() ;
                    string pinumber = dr["PermenantIdentitficationNumber"].ToString();

                    StudentDetailDto student = new StudentDetailDto()
                    {
                        StudentId = studentid,
                        StudentName=studentname,
                        Gender=Gender,
                        EmailAddress=EmailAddress,
                        MobileNumber=MobileNumber,
                        BirthDate=Birthdate,
                        AlternateNumber=AlternateNumber,
                        ParentName=ParentName,
                        ParentMobileNumber=ParentMobileNumber,
                        CityId=CityId,
                        CityName=CityName,
                        BranchId=BranchId,
                        PermenantIdentitficationNumber=pinumber,
                        BranchName=BranchName

                    };
                    lst.Add(student);
                }
            }
            return lst;
        }

        public async Task<StudentDetailDto> GetByIdStudentDetails(int studentid)
        {
            StudentDetailDto st = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@StudentId", studentid);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int sid = Convert.ToInt32(dr["StudentId"].ToString());
                    string studentname = dr["StudentName"].ToString();
                    string Gender = dr["Gender"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime Birthdate = Convert.ToDateTime(dr["Birthdate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    string ParentName = dr["PArentName"].ToString();
                    string ParentMobileNumber = dr["ParentMobileNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    int BranchId = Convert.ToInt32(dr["BRanchId"].ToString());
                    string pinumber = dr["PermenantIdentitficationNumber"].ToString();

                    st= new StudentDetailDto()
                    {
                        StudentId = sid,
                        StudentName = studentname,
                        Gender = Gender,
                        EmailAddress = EmailAddress,
                        MobileNumber = MobileNumber,
                        BirthDate = Birthdate,
                        AlternateNumber = AlternateNumber,
                        ParentName = ParentName,
                        ParentMobileNumber = ParentMobileNumber,
                        CityId = CityId,
                        CityName = CityName,
                        BranchId = BranchId,
                        PermenantIdentitficationNumber = pinumber

                    };
                    
                }
            }
            return st;
        }

        public async Task<List<StudentDetailDto>> GetStudentDetails()
        {
            List<StudentDetailDto> dlst = new List<StudentDetailDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetByDelete");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int studentid = Convert.ToInt32(dr["StudentId"].ToString());
                    string studentname = dr["StudentName"].ToString();
                    string Gender = dr["Gender"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime Birthdate = Convert.ToDateTime(dr["Birthdate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    string ParentName = dr["PArentName"].ToString();
                    string ParentMobileNumber = dr["ParentMobileNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    int BranchId = Convert.ToInt32(dr["BRanchId"].ToString());
                    string pinumber = dr["PermenantIdentitficationNumber"].ToString();

                    StudentDetailDto student = new StudentDetailDto()
                    {
                        StudentId = studentid,
                        StudentName = studentname,
                        Gender = Gender,
                        EmailAddress = EmailAddress,
                        MobileNumber = MobileNumber,
                        BirthDate = Birthdate,
                        AlternateNumber = AlternateNumber,
                        ParentName = ParentName,
                        ParentMobileNumber = ParentMobileNumber,
                        CityId = CityId,
                        CityName = CityName,
                        BranchId = BranchId,
                        PermenantIdentitficationNumber = pinumber

                    };
                    dlst.Add(student);
                }
            }
            return dlst;
        }

        public async Task<int> RestoreStudentDetails(int studentid)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@StudentId", studentid);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateStudentDetails(StudentDetailDto sdetails)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_details", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type","Update");
                cmd.Parameters.AddWithValue("@StudentId",sdetails.StudentId);
                cmd.Parameters.AddWithValue("@StudentName", sdetails.StudentName);
                cmd.Parameters.AddWithValue("@Gender", sdetails.Gender);
                cmd.Parameters.AddWithValue("@EmailAddress", sdetails.EmailAddress);
                cmd.Parameters.AddWithValue("@MobileNumber", sdetails.MobileNumber);
                cmd.Parameters.AddWithValue("@BirthDate", sdetails.BirthDate);
                cmd.Parameters.AddWithValue("@AlternateNumber", sdetails.AlternateNumber);
                cmd.Parameters.AddWithValue("@ParentName", sdetails.ParentName);
                cmd.Parameters.AddWithValue("@ParentMobileNumber", sdetails.ParentMobileNumber);
                cmd.Parameters.AddWithValue("@CityId", sdetails.CityId);
                cmd.Parameters.AddWithValue("@PermenantIdentitficationNumber", sdetails.PermenantIdentitficationNumber);
                cmd.Parameters.AddWithValue("@Password", sdetails.Password);
                cmd.Parameters.AddWithValue("@BranchId", sdetails.BranchId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
