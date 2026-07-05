using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class CourseTopicsService : ICourseTopicsService
    {
        
        public async Task<int> AddCourseTopic(CourseTopicDto courseTopic)
        {
            int cnt = 0;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@CourseId", courseTopic.CourseId);
                cmd.Parameters.AddWithValue("@TopicId", courseTopic.TopicId);

                cnt = await cmd.ExecuteNonQueryAsync();
            }

            return cnt;
        }

        
        public async Task<int> DeleteCourseTopic(int courseTopicId)
        {
            int cnt = 0;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "Delete");

                
                cmd.Parameters.AddWithValue("@CourseTopicId", courseTopicId);

                cnt = await cmd.ExecuteNonQueryAsync();
            }

            return cnt;
        }

        
        public async Task<int> DeleteByCourseId(int courseId)
        {
            int cnt = 0;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "DeleteByCourse"); 
                cmd.Parameters.AddWithValue("@CourseId", courseId);

                cnt = await cmd.ExecuteNonQueryAsync();
            }

            return cnt;
        }

        
        public async Task<List<CourseTopicDto>> GetAllCourseTopics()
        {
            List<CourseTopicDto> lst = new List<CourseTopicDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetAll");

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    lst.Add(new CourseTopicDto
                    {
                        CourseTopicId = Convert.ToInt32(dr["CourseTopicId"]),
                        CourseId = Convert.ToInt32(dr["CourseId"]),
                        CourseName = dr["CourseName"].ToString(),
                        TopicId = Convert.ToInt32(dr["TopicId"]),
                        TopicName = dr["TopicName"].ToString()
                    });
                }
            }

            return lst;
        }

        
        public async Task<CourseTopicDto> GetCourseTopicById(int courseTopicId)
        {
            CourseTopicDto cs = null;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@CourseTopicId", courseTopicId);

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                if (dr.Read())
                {
                    cs = new CourseTopicDto
                    {
                        CourseTopicId = Convert.ToInt32(dr["CourseTopicId"]),
                        CourseId = Convert.ToInt32(dr["CourseId"]),
                        CourseName = dr["CourseName"].ToString(),
                        TopicId = Convert.ToInt32(dr["TopicId"]),
                        TopicName = dr["TopicName"].ToString()
                    };
                }
            }

            return cs;
        }

        
        public async Task<List<CourseTopicDto>> GetTopicsByCourseId(int courseId)
        {
            List<CourseTopicDto> list = new List<CourseTopicDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetByCourse"); 
                cmd.Parameters.AddWithValue("@CourseId", courseId);

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    list.Add(new CourseTopicDto
                    {
                        
                        CourseTopicId = Convert.ToInt32(dr["CourseTopicId"]),

                        CourseId = Convert.ToInt32(dr["CourseId"]),
                        TopicId = Convert.ToInt32(dr["TopicId"])
                    });
                }
            }

            return list;
        }

       
        public async Task<List<CourseTopicDto>> GetDeletedCourseTopic()
        {
            List<CourseTopicDto> dlst = new List<CourseTopicDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetDelete"); 

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    dlst.Add(new CourseTopicDto
                    {
                        CourseTopicId = Convert.ToInt32(dr["CourseTopicId"]),
                        CourseId = Convert.ToInt32(dr["CourseId"]),
                        CourseName = dr["CourseName"].ToString(),
                        TopicId = Convert.ToInt32(dr["TopicId"]),
                        TopicName = dr["TopicName"].ToString()
                    });
                }
            }

            return dlst;
        }

        public async Task<int> RestoreCourseTopic(int courseTopicId)
        {
            int cnt = 0;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "Restore");

                
                cmd.Parameters.AddWithValue("@CourseTopicId", courseTopicId);

                cnt = await cmd.ExecuteNonQueryAsync();
            }

            return cnt;
        }

        
        public async Task<int> UpdateCourseTopic(CourseTopicDto courseTopic)
        {
            int cnt = 0;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_topics", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "Update");

                cmd.Parameters.AddWithValue("@CourseTopicId", courseTopic.CourseTopicId);
                cmd.Parameters.AddWithValue("@CourseId", courseTopic.CourseId);
                cmd.Parameters.AddWithValue("@TopicId", courseTopic.TopicId);

                cnt = await cmd.ExecuteNonQueryAsync();
            }

            return cnt;
        }
    }
}