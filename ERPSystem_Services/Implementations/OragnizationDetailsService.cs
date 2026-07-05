using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class OragnizationDetailsService : IOragnizationDetailsService
    {
        public async Task<int> AddDetail(OragnizationDetailDto oragnizationd)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@OrganizationName",oragnizationd.OragnizationName);
                cmd.Parameters.AddWithValue("@Address", oragnizationd.Address);
                cmd.Parameters.AddWithValue("@GSTNumber", oragnizationd.GSTNumber);
                cmd.Parameters.AddWithValue("@PANNumber", oragnizationd.PANNumber);
                cmd.Parameters.AddWithValue("@TANNumber", oragnizationd.TANNumber);
                cmd.Parameters.AddWithValue("@Logo", oragnizationd.Logo);
                cmd.Parameters.AddWithValue("@Landlinenumber", oragnizationd.LandlineNumber);
                cmd.Parameters.AddWithValue("@MobileNumber", oragnizationd.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailAddress", oragnizationd.EmailAddress);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteDetail(int oragnizationid)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@OrganizationId", oragnizationid);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
           
        }

        public async Task<List<OragnizationDetailDto>> GetDeletedDetails()
        {
            List<OragnizationDetailDto> Dlist = new List<OragnizationDetailDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "GetDelete");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int OID = Convert.ToInt32(dr["OrganizationId"].ToString());
                    string OName = (dr["OrganizationName"].ToString());
                    string Address = (dr["Address"].ToString());
                    string GSTNumber = (dr["GSTNumber"].ToString());
                    string PANNumber = (dr["PANNumber"].ToString());
                    string TanNumber = (dr["TANNumber"].ToString());
                    string Logo = (dr["Logo"].ToString());
                    string Lnumber = (dr["Landlinenumber"].ToString());
                    string MobileNumber = (dr["MobileNumber"].ToString());
                    string EmailAddress = (dr["EmailAddress"].ToString());

                    OragnizationDetailDto dt = new OragnizationDetailDto()
                    {
                        OragnizationId = OID,
                        OragnizationName = OName,
                        Address = Address,
                        GSTNumber = GSTNumber,
                        PANNumber = PANNumber,
                        TANNumber = TanNumber,
                        Logo = Logo,
                        LandlineNumber = Lnumber,
                        MobileNumber = MobileNumber,
                        EmailAddress = EmailAddress
                    };
                    Dlist.Add(dt);
                }
            }
            return Dlist;
        }

        public async Task<List<OragnizationDetailDto>> GetAllDetails()
        {
            List<OragnizationDetailDto> list = new List<OragnizationDetailDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int OID = Convert.ToInt32(dr["OrganizationId"].ToString());
                    string OName = (dr["OrganizationName"].ToString());
                    string Address = (dr["Address"].ToString());
                    string GSTNumber = (dr["GSTNumber"].ToString());
                    string PANNumber = (dr["PANNumber"].ToString());
                    string TanNumber = (dr["TANNumber"].ToString());
                    string Logo = (dr["Logo"].ToString());
                    string Lnumber = (dr["Landlinenumber"].ToString());
                    string MobileNumber = (dr["MobileNumber"].ToString());
                    string EmailAddress = (dr["EmailAddress"].ToString());

                    OragnizationDetailDto dt = new OragnizationDetailDto()
                    {
                        OragnizationId = OID,
                        OragnizationName = OName,
                        Address = Address,
                        GSTNumber = GSTNumber,
                        PANNumber = PANNumber,
                        TANNumber = TanNumber,
                        Logo = Logo,
                        LandlineNumber = Lnumber,
                        MobileNumber = MobileNumber,
                        EmailAddress = EmailAddress
                    };
                    list.Add(dt);
                }
            }
            return list;
        }

        public async Task<OragnizationDetailDto> GetDetail(int oragnizationId)
        {
            OragnizationDetailDto dto = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@OrganizationId", oragnizationId);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int OID = Convert.ToInt32(dr["OrganizationId"].ToString());
                    string OName = (dr["OrganizationName"].ToString());
                    string Address = (dr["Address"].ToString());
                    string GSTNumber = (dr["GSTNumber"].ToString());
                    string PANNumber = (dr["PANNumber"].ToString());
                    string TanNumber = (dr["TANNumber"].ToString());
                    string Logo = (dr["Logo"].ToString());
                    string Lnumber = (dr["Landlinenumber"].ToString());
                    string MobileNumber = (dr["MobileNumber"].ToString());
                    string EmailAddress = (dr["EmailAddress"].ToString());

                     dto = new OragnizationDetailDto()
                    {
                        OragnizationId = OID,
                        OragnizationName = OName,
                        Address = Address,
                        GSTNumber = GSTNumber,
                        PANNumber = PANNumber,
                        TANNumber = TanNumber,
                        Logo = Logo,
                        LandlineNumber = Lnumber,
                        MobileNumber = MobileNumber,
                        EmailAddress = EmailAddress
                    };
                    
                }
            }
            return dto;
        }

        public async Task<int> RestoreDetail(int oragnizationid)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@OrganizationId", oragnizationid);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateDetail(OragnizationDetailDto oragnizationd)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbloragnizationDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@OrganizationId", oragnizationd.OragnizationId);
                cmd.Parameters.AddWithValue("@OrganizationName", oragnizationd.OragnizationName);
                cmd.Parameters.AddWithValue("@Address", oragnizationd.Address);
                cmd.Parameters.AddWithValue("@GSTNumber", oragnizationd.GSTNumber);
                cmd.Parameters.AddWithValue("@PANNumber", oragnizationd.PANNumber);
                cmd.Parameters.AddWithValue("@TANNumber", oragnizationd.TANNumber);
                cmd.Parameters.AddWithValue("@Logo", oragnizationd.Logo);
                cmd.Parameters.AddWithValue("@Landlinenumber", oragnizationd.LandlineNumber);
                cmd.Parameters.AddWithValue("@MobileNumber", oragnizationd.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailAddress", oragnizationd.EmailAddress);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

    }
}
