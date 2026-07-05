using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class BrancheService : IBrancheService
    {
        public async Task<int> AddBranch(BranchDto branch)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@BranchName",branch.BranchName);
                cmd.Parameters.AddWithValue("@BranchTypeId", branch.BranchTypeId);
                cmd.Parameters.AddWithValue("@CityId", branch.CityId);
                cmd.Parameters.AddWithValue("@Address", branch.Address);
                cmd.Parameters.AddWithValue("@ContactNumber", branch.ContactNumber);
                cmd.Parameters.AddWithValue("@EmailAddress", branch.EmailAddress);
                cmd.Parameters.AddWithValue("@BranchCode", branch.BranchCode);
                cnt =await cmd.ExecuteNonQueryAsync();
                

            }
            return cnt;
        }

        public async Task<List<BranchDto>> DeletedAllBranch()
        {
            List<BranchDto> Dlst = new List<BranchDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int Bid = Convert.ToInt32(dr["BranchId"].ToString());
                    int BTypeId = Convert.ToInt32(dr["BranchTypeId"].ToString());
                    int Cid = Convert.ToInt32(dr["CityId"].ToString());
                    string BranchType = (dr["BranchType"].ToString());
                    string CityName = (dr["CityName"].ToString());
                    string Address = (dr["Address"].ToString());
                    string ContactNumber = (dr["ContactNumber"].ToString());
                    string EmailAddress = (dr["EmailAddress"].ToString());
                    string BranchCode = (dr["BranchCode"].ToString());
                    string BranchName = (dr["BranchName"].ToString());

                    BranchDto branch = new BranchDto()
                    {
                        BranchId = Bid,
                        BranchTypeId = BTypeId,
                        BranchType = BranchType,
                        CityId = Cid,
                        CityName = CityName,
                        Address = Address,
                        ContactNumber = ContactNumber,
                        EmailAddress = EmailAddress,
                        BranchCode = BranchCode,
                        BranchName=BranchName
                    };
                    Dlst.Add(branch);
                }



            }
            return Dlst;
        }

        public async Task<int> DeleteBranch(int branchId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cnt = await cmd.ExecuteNonQueryAsync();


            }
            return cnt;
        }

        public async Task<List<BranchDto>> GetAllBranches()
        {
            List<BranchDto>lst=new List<BranchDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int Bid = Convert.ToInt32(dr["BranchId"].ToString());
                    int BTypeId = Convert.ToInt32(dr["BranchTypeId"].ToString());
                    int Cid = Convert.ToInt32(dr["CityId"].ToString());
                    string BranchType = (dr["BranchType"].ToString());
                    string CityName = (dr["CityName"].ToString());
                    string Address = (dr["Address"].ToString());
                    string ContactNumber = (dr["ContactNumber"].ToString());
                    string EmailAddress = (dr["EmailAddress"].ToString());
                    string BranchCode = (dr["BranchCode"].ToString());
                    string BranchName = (dr["BranchName"].ToString());

                   BranchDto branch = new BranchDto()
                    {
                        BranchId = Bid,
                        BranchTypeId = BTypeId,
                        BranchType = BranchType,
                        CityId = Cid,
                        CityName = CityName,
                        Address = Address,
                        ContactNumber = ContactNumber,
                        EmailAddress = EmailAddress,
                        BranchCode = BranchCode,
                        BranchName=BranchName
                    };
                    lst.Add(branch);
                }



            }
            return lst;
        }

        public async Task<BranchDto> GetBranch(int branchId)
        {
           BranchDto branch = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int Bid = Convert.ToInt32(dr["BranchId"].ToString());
                    int BTypeId = Convert.ToInt32(dr["BranchTypeId"].ToString());
                    int Cid = Convert.ToInt32(dr["CityId"].ToString());
                    string BranchType = (dr["BranchType"].ToString());
                    string CityName = (dr["CityName"].ToString());
                    string Address = (dr["Address"].ToString()) ;
                    string ContactNumber = (dr["ContactNumber"].ToString());
                    string EmailAddress = (dr["EmailAddress"].ToString());
                    string BranchCode = (dr["BranchCode"].ToString());
                    string BranchName = dr["BranchName"].ToString();
                    branch = new BranchDto()
                    {
                        BranchId = Bid,
                        BranchTypeId = BTypeId,
                        BranchType = BranchType,
                        CityId = Cid,
                        CityName = CityName,
                        Address = Address,
                        ContactNumber = ContactNumber,
                        EmailAddress = EmailAddress,
                        BranchCode = BranchCode,
                        BranchName=BranchName
                    };
                }
                


            }
            return branch;
        }

        public async Task<int> RestoreBranch(int branchId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateBranch(BranchDto branch)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@BranchId", branch.BranchId);
                cmd.Parameters.AddWithValue("@BranchTypeId", branch.BranchTypeId);
                cmd.Parameters.AddWithValue("@BranchType", branch.BranchType);
                cmd.Parameters.AddWithValue("@CityId", branch.CityId);
                cmd.Parameters.AddWithValue("@CityName", branch.CityName);
                cmd.Parameters.AddWithValue("@Address", branch.Address);
                cmd.Parameters.AddWithValue("@ContactNumber", branch.ContactNumber);
                cmd.Parameters.AddWithValue("@EmailAddress", branch.EmailAddress);
                cmd.Parameters.AddWithValue("@BranchCode", branch.BranchCode);
                cmd.Parameters.AddWithValue("@BranchName",branch.BranchName);
                cnt = await cmd.ExecuteNonQueryAsync();


            }
            return cnt;
        }
    }
}
