using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class StudentQualificationsService : IStudentQualificationsService
    {
        public async Task<int> AddStudentQualification(StudentQualificationDto squalification)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@StudentId", squalification.StudentId);
                cmd.Parameters.AddWithValue("@QualificationId", squalification.QualificationId);
                cmd.Parameters.AddWithValue("@University", squalification.University);
                cmd.Parameters.AddWithValue("@Medium", squalification.Medium);
                cmd.Parameters.AddWithValue("@PassingYear", squalification.PassingYear);
                cmd.Parameters.AddWithValue("@Percentage", squalification.Percentage);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
           return cnt;
        }

        public async Task<int> DeleteStudentQualification(int studentId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@StudentQualificationId", studentId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<StudentQualificationDto>> GetAllStudentQualification()
        {
           List<StudentQualificationDto> lst=new List<StudentQualificationDto>();
            using(SqlConnection conn=new SqlConnection(Database.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int squalificationid = Convert.ToInt32(dr["StudentQualificationId"].ToString());
                    int StudentId = Convert.ToInt32(dr["StudentId"].ToString());
                    string StudentName = dr["StudentName"].ToString();
                    int QualificationId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string qualificationname = dr["QualificationName"].ToString();
                    string University = dr["University"].ToString();
                    string Medium = dr["Medium"].ToString();
                    float percentage = (float)Convert.ToDouble(dr["Percentage"].ToString());
                    DateTime PassingYear = Convert.ToDateTime(dr["PassingYear"].ToString());
                    StudentQualificationDto s = new StudentQualificationDto()
                    {
                        StudentQualificationId = squalificationid,
                        StudentId = StudentId,
                        StudentName = StudentName,
                        QualificationId = QualificationId,
                        QualificationName = qualificationname,
                        University = University,
                        Medium = Medium,
                        Percentage=percentage,
                        PassingYear = PassingYear
                    };
                    lst.Add(s);
                }
            }
            return lst;

        }

        public async Task<StudentQualificationDto> GetBuIdStudentQualification(int studentid)
        {
            StudentQualificationDto stq=null;
            using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications", conn);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@StudentQualificationId", studentid);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int squalificationid = Convert.ToInt32(dr["StudentQualificationId"].ToString());
                    int StudentId = Convert.ToInt32(dr["StudentId"].ToString());
                    string StudentName = dr["StudentName"].ToString();
                    int QualificationId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string qualificationname = dr["QualificationName"].ToString();
                    string University = dr["University"].ToString();
                    string Medium = dr["Medium"].ToString();
                    float percentage = (float)Convert.ToDouble(dr["Percentage"].ToString());
                    DateTime PassingYear = Convert.ToDateTime(dr["PassingYear"].ToString());
                    stq =new StudentQualificationDto
                    {
                        StudentQualificationId = squalificationid,
                        StudentId = StudentId,
                        StudentName = StudentName,
                        QualificationId = QualificationId,
                        QualificationName = qualificationname,
                        University = University,
                        Medium = Medium,
                        Percentage=percentage,
                        PassingYear = PassingYear
                    };
                    
                }
            }
            return stq;
        }

        public async Task<List<StudentQualificationDto>> GetDeletedStudentQualification()
        {
            List<StudentQualificationDto> dlst = new List<StudentQualificationDto>();
            using (SqlConnection conn = new SqlConnection(Database.ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications", conn);
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int squalificationid = Convert.ToInt32(dr["StudentQualificationId"].ToString());
                    int StudentId = Convert.ToInt32(dr["StudentId"].ToString());
                    string StudentName = dr["StudentName"].ToString();
                    int QualificationId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string qualificationname = dr["QualificationName"].ToString();
                    string University = dr["University"].ToString();
                    string Medium = dr["Medium"].ToString();
                    float percentage =(float)Convert.ToDouble(dr["Percentage"].ToString());
                    DateTime PassingYear =Convert.ToDateTime(dr["PassingYear"].ToString());
                    StudentQualificationDto s = new StudentQualificationDto()
                    {
                        StudentQualificationId =squalificationid,
                        StudentId =StudentId,
                        StudentName = StudentName,
                        QualificationId = QualificationId,
                        QualificationName = qualificationname,
                        University = University,
                        Medium = Medium,
                        Percentage=percentage,
                        PassingYear = PassingYear
                    };
                    dlst.Add(s);
                }
            }
            return dlst;
        }

        public async Task<int> RestoreStudentQualification(int studentid)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("Input", "Delete");
                cmd.Parameters.AddWithValue("@StudentQualificationId",studentid);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public  async Task<int> UpdateStudentQualification(StudentQualificationDto squalification)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstudent_qualifications", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@StudentQualificationId",squalification.StudentQualificationId);
                cmd.Parameters.AddWithValue("@StudentId", squalification.StudentId);
                cmd.Parameters.AddWithValue("@QualificationId", squalification.QualificationId);
                cmd.Parameters.AddWithValue("@University", squalification.University);
                cmd.Parameters.AddWithValue("@Medium", squalification.Medium);
                cmd.Parameters.AddWithValue("@PassingYear", squalification.PassingYear);
                cmd.Parameters.AddWithValue("@Percentage", squalification.Percentage);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
