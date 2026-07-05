using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class EmployeeRoleService : IEmployeeRoleService
    {
        public async Task<int> AddEmployeeRole(EmployeeRoleDto emprole)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@EmployeeId",emprole.EmployeeId);
                cmd.Parameters.AddWithValue("@RoleId", emprole.RoleId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteEmployeeRole(int emproleId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@EmployeeRoleId",emproleId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<EmployeeRoleDto>> GetAllEmployeRole()
        {
            List<EmployeeRoleDto> list = new List<EmployeeRoleDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
               SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EmployeeRoleId = Convert.ToInt32(dr["EmployeeRoleId"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    int ERoleId = Convert.ToInt32(dr["RoleId"].ToString());
                    string ERoleName = dr["RoleName"].ToString();

                    EmployeeRoleDto emprole = new EmployeeRoleDto()
                    {
                        EmployeeRoleId = EmployeeRoleId,
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        RoleId = ERoleId,
                        RoleName = ERoleName
                    };
                    list.Add(emprole);
                }
            }
            return list;
        }

        public async Task<List<EmployeeRoleDto>> GetDeleteEmployeeRole()
        {
            List<EmployeeRoleDto> dlist = new List<EmployeeRoleDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EmployeeRoleId = Convert.ToInt32(dr["EmployeeRoleId"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    int ERoleId = Convert.ToInt32(dr["RoleId"].ToString());
                    string ERoleName = dr["RoleName"].ToString();

                    EmployeeRoleDto emprole = new EmployeeRoleDto()
                    {
                        EmployeeRoleId = EmployeeRoleId,
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        RoleId = ERoleId,
                        RoleName = ERoleName
                    };
                    dlist.Add(emprole);
                }
            }
            return dlist;
        }

        public async Task<EmployeeRoleDto> GetEmployee(int emproleId)
        {
            EmployeeRoleDto emp = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EmployeeRoleId = Convert.ToInt32(dr["EmployeeRoleId"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    int ERoleId = Convert.ToInt32(dr["RoleId"].ToString());
                    string ERoleName = dr["RoleName"].ToString();

                   emp = new EmployeeRoleDto()
                    {
                        EmployeeRoleId = EmployeeRoleId,
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        RoleId = ERoleId,
                        RoleName = ERoleName
                    };
                    
                }
            }
            return emp;
        }

        public async Task<int> RestoreEmployeeRole(int emproleId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@EmployeeRoleId", emproleId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateEmployeeRole(EmployeeRoleDto emprole)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployee_roles", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@EmployeeRoleId", emprole.EmployeeRoleId);
                cmd.Parameters.AddWithValue("@EmployeeId", emprole.EmployeeId);
                cmd.Parameters.AddWithValue("@RoleId", emprole.RoleId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
