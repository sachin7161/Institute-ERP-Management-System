using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class EmployeeEmailService: IEmployeeEmailService
    {
        public async Task ChangeEmployeePassword(EmployeeChangePasswordDto em)
        {
            EmployeeDto et = null;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_ChangeEmployeePassword", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", em.Id);
                cmd.Parameters.AddWithValue("@NewPassword", em.NewPassword);
                int rows = await cmd.ExecuteNonQueryAsync();

                if (rows == 0)
                {
                    throw new Exception("Password update failed");
                }
            }
        } 

        public async Task<UserDto> GetEmployeeByEmail(string email)
        {
            UserDto us = null;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_GetEmployeeByEmail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmailAddress", email);

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                if (dr.Read())
                {
                    string username = dr["UserName"].ToString();
                    string Email = dr["Email"].ToString();
                    string id = dr["Id"].ToString();

                    us = new UserDto()
                    {
                        UserName=username,
                        Email=Email,
                        Id=id
                    };
                }
            }

            return us;
        }

         public async Task<UserDto> GetEmployeeById(string userId)
        {
            UserDto us = null;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_GetEmployeeById", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                if (dr.Read())
                {
                    string username = dr["UserName"].ToString();
                    string Email = dr["Email"].ToString();
                    string id = dr["Id"].ToString();

                    us = new UserDto()
                    {
                        UserName = username,
                        Email = Email,
                        Id = id
                    };
                }
            }


            return us;
        }

        
    }
}
