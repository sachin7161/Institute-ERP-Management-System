using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class TrainingTopicsService : ITrainingTopicsService
    {
        public async Task<int> AddTrainingTopic(TrainingTopicDto TTopic)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
               // cmd.Parameters.AddWithValue("@CourseId", TTopic.CourseId);
                cmd.Parameters.AddWithValue("@TopicName", TTopic.TopicName);
                cmd.Parameters.AddWithValue("@pdfFile", TTopic.PdfFile);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteTrainingTopic(int TopicId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@TopicId", TopicId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<TrainingTopicDto>> GetAllTrainingeTopic()
        {
            List<TrainingTopicDto>lst=new List<TrainingTopicDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int TopicId = Convert.ToInt32(dr["TopicId"].ToString());
                    string TopicName = dr["TopicName"].ToString();
                    string PdfFile = dr["pdfFile"].ToString();
                    TrainingTopicDto tdata = new TrainingTopicDto()
                    {
                        TopicId = TopicId,
                        TopicName = TopicName,
                        PdfFile = PdfFile
                    };
                    lst.Add(tdata);
                }
            }
            return lst;
        }

        public async Task<List<TrainingTopicDto>> GetDeletedTrainingTopic()
        {
            List<TrainingTopicDto> dlst = new List<TrainingTopicDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int TopicId = Convert.ToInt32(dr["TopicId"].ToString());
                    string TopicName = dr["TopicName"].ToString();
                    string PdfFile = dr["pdfFile"].ToString();
                    TrainingTopicDto tdata = new TrainingTopicDto()
                    {
                        TopicId = TopicId,
                        TopicName = TopicName,
                        PdfFile = PdfFile
                    };
                    dlst.Add(tdata);
                }
            }
            return dlst;
        }

        public async Task<TrainingTopicDto> GetTrainingTopic(int TopicId)
        {
            TrainingTopicDto TopicData = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@TopicId", TopicId);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int topicId = Convert.ToInt32(dr["TopicId"].ToString());
                    string TopicName = dr["TopicName"].ToString();
                    string PdfFile = dr["pdfFile"].ToString();
                     TopicData = new TrainingTopicDto()
                    {
                        TopicId = TopicId,
                        TopicName = TopicName,
                        PdfFile = PdfFile
                    };
                    
                }
            }
            return TopicData;
        }

        public async Task<int> RestoreTopic(int TopicId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@TopicId", TopicId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateTrainingTopic(TrainingTopicDto TTopic)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltraining_topics", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@TopicId", TTopic.TopicId);
                cmd.Parameters.AddWithValue("@TopicName", TTopic.TopicName);
                cmd.Parameters.AddWithValue("@pdfFile", TTopic.PdfFile);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
