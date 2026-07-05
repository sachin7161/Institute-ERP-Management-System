using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class RolesService : IRolesService
    {
        public async Task<int> AddRole(RoleDto role)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteRole(int roleid)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@RoleId", roleid);
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<List<RoleDto>> GetAllRole()
        {
           List<RoleDto>lst=new List<RoleDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int RId = Convert.ToInt32(dr["RoleId"].ToString());
                    string RName=dr["Name"].ToString();

                    RoleDto role = new RoleDto()
                    {
                        RoleId = RId,
                        RoleName = RName
                    };
                    lst.Add(role);
                }
            }
            return lst;
        }

        public async Task<List<RoleDto>> GetDeletedRole()
        {
            List<RoleDto> dlst = new List<RoleDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int RId = Convert.ToInt32(dr["RoleId"].ToString());
                    string RName = dr["Name"].ToString();

                    RoleDto role = new RoleDto()
                    {
                        RoleId = RId,
                        RoleName = RName
                    };
                    dlst.Add(role);
                }
            }
            return dlst;
        }

        public async Task<RoleDto> GetRole(int roleid)
        {
            RoleDto role = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int RId = Convert.ToInt32(dr["RoleId"].ToString());
                    string RName = dr["Name"].ToString();

                     role = new RoleDto()
                    {
                        RoleId = RId,
                        RoleName = RName
                    };
                    
                }
            }
            return role;
        }

        public async Task<int> RestoreRole(int roleid)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@RoleId", roleid);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<int> UpdateRole(RoleDto role)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblroles", con);
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@RoleId",role.RoleId);
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
