using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class LeadSourceService : ILeadSourceService
    {
        public async Task<int> AddLeadSource(LeadSourceDto leadsource)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open(); 
                SqlCommand cmd=new SqlCommand("sp_tblleadSources",con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@LeadSourceName", leadsource.LeadSourceName);
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<int> DeleteLeadSource(int leadSourceId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleadSources", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@LeadsourceId", leadSourceId);
                cnt= await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<List<LeadSourceDto>> GetDeletedLeadSource()
        {
            List<LeadSourceDto>deletedLeads=new List<LeadSourceDto>();

            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblleadSources",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int LId = Convert.ToInt32(dr["LeadSourceId"].ToString());
                    string lname = (dr["LeadSourceName"].ToString());

                    LeadSourceDto ld = new LeadSourceDto()
                    {
                        LeadSourceId = LId,
                        LeadSourceName = lname
                    };
                    deletedLeads.Add(ld);


                }
                return deletedLeads;
            }
        }

        public async Task<LeadSourceDto> GetLead(int leadSourceId)
        {
            LeadSourceDto led = null;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleadSources", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@LeadSourceId",leadSourceId);
                SqlDataReader dr= await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int lid = Convert.ToInt32(dr["LeadSourceId"].ToString());
                    string lname = (dr["LeadSourceName"].ToString());
                       led = new LeadSourceDto()
                    {
                        LeadSourceId = lid,
                        LeadSourceName = lname
                    };
                }

            }
            return led;
        }

        public async Task<List<LeadSourceDto>> GetAllLeadSources()
        {
           List<LeadSourceDto> leads= new List<LeadSourceDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleadSources", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int lId = Convert.ToInt32(dr["LeadSourceId".ToString()]);
                    string lname = (dr["LeadSourceName"].ToString());

                    LeadSourceDto led = new LeadSourceDto()
                    {
                        LeadSourceId = lId,
                        LeadSourceName = lname
                    };
                    leads.Add(led);
                }
            }
            return leads;
        }

        public async Task<int> RestoreLeadSource(int leadSourceId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleadSources", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@LeadSourceId", leadSourceId);
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<int> UpdateLeadSource(LeadSourceDto leadsource)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleadSources", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@LeadSourceId",leadsource.LeadSourceId);
                cmd.Parameters.AddWithValue("@LeadSourceName", leadsource.LeadSourceName);
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }
    }
}
