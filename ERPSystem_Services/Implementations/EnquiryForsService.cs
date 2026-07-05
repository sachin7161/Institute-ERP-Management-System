using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class EnquiryForsService : IEnquiryForsService
    {
        public async Task<int> AddEnquiry(EnquiryForDto enquiryFor)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblenquiryFors",con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "Insert");
                cmd.Parameters.AddWithValue("@EnquiryFor", enquiryFor.EnquiryFor);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteEnquiry(int enquiryId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiryFors", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@EnquiryForId", enquiryId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<EnquiryForDto>> GetAllEnquiryFor()
        {
            List<EnquiryForDto> lst= new List<EnquiryForDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiryFors", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr= await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EId = Convert.ToInt32(dr["EnquiryForId"].ToString());
                    string Efor = (dr["EnquiryFor"].ToString());
                    EnquiryForDto enquiry = new EnquiryForDto()
                    {
                        EnquiryForId = EId,
                        EnquiryFor = Efor
                    };
                    lst.Add(enquiry);   
                }

            }
            return lst;
        }

        public async Task<List<EnquiryForDto>> GetDeletedEnquiry()
        {
            List<EnquiryForDto> Dlist=new List<EnquiryForDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiryFors", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure ;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EId=Convert.ToInt32("EnquiryForId".ToString());
                    string EFor = (dr["EnquiryFor"].ToString());

                    EnquiryForDto Enquiry = new EnquiryForDto()
                    {
                        EnquiryForId = EId,
                        EnquiryFor = EFor
                    };
                    Dlist.Add(Enquiry);
                }
            }
            return Dlist;
        }

        public async Task<EnquiryForDto> GetEnquiryFor(int enquiryId)
        {
            EnquiryForDto enquiry = null;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiryFors", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure ;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@EnquiryForId", enquiryId);
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EId = Convert.ToInt32(dr["EnquiryForId"].ToString());
                    string EFor = (dr["EnquiryFor"].ToString());

                     enquiry = new EnquiryForDto()
                    {
                        EnquiryForId = EId,
                        EnquiryFor = EFor
                    };
                }
            }
            return enquiry;
        }

        public async Task<int> RestoreEnquiry(int enquiryId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiryFors", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@EnquiryForId", enquiryId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateEnquiry(EnquiryForDto enquiryFor)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiryFors", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "Update");
                cmd.Parameters.AddWithValue("@EnquiryForId", enquiryFor.EnquiryForId);
                cmd.Parameters.AddWithValue("@EnquiryFor", enquiryFor.EnquiryFor);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
