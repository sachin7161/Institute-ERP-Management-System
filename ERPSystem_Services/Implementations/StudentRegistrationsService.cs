using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class StudentRegistrationsService : IStudentRegistrationsService
    {
        public async Task<int> AddStudentRegistration(StudentRegistrationDto sregistration)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@StudentId",sregistration.StudentId);
                cmd.Parameters.AddWithValue("@RegistrationDate",sregistration.RegistrationDate);
                cmd.Parameters.AddWithValue("@EmployeeId",sregistration.EmployeeId);
                cmd.Parameters.AddWithValue("@CourseId",sregistration.CourseId);
                cmd.Parameters.AddWithValue("@Discount",sregistration.Discount);
                cmd.Parameters.AddWithValue("@CourseStatusId",sregistration.CourseStatusId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteStudent(int studentId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@RegistrationId", studentId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<StudentRegistrationDto>> GetAllStudent()
        {
            List<StudentRegistrationDto>lst=new List<StudentRegistrationDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure ;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int rid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    int sid = Convert.ToInt32(dr["StudentId"].ToString()) ;
                    string sname = dr["StudentName"].ToString() ;
                    DateTime registrationdate = Convert.ToDateTime(dr["RegistrationDate"].ToString());
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();
                    int cid = Convert.ToInt32(dr["CourseId"].ToString());
                    string cname = dr["CourseName"].ToString();
                    float discount = (float)Convert.ToDouble(dr["Discount"].ToString());
                    int coursestatusid = Convert.ToInt32(dr["CourseStatusId"].ToString());
                    string cstatus = dr["CourseStatus"].ToString();

                    StudentRegistrationDto st=new StudentRegistrationDto()
                    {
                        RegistrationId = rid,
                        StudentId = sid,
                        StudentName=sname,
                        RegistrationDate=registrationdate,
                        EmployeeId=eid,
                        EmployeeName=ename,
                        CourseId=cid,
                        CourseName=cname,
                        Discount=discount,
                        CourseStatusId=coursestatusid,
                       StatusName=cstatus

                    };
                    lst.Add(st);
                }
            }
            return lst;
        }

        public async Task<StudentRegistrationDto> GetByIdStudent(int studentid)
        {
            StudentRegistrationDto st=null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@RegistrationId", studentid);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int rid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    int sid = Convert.ToInt32(dr["StudentId"].ToString());
                    string sname = dr["StudentName"].ToString();
                    DateTime registrationdate = Convert.ToDateTime(dr["RegistrationDate"].ToString());
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();
                    int cid = Convert.ToInt32(dr["CourseId"].ToString());
                    string cname = dr["CourseName"].ToString();
                    float discount = (float)Convert.ToDouble(dr["Discount"].ToString());
                    int coursestatusid = Convert.ToInt32(dr["CourseStatusId"].ToString());
                    string cstatus = dr["CourseStatus"].ToString();

                     st = new StudentRegistrationDto()
                    {
                        RegistrationId = rid,
                        StudentId = sid,
                        StudentName = sname,
                        RegistrationDate = registrationdate,
                        EmployeeId = eid,
                        EmployeeName = ename,
                        CourseId = cid,
                        CourseName = cname,
                        Discount = discount,
                        CourseStatusId = coursestatusid,
                        StatusName = cstatus

                    };
                    
                }
            }
            return st;
        }

        public async Task<List<StudentRegistrationDto>> GetDeletedStudent()
        {
            List<StudentRegistrationDto> dlst = new List<StudentRegistrationDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int rid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    int sid = Convert.ToInt32(dr["StudentId"].ToString());
                    string sname = dr["StudentName"].ToString();
                    DateTime registrationdate = Convert.ToDateTime(dr["RegistrationDate"].ToString());
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();
                    int cid = Convert.ToInt32(dr["CourseId"].ToString());
                    string cname = dr["CourseName"].ToString();
                    float discount = (float)Convert.ToDouble(dr["Discount"].ToString());
                    int coursestatusid = Convert.ToInt32(dr["CourseStatusId"].ToString());
                    string cstatus = dr["CourseStatus"].ToString();

                    StudentRegistrationDto st = new StudentRegistrationDto()
                    {
                        RegistrationId = rid,
                        StudentId = sid,
                        StudentName = sname,
                        RegistrationDate = registrationdate,
                        EmployeeId = eid,
                        EmployeeName = ename,
                        CourseId = cid,
                        CourseName = cname,
                        Discount = discount,
                        CourseStatusId = coursestatusid,
                        StatusName = cstatus

                    };
                    dlst.Add(st);
                }
            }
            return dlst;
        }

        public async Task<int> RestoreStudent(int studentid)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@RegistrationId", studentid);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateStudent(StudentRegistrationDto sregistration)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblStudentRegistrations", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@RegistrationId", sregistration.RegistrationId);
                cmd.Parameters.AddWithValue("@StudentId", sregistration.StudentId);
                cmd.Parameters.AddWithValue("@RegistrationDate", sregistration.RegistrationDate);
                cmd.Parameters.AddWithValue("@EmployeeId", sregistration.EmployeeId);
                cmd.Parameters.AddWithValue("@CourseId", sregistration.CourseId);
                cmd.Parameters.AddWithValue("@Discount", sregistration.Discount);
                cmd.Parameters.AddWithValue("@CourseStatusId", sregistration.CourseStatusId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
