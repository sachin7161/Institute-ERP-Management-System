using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class AccountService : IAccountService
    {
public async Task<EmployeeDetailsDto> EmployeeLogin(EmployeeLoginDto login)
        {
            EmployeeDetailsDto employee = null;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_CheckEmployeeLogin", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("EmployeeCode",login.EmployeeCode);
                cmd.Parameters.AddWithValue("@Password", login.Password);
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int RoleId = Convert.ToInt32(dr["RoleId"].ToString());
                    string RoleName = dr["RoleName"].ToString();
                    int EroleId = Convert.ToInt32(dr["EmployeeRoleId"].ToString());
                    int EmployeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    string Gender = dr["Gender"].ToString();
                    string EmailAddress = dr["EmailAddress"].ToString();
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime BirthDate = Convert.ToDateTime(dr["BirthDate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    string EmployeeCode = dr["EmployeeCode"].ToString();
                    int branchId = Convert.ToInt32(dr["BranchId"].ToString());
                    string BranchCode = dr["BranchCode"].ToString();
                    string ProfilePhoto = dr["ProfilePhoto"].ToString();

                    employee = new EmployeeDetailsDto
                    {
                        RoleId = RoleId,
                        RoleName = RoleName,
                        EmployeeRoleId = EroleId,
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        Gender = Gender,
                        EmailAddress = EmailAddress,
                        MobileNumber = MobileNumber,
                        BirthDate = BirthDate,
                        AlternateNumber = AlternateNumber,
                        CityId = CityId,
                        CityName = CityName,
                        EmployeeCode = EmployeeCode,
                        BranchId = branchId,
                        BranchCode = BranchCode,
                        ProfilePhoto = ProfilePhoto,
                    };

                }
            }
            return employee;
        }
    }
}
