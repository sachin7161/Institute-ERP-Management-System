using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class TrainingCoursesService : ITrainingCoursesService
    {
        public async Task<int> AddTrainingCourse(TrainingCourseDto tc)
        {

            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@CourseName", tc.CourseName);
                cmd.Parameters.AddWithValue("@FeesAmount", tc.FessAmount);
                cmd.Parameters.AddWithValue("@Gst", tc.Gst);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;

        }


        public async Task<int> DeleteTraningCourse(int TCourseId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@Courseid", TCourseId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
            
        }

        public async Task<List<TrainingCourseDto>> GetAllTraningCourse()
        {
            List<TrainingCourseDto>lst=new List<TrainingCourseDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int CourseId = Convert.ToInt32(dr["CourseId"].ToString());
                    string CourseName = dr["CourseName"].ToString();
                    float FessAmount = (float)Convert.ToDouble(dr["FeesAmount"].ToString());
                    float Gst = (float)Convert.ToDouble(dr["Gst"].ToString());
                    TrainingCourseDto dto = new TrainingCourseDto()
                    {
                        CourseId = CourseId,
                        CourseName = CourseName,
                        FessAmount = FessAmount,
                        Gst = Gst
                    };
                    lst.Add(dto);
                }
            }
            return lst;
        }

        public async Task<List<TrainingCourseDto>> GetDeletedTCourse()
        {
            List<TrainingCourseDto> dlst = new List<TrainingCourseDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int CourseId = Convert.ToInt32(dr["CourseId"].ToString());
                    string CourseName = dr["CourseName"].ToString();
                    float FessAmount = (float)Convert.ToDouble(dr["FeesAmount"].ToString());
                    float Gst = (float)Convert.ToDouble(dr["Gst"].ToString());
                    TrainingCourseDto dto = new TrainingCourseDto()
                    {
                        CourseId = CourseId,
                        CourseName = CourseName,
                        FessAmount = FessAmount,
                        Gst = Gst
                    };
                    dlst.Add(dto);
                }
            }
            return dlst;
        }

        public async Task<TrainingCourseDto> GetTraningCourse(int TCourseId)
        {
            TrainingCourseDto course = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetByID");
                cmd.Parameters.AddWithValue("@Courseid", TCourseId);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int CourseId = Convert.ToInt32(dr["CourseId"].ToString());
                    string CourseName = dr["CourseName"].ToString();
                    float FessAmount = (float)Convert.ToDouble(dr["FeesAmount"].ToString());
                    float Gst = (float)Convert.ToDouble(dr["Gst"].ToString());
                     course = new TrainingCourseDto()
                    {
                        CourseId = CourseId,
                        CourseName = CourseName,
                        FessAmount = FessAmount,
                        Gst = Gst
                    };
                    
                }
            }
            return course;
        }

        public async Task<int> RestoreTraningCourse(int TCoursesId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@Courseid", TCoursesId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateTrainingCourse(TrainingCourseDto tc)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_courses", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "update");
                cmd.Parameters.AddWithValue("@Courseid", tc.CourseId);
                cmd.Parameters.AddWithValue("@CourseName", tc.CourseName);
                cmd.Parameters.AddWithValue("@FeesAmount", tc.FessAmount);
                cmd.Parameters.AddWithValue("@Gst", tc.Gst);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
