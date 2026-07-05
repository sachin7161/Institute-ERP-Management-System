using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        public async Task<int> AddEmployee(EmployeeDto employee)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@Id",employee.Id);
                cmd.Parameters.AddWithValue("@EmployeeName",employee.EmployeeName );
                cmd.Parameters.AddWithValue("@Gender",employee.Gender );
                cmd.Parameters.AddWithValue("@MobileNumber", employee.MobileNumber);
                cmd.Parameters.AddWithValue("@Birthdate",employee.BirthDate );
                cmd.Parameters.AddWithValue("@AlternateNumber",employee.AlternateNumber );
                cmd.Parameters.AddWithValue("@CityId",employee.CityId );
                cmd.Parameters.AddWithValue("@EmployeeCode",employee.EmployeeCode );
                cmd.Parameters.AddWithValue("@BranchId",employee.BranchId );
                
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteEmployee(int employeeId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@Employeeid", employeeId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<EmployeeDto>> GetAllDeletedEmployee()
        {
            List<EmployeeDto> dlst = new List<EmployeeDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDelete");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EmployeeId = Convert.ToInt32(dr["Employeeid"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    string Gender = dr["Gender"].ToString();
                  
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime Birthdate =Convert.ToDateTime( dr["Birthdate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    string EmployeeCode = dr["EmployeeCode"].ToString();
                    int BranchId = Convert.ToInt32(dr["BranchId"].ToString());
                    
                    string ProfilePhot = dr["ProfilePhoto"].ToString() ;
                    string Id = dr["Id"].ToString();

                    EmployeeDto Employee = new EmployeeDto()
                    {
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        Gender = Gender,
                     
                        MobileNumber = MobileNumber,
                        BirthDate = Birthdate,
                        AlternateNumber = AlternateNumber,
                        CityId = CityId,
                        CityName = CityName,
                        EmployeeCode = EmployeeCode,
                        BranchId = BranchId,
                        Id=Id,
                       
                    };
                    dlst.Add(Employee);

                }


            }
            return dlst;
        }

        public async Task<List<EmployeeDto>> GetAllEmployees()
        {
            List<EmployeeDto> lst = new List<EmployeeDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EmployeeId = Convert.ToInt32(dr["Employeeid"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    string Gender = dr["Gender"].ToString();
                   
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime Birthdate =Convert.ToDateTime (dr["Birthdate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    string EmployeeCode = dr["EmployeeCode"].ToString();
                    int BranchId = Convert.ToInt32(dr["BranchId"].ToString());
                
                   
                    string Id=dr["Id"].ToString();

                    EmployeeDto Employee = new EmployeeDto()
                    {
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        Gender = Gender,
                        
                        MobileNumber = MobileNumber,
                        BirthDate = Birthdate,
                        AlternateNumber = AlternateNumber,
                        CityId = CityId,
                        CityName = CityName,
                        EmployeeCode = EmployeeCode,
                        BranchId = BranchId,
                        
                       
                        Id=Id
                    };
                    lst.Add(Employee);

                }


            }
            return lst;
        }

        public async Task<EmployeeDto> GetEmployee(int employeeId)
        {
            EmployeeDto employee = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EmployeeId = Convert.ToInt32(dr["Employeeid"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    string Gender = dr["Gender"].ToString();
                   
                    string MobileNumber = dr["MobileNumber"].ToString();
                    DateTime Birthdate = Convert.ToDateTime(dr["Birthdate"].ToString());
                    string AlternateNumber = dr["AlternateNumber"].ToString();
                    int CityId = Convert.ToInt32(dr["CityId"].ToString());
                    string CityName = dr["CityName"].ToString();
                    string EmployeeCode = dr["EmployeeCode"].ToString();
                    int BranchId = Convert.ToInt32(dr["BranchId"].ToString());
                    string Id = dr["Id"].ToString();
                    

                    employee = new EmployeeDto()
                    {
                        EmployeeId = EmployeeId,
                        EmployeeName = EmployeeName,
                        Gender = Gender,
                        
                        MobileNumber = MobileNumber,
                        BirthDate = Birthdate,
                        AlternateNumber = AlternateNumber,
                        CityId = CityId,
                        CityName = CityName,
                        EmployeeCode = EmployeeCode,
                        BranchId = BranchId,
                        Id=Id
                    };
                    

                }


            }
            return employee;
        }

        public async Task<int> RestoreEmployee(int employeeId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@Employeeid", employeeId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateEmployee(EmployeeDto employee)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblemployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                cmd.Parameters.AddWithValue("@Id", employee.Id);
                cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                cmd.Parameters.AddWithValue("@Gender", employee.Gender);
               
                cmd.Parameters.AddWithValue("@MobileNumber", employee.MobileNumber);
                cmd.Parameters.AddWithValue("@Birthdate", employee.BirthDate);
                cmd.Parameters.AddWithValue("@AlternateNumber", employee.AlternateNumber);
                cmd.Parameters.AddWithValue("@CityId", employee.CityId);
                cmd.Parameters.AddWithValue("@EmployeeCode", employee.EmployeeCode);
                
                cmd.Parameters.AddWithValue("@BranchId", employee.BranchId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
