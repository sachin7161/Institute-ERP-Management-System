using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class EnquiryFollowupsService : IEnquiryFollowupsService
    {
        public async Task<int> AddEnquiryFollowup(EnquiryFollowupDto efollowup)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@EnquiryId",efollowup.EnquiryId);
                cmd.Parameters.AddWithValue("@FollowUpDate",efollowup.FollowupDate);
                cmd.Parameters.AddWithValue("@EmployeeId",efollowup.EmployeeId);
                cmd.Parameters.AddWithValue("@Details",efollowup.Details);
                cmd.Parameters.AddWithValue("@NextFollOwupDate",efollowup.NextFollowupDate);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
          
        }

        public async Task<int> DeleteEnquiryFollowup(int EfollowupId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@FollowUpId", EfollowupId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<EnquiryFollowupDto>> GetAllEnquiryFollowups()
        {
            List<EnquiryFollowupDto>lst=new List<EnquiryFollowupDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int fId = Convert.ToInt32(dr["FollowUpId"].ToString());
                    int EId = Convert.ToInt32(dr["EnquiryId"].ToString());
                    DateTime FollowUpDate = Convert.ToDateTime(dr["FollowUpDate"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString()) ;
                    string Details = dr["Details"].ToString();
                    DateTime NextFollOwupDate = Convert.ToDateTime(dr["NextFollOwupDate"].ToString() );

                    EnquiryFollowupDto dto = new EnquiryFollowupDto()
                    {
                        FollowupId = fId,
                        EnquiryId = EId,
                        FollowupDate = FollowUpDate,
                        EmployeeId = EmployeeId,
                        Details = Details,
                        NextFollowupDate = NextFollOwupDate
                    };
                    lst.Add(dto);
                }
            }
            return lst;
        }

        public async Task<List<EnquiryFollowupDto>> GetDeletedEnquiryFollowup()
        {
            List<EnquiryFollowupDto> dlst = new List<EnquiryFollowupDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int fId = Convert.ToInt32(dr["FollowUpId"].ToString());
                    int EId = Convert.ToInt32(dr["EnquiryId"].ToString());
                    DateTime FollowUpDate = Convert.ToDateTime(dr["FollowUpDate"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string Details = dr["Details"].ToString();
                    DateTime NextFollOwupDate = Convert.ToDateTime(dr["NextFollOwupDate"].ToString());

                    EnquiryFollowupDto dto = new EnquiryFollowupDto()
                    {
                        FollowupId = fId,
                        EnquiryId = EId,
                        FollowupDate = FollowUpDate,
                        EmployeeId = EmployeeId,
                        Details = Details,
                        NextFollowupDate = NextFollOwupDate
                    };
                    dlst.Add(dto);
                }
            }
            return dlst;
        }

        public async Task<EnquiryFollowupDto> GetEnquiryFollowup(int EfollowupId)
        {
            EnquiryFollowupDto e = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int fId = Convert.ToInt32(dr["FollowUpId"].ToString());
                    int EId = Convert.ToInt32(dr["EnquiryId"].ToString());
                    DateTime FollowUpDate = Convert.ToDateTime(dr["FollowUpDate"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string Details = dr["Details"].ToString();
                    DateTime NextFollOwupDate = Convert.ToDateTime(dr["NextFollOwupDate"].ToString());

                    e = new EnquiryFollowupDto()
                    {
                        FollowupId = fId,
                        EnquiryId = EId,
                        FollowupDate = FollowUpDate,
                        EmployeeId = EmployeeId,
                        Details = Details,
                        NextFollowupDate = NextFollOwupDate
                    };
                }
                return e;

            }
        }

        public async Task<int> RestoreEnquiryFollowup(int EfollowupId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@FollowUpId", EfollowupId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateEnquiryFollowup(EnquiryFollowupDto efollowup)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiry_followups", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@FollowUpId", efollowup.FollowupId);
                cmd.Parameters.AddWithValue("@EnquiryId", efollowup.EnquiryId);
                cmd.Parameters.AddWithValue("@FollowUpDate", efollowup.FollowupDate);
                cmd.Parameters.AddWithValue("@EmployeeId", efollowup.EmployeeId);
                cmd.Parameters.AddWithValue("@Details", efollowup.Details);
                cmd.Parameters.AddWithValue("@NextFollOwupDate", efollowup.NextFollowupDate);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
