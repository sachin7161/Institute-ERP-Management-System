using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class BatchServices : IBatchServices
    {
        public async Task<int> AddBatch(BatchDto batch)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@BatchName",batch.BatchName);
                cmd.Parameters.AddWithValue("@TopicId",batch.TopicId);
                cmd.Parameters.AddWithValue("@StartDate", batch.StartDate);
                cmd.Parameters.AddWithValue("@StartTime",batch.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", batch.EndTime);
                cmd.Parameters.AddWithValue("@EmployeeId",batch.EmployeeId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        } 

        public async Task<int> DeleteBatch(int batchId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@BatchId",batchId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<BatchDto>> GetAllBatch()
        {
            List<BatchDto>lst=new List<BatchDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int batchid = Convert.ToInt32(dr["BatchId"].ToString());
                    string batchname = dr["BatchName"].ToString();
                    int topicid = Convert.ToInt32(dr["TopicId"].ToString());
                    string topicname = dr["TopicName"].ToString();
                    DateTime StratDate = Convert.ToDateTime(dr["StartDate"].ToString());
                    TimeOnly starttime = TimeOnly.Parse(dr["StartTime"].ToString());
                    TimeOnly endtime = TimeOnly.Parse(dr["EndTime"].ToString());
                    int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string ename = dr["EmployeeName"].ToString();
                    BatchDto b = new BatchDto()
                    {
                        BatchId = batchid,
                        BatchName=batchname,
                        TopicId=topicid,
                        TopicName=topicname,
                        StartDate=StratDate,
                        StartTime=starttime,
                        EndTime=endtime,
                        EmployeeId=eid,
                        EmployeeName=ename
                    };
                    lst.Add(b);
                }
            }
            return lst;
        }

        public async Task<BatchDto> GetById(int batchId)
        {
            BatchDto b = null; 
            using(SqlConnection con=new SqlConnection(Database.ConnectionString)) { 
                con.Open();
            SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@type", "GetById");
            cmd.Parameters.AddWithValue("@BatchId", batchId);
            SqlDataReader dr = await cmd.ExecuteReaderAsync();
            while (dr.Read())
            {
                int batchid = Convert.ToInt32(dr["BatchId"].ToString());
                string batchname = dr["BatchName"].ToString();
                int topicid = Convert.ToInt32(dr["TopicId"].ToString());
                string topicname = dr["TopicName"].ToString();
                DateTime StratDate = Convert.ToDateTime(dr["StartDate"].ToString());
                TimeOnly starttime = TimeOnly.Parse(dr["StartTime"].ToString());
                TimeOnly endtime = TimeOnly.Parse(dr["EndTime"].ToString());
                int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                string ename = dr["EmployeeName"].ToString();
                 b = new BatchDto()
                {
                    BatchId = batchid,
                    BatchName = batchname,
                    TopicId = topicid,
                    TopicName = topicname,
                    StartDate = StratDate,
                    StartTime = starttime,
                    EndTime = endtime,
                    EmployeeId = eid,
                    EmployeeName = ename
                };
                
            }
        }
            return b;
        }

        public async Task<List<BatchDto>> GetDeleted()
        {
            List<BatchDto> lst = new List<BatchDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString)) { 
            con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@type", "GetDeleted");
            SqlDataReader dr = await cmd.ExecuteReaderAsync();
            while (dr.Read())
            {
                int batchid = Convert.ToInt32(dr["BatchId"].ToString());
                string batchname = dr["BatchName"].ToString();
                int topicid = Convert.ToInt32(dr["TopicId"].ToString());
                string topicname = dr["TopicName"].ToString();
                DateTime StratDate = Convert.ToDateTime(dr["StratDate"].ToString());
                TimeOnly starttime = TimeOnly.Parse(dr["StartTime"].ToString());
                TimeOnly endtime = TimeOnly.Parse(dr["EndTime"].ToString());
                int eid = Convert.ToInt32(dr["EmployeeId"].ToString());
                string ename = dr["EmployeeName"].ToString();
                BatchDto b = new BatchDto()
                {
                    BatchId = batchid,
                    BatchName = batchname,
                    TopicId = topicid,
                    TopicName = topicname,
                    StartDate = StratDate,
                    StartTime = starttime,
                    EndTime = endtime,
                    EmployeeId = eid,
                    EmployeeName = ename
                };
                lst.Add(b);
            }
        }
            return lst;
        }

        public async Task<int> RestoreBatch(int batchId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open(); 
                SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@BatchId", batchId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateBatch(BatchDto batch)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_TblBatches", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@BatchId", batch.BatchId);
                cmd.Parameters.AddWithValue("@BatchName", batch.BatchName);
                cmd.Parameters.AddWithValue("@TopicId", batch.TopicId);
                cmd.Parameters.AddWithValue("@StartDate", batch.StartDate);
                cmd.Parameters.AddWithValue("@StartTime", batch.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", batch.EndTime);
                cmd.Parameters.AddWithValue("@EmployeeId", batch.EmployeeId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
