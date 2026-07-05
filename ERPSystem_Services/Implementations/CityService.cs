using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class CityService : ICityService
    {
        public async Task<int> AddCity(CityDto city)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@CityName", city.CityName);
                cmd.Parameters.AddWithValue("@StateId", city.StateId);
                cnt =await cmd.ExecuteNonQueryAsync();
            }
            return cnt;

        }

        public async Task<int> DeleteCity(int CityId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@CityId", CityId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<CityDto>> GetCities()
        {
            List<CityDto> lst = new List<CityDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int cid = Convert.ToInt32(dr["CityId"].ToString());
                    int sid = Convert.ToInt32(dr["StateId"].ToString());
                    string cname = dr["CityName"].ToString();
                    string sname = dr["StateName"].ToString();
                    CityDto ct = new CityDto()
                    {
                        CityId = cid,
                        CityName = cname,
                        StateId = sid,
                        StateName = sname
                    };
                    lst.Add(ct);
                }
            }
            return lst;

        }

        public async Task<CityDto> GetCity(int CityId)
        {

            CityDto ct = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                cmd.Parameters.AddWithValue("@Cityid", CityId);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int cid = Convert.ToInt32(dr["CityId"].ToString());
                    int sid = Convert.ToInt32(dr["StateId"].ToString());
                    string cname = dr["CityName"].ToString();
                    string sname = dr["StateName"].ToString();
                    ct = new CityDto()
                    {
                        CityId = cid,
                        CityName = cname,
                        StateId = sid,
                        StateName = sname
                    };

                }
                return ct;
            }
        }

        public async Task<List<CityDto>> GetStateWiseCities(int StateId)
        {
            List<CityDto> lst = new List<CityDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                cmd.Parameters.AddWithValue("@StateId", StateId);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int cid = Convert.ToInt32(dr["CityId"].ToString());
                    int sid = Convert.ToInt32(dr["StateId"].ToString());
                    string cname = dr["CityName"].ToString();
                    string sname = dr["StateName"].ToString();
                    CityDto ct = new CityDto()
                    {
                        CityId = cid,
                        CityName = cname,
                        StateId = sid,
                        StateName = sname
                    };
                    lst.Add(ct);
                }
            }
            return lst;

        }

        public async Task<int> RestoreCity(int CityId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@CityId", CityId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;

        }

        public async Task<int> UpdateCity(CityDto city)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcities", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@CityId", city.CityId);
                cmd.Parameters.AddWithValue("@CityName", city.CityName);
                cmd.Parameters.AddWithValue("@StateId", city.StateId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;

        }
    }
}
