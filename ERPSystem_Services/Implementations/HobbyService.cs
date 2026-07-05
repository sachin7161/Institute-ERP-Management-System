using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class HobbyService : IHobbyService
    {
        public async Task<int> AddHobby(HobbyDto hobby)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblhobbies", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@HobbyName", hobby.HobbyName);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }


        public async Task<List<HobbyDto>> DeletedHobbys()
        {
                
            List<HobbyDto>deleteHobby= new List<HobbyDto>();

            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblhobbies",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDelete");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int hid = Convert.ToInt32(dr["HobbyId"].ToString());
                    string hname = (dr["HobbyName"].ToString());

                    HobbyDto hobby = new HobbyDto()
                    {
                        HobbyId = hid,
                        HobbyName = hname
                    };
                    deleteHobby.Add(hobby);
                }
               
            }
            return deleteHobby;
        }

        public async Task<int> DeleteHobby(int hobbyId)
        {
            int cnt = 0;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblhobbies", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@HobbyId", hobbyId);
               cnt= await cmd.ExecuteNonQueryAsync();
               
            }
            return cnt;
        }

        public async Task<HobbyDto> GetHobby(int hobbyid)
        {
            HobbyDto hobby=null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblhobbies", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@HobbyId", hobbyid);
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int hid = Convert.ToInt32(dr["HobbyId"].ToString());
                    string hname = (dr["HobbyName"].ToString());

                    hobby = new HobbyDto()
                    {
                        HobbyId = hid,
                        HobbyName = hname
                    };
                }
            }
            return hobby;

        }

        public async Task<List<HobbyDto>> GetAllHobbys()
        {
            List<HobbyDto>lst= new List<HobbyDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblhobbies",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    int hid = Convert.ToInt32(dr["HobbyId"].ToString());
                    string hname = (dr["HobbyName"].ToString());

                    HobbyDto hobby = new HobbyDto()
                    {
                        HobbyId = hid,
                        HobbyName = hname
                    };
                    lst.Add(hobby);
                }
            }
            return lst;
            
        }

        public async Task<int> RestoreHobby(int hobbyId)
        {
            int cnt=0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblhobbies", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("HobbyId", hobbyId);
                cnt = await cmd.ExecuteNonQueryAsync();
               
            }
            return cnt;
        }

        public async Task<int> UpdateHobby(HobbyDto hobby)
        {
            int cnt=0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblhobbies", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@HobbyId", hobby.HobbyId);
                cmd.Parameters.AddWithValue("@HobbyName", hobby.HobbyName);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
