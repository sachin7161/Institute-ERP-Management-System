using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class BatchStudentsServices : IBatchStudents
    {
        public async Task<int> AddBatchStudent(BatchStudentDto batchStudent)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblBatchStudents", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@BatchId", batchStudent.BatchId);
                cmd.Parameters.AddWithValue("@RegistrationId",batchStudent.RegistrationId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteBatchStudent(int batchStudentId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblBatchStudents", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "Delete");
                cmd.Parameters.AddWithValue("@BatchStudentId",batchStudentId);  
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<BatchStudentDto>> GetAllBatchStudents()
        {
            List<BatchStudentDto> lst = new List<BatchStudentDto>();
            using (SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblBatchStudents",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();    
                while (dr.Read())
                {
                   int batchstudenid = Convert.ToInt32(dr["BatchStudentId"].ToString());
                    int BatchId = Convert.ToInt32(dr["BatchId"].ToString())  ;
                    string batchname = dr["BatchName"].ToString() ;
                    int registrationid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    int StudentId = Convert.ToInt32(dr["StudentId"].ToString());
                    string studentname = dr["StudentName"].ToString();
                    BatchStudentDto bs = new BatchStudentDto()
                    {
                        BatchStudentId = batchstudenid,
                        BatchId=BatchId,
                        BatchName=batchname,
                        RegistrationId=registrationid,
                        StudentId=StudentId,
                        StudentName=studentname

                    };
                    lst.Add(bs);    
                }
            }
            return lst;
        }

        public async Task<BatchStudentDto> GetBYIdBatchStudents(int batchStudentId)
        {
            BatchStudentDto bt=null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblBatchStudents", con);
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int batchstudenid = Convert.ToInt32(dr["BatchStudentId"].ToString());
                    int BatchId = Convert.ToInt32(dr["BatchId"].ToString());
                    string batchname = dr["BatchName"].ToString();
                    int registrationid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    int StudentId = Convert.ToInt32(dr["StudentId"].ToString());
                    string studentname = dr["StudentName"].ToString();
                     bt = new BatchStudentDto()
                    {
                        BatchStudentId = batchstudenid,
                        BatchId = BatchId,
                        BatchName = batchname,
                        RegistrationId = registrationid,
                        StudentId = StudentId,
                        StudentName = studentname

                    };
                    
                }
            }
            return bt;
        }

        public async Task<List<BatchStudentDto>> GetDeleted()
        {
            List<BatchStudentDto> lst = new List<BatchStudentDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblBatchStudents", con);
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int batchstudenid = Convert.ToInt32(dr["BatchStudentId"].ToString());
                    int BatchId = Convert.ToInt32(dr["BatchId"].ToString());
                    string batchname = dr["BatchName"].ToString();
                    int registrationid = Convert.ToInt32(dr["RegistrationId"].ToString());
                    int StudentId = Convert.ToInt32(dr["StudentId"].ToString());
                    string studentname = dr["StudentName"].ToString();
                    BatchStudentDto bs = new BatchStudentDto()
                    {
                        BatchStudentId = batchstudenid,
                        BatchId = BatchId,
                        BatchName = batchname,
                        RegistrationId = registrationid,
                        StudentId = StudentId,
                        StudentName = studentname

                    };
                    lst.Add(bs);
                }
            }
            return lst;
        }

        public async Task<int> RestoreBatchStudent(int batchStudentId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblBatchStudents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Type", "Restore");
                cmd.Parameters.AddWithValue("@BatchStudentId", batchStudentId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateBatchStudent(BatchStudentDto batchStudent)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblBatchStudents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@BatchStudentId", batchStudent.BatchStudentId);
                cmd.Parameters.AddWithValue("@BatchId", batchStudent.BatchId);
                cmd.Parameters.AddWithValue("@RegistrationId", batchStudent.RegistrationId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
