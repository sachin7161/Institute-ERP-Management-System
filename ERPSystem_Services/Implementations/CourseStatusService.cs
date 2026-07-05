using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class CourseStatusService : ICourseStatusService
    {
        public async Task<int> AddCourseStatus(CourseStatusDto courseSta)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@CourseStatus",courseSta.StatusName );
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;

        }

        public async Task<int> DeleteCourseStatus(int courseStatusId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))

            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@CourseStatusId", courseStatusId);
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<List<CourseStatusDto>> GetAllCourseStatus()
        {
            List<CourseStatusDto> lst=new List<CourseStatusDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int CId = Convert.ToInt32(dr["CourseStatusId"].ToString());
                    string CStatus = (dr["CourseStatus"].ToString());

                    CourseStatusDto dto = new CourseStatusDto()
                    {
                        CourseStatusId = CId,
                        StatusName = CStatus
                    };
                    lst.Add(dto);
                }
            }
            return lst;
        }

        public async Task<CourseStatusDto> GetCourseStatus(int courseStatusId)
        {
            CourseStatusDto st = null;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@CourseStatusId", courseStatusId); 

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync()) 
                {
                    st = new CourseStatusDto()
                    {
                        CourseStatusId = Convert.ToInt32(dr["CourseStatusId"]),
                        StatusName = dr["CourseStatus"].ToString()
                    };
                }
            }

            return st;
        }

        public async Task<List<CourseStatusDto>> GetDeleteCourseStatus()
        {
            List<CourseStatusDto> dlst = new List<CourseStatusDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int CId = Convert.ToInt32(dr["sp_tblcourse_status"].ToString());
                    string CStatus = (dr["CourseStatus"].ToString());

                    CourseStatusDto dto = new CourseStatusDto()
                    {
                        CourseStatusId = CId,
                        StatusName = CStatus
                    };
                    dlst.Add(dto);
                }
            }
            return dlst;
        }

        public async Task<int> RestoreCourseStatus(int courseStatusId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))

            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@CourseStatusId", courseStatusId);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<int> UpdateCourseStatus(CourseStatusDto coursesta)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcourse_status", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@CourseStatusId", coursesta.CourseStatusId);
                cmd.Parameters.AddWithValue("@CourseStatus", coursesta.StatusName);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
