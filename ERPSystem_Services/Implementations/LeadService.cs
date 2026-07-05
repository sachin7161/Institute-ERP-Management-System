using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class LeadService : ILeadService
    {
        public async Task<int> AddLead(LeadDto Lead)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@CandidateName",Lead.CndidateName );
                cmd.Parameters.AddWithValue("@QualificationId",Lead.QualificationId );
                cmd.Parameters.AddWithValue("@EmailAddress",Lead.EmailAddress );
                cmd.Parameters.AddWithValue("@MobaileNumber",Lead.MobileNumber );
                cmd.Parameters.AddWithValue("@CityId",Lead.CityId );
                cmd.Parameters.AddWithValue("@LeadSourceId",Lead.LeadSourceId );
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteLead(int LeadId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@LeadId", LeadId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<LeadDto>> GetAllLeads()
        {
           List<LeadDto> lst = new List<LeadDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();



                while (dr.Read())
                {
                    int leadId = Convert.ToInt32(dr["LeadId"].ToString());
                    string Cname = dr["CandidateName"].ToString();
                    int qId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string QualificationName = dr["QualificationName"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString(); 
                    int LeadSourceId = Convert.ToInt32(dr["LeadSourceId"].ToString());
                    LeadDto Lead = new LeadDto()
                    {
                        LeadId = leadId,
                        CndidateName = Cname,
                        QualificationId = qId,
                        QualificationName = QualificationName,
                        EmailAddress = EmailAddress,
                        MobileNumber = MobileNumber,
                        CityId = CityId,
                        CityName = CityName,
                        LeadSourceId = LeadSourceId
                    };
                    lst.Add( Lead );

                }
            }
            return lst;
        }

        public async Task<List<LeadDto>> GetDeletedLead()
        {
            List<LeadDto> dlst = new List<LeadDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();



                while (dr.Read())
                {
                    int leadId = Convert.ToInt32(dr["LeadId"].ToString());
                    string Cname = dr["CandidateName"].ToString();
                    int qId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string QualificationName = dr["QualificationName"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    int LeadSourceId = Convert.ToInt32(dr["LeadSourceId"].ToString());
                    LeadDto Lead = new LeadDto()
                    {
                        LeadId = leadId,
                        CndidateName = Cname,
                        QualificationId = qId,
                        QualificationName = QualificationName,
                        EmailAddress = EmailAddress,
                        MobileNumber = MobileNumber,
                        CityId = CityId,
                        CityName = CityName,
                        LeadSourceId = LeadSourceId
                    };
                    dlst.Add(Lead);

                }
            }
                return dlst;
            }

        public async Task<LeadDto> GetLead(int LeadId)
        {
            LeadDto lead=null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();



                while (dr.Read())
                {
                    int leadId = Convert.ToInt32(dr["LeadId"].ToString());
                    string Cname = dr["CandidateName"].ToString();
                    int qId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string QualificationName = dr["QualificationName"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    int LeadSourceId = Convert.ToInt32(dr["LeadSourceId"].ToString());
                    lead = new LeadDto()
                    {
                        LeadId = leadId,
                        CndidateName = Cname,
                        QualificationId = qId,
                        QualificationName = QualificationName,
                        EmailAddress = EmailAddress,
                        MobileNumber = MobileNumber,
                        CityId = CityId,
                        CityName = CityName,
                        LeadSourceId = LeadSourceId
                    };


                }
            }
                return lead;
            }

        public async Task<int> RestoreLead(int LeadId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@LeadId", LeadId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateLead(LeadDto Lead)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblleads", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@LeadId", Lead.LeadId);
                cmd.Parameters.AddWithValue("@CandidateName", Lead.CndidateName);
                cmd.Parameters.AddWithValue("@QualificationId", Lead.QualificationId);
                cmd.Parameters.AddWithValue("@EmailAddress", Lead.EmailAddress);
                cmd.Parameters.AddWithValue("@MobaileNumber", Lead.MobileNumber);
                cmd.Parameters.AddWithValue("@CityId", Lead.CityId);
                cmd.Parameters.AddWithValue("@LeadSourceId", Lead.LeadSourceId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
