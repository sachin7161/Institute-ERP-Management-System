using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class ProfileService : IProfileService
    {
        public async Task<int> ChangeProfilePhoto(ChangeProfilePhotoDto p)
        {
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                await con.OpenAsync();

                SqlCommand cmd = new SqlCommand("sp_ChangeProfilePhoto", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", p.UserId);
                cmd.Parameters.AddWithValue("@ProfilePhoto", p.PhotoUrl);

                int rows = await cmd.ExecuteNonQueryAsync();

                return rows; 
            }
        }
    }
}
