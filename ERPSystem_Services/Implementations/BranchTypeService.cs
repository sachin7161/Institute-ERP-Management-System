using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class BranchTypeService : IBranchTypeService
    {
        public async Task<int> AddBranchType(BranchTypeDto branchType)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@BranchType", branchType.BranchType);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeletBranchType(int branchTypeId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@BranchTypeId", branchTypeId);
               cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<BranchTypeDto> GetBranchType( int branchtypeId)
        {
            BranchTypeDto branch = null;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("branchtypeId", branchtypeId);
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int BtId = Convert.ToInt32(dr["BranchTypeId"].ToString());
                    string BType = (dr["BranchType"].ToString());
                    branch = new BranchTypeDto()
                    {
                        BranchTypeId = BtId,
                        BranchType = BType
                    };
                }
            }
            return branch;
        }

        public async Task<List<BranchTypeDto>> GetAllBranchTypes()
        {
            List<BranchTypeDto>lst=new List<BranchTypeDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int BtId = Convert.ToInt32(dr["BranchTypeId"].ToString());
                    string BType = (dr["BranchType"].ToString());
                    BranchTypeDto dto=new BranchTypeDto()
                    {
                        BranchTypeId = BtId,
                        BranchType = BType
                    };
                    lst.Add(dto);
                }
            }
            return lst;
        }

        public async Task<List<BranchTypeDto>> GetDeletedBranchType()
        {
            List<BranchTypeDto> dlst = new List<BranchTypeDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int BtId = Convert.ToInt32(dr["BranchTypeId"].ToString());
                    string BType = (dr["BranchType"].ToString());
                    BranchTypeDto dto = new BranchTypeDto()
                    {
                        BranchTypeId = BtId,
                        BranchType = BType
                    };
                    dlst.Add(dto);
                }
            }
            return dlst;
        }

        public async Task<int> RestoredBranchType(int branchTypeId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@BranchTypeId", branchTypeId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateBranchType(BranchTypeDto branchType)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblbranch_types", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@BranchTypeId", branchType.BranchTypeId);
                cmd.Parameters.AddWithValue("@BranchType", branchType.BranchType);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
