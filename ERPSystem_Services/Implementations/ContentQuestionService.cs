using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class ContentQuestionService : IContentQuestionService
    {
        public async Task<int> AddContentQuestion(ContentQuestionDto contentQuestion)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@ContentId",contentQuestion.ContentId);
                cmd.Parameters.AddWithValue("@Question",contentQuestion.Question );
                cmd.Parameters.AddWithValue("@Option1",contentQuestion.Option1 );
                cmd.Parameters.AddWithValue("@Option2", contentQuestion.Option2);
                cmd.Parameters.AddWithValue("@Option3",contentQuestion.Option3 );
                cmd.Parameters.AddWithValue("@Option4",contentQuestion.Option4 );
                cmd.Parameters.AddWithValue("@CorrectOptionNumber",contentQuestion.CorrectOptionNumber );
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<int> DeleteContentQuestion(int questionId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure ;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@QuestionId", questionId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<ContentQuestionDto>> GetAllContentQuestions()
        {
            List<ContentQuestionDto> lst = new List<ContentQuestionDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetAll");

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    ContentQuestionDto dto = new ContentQuestionDto()
                    {
                        QuestionId = Convert.ToInt32(dr["QuestionId"]),
                        ContentId = Convert.ToInt32(dr["ContentId"]),
                        TopicId = Convert.ToInt32(dr["TopicId"]),
                        ContentName = dr["ContentName"].ToString(),
                        Question = dr["Question"].ToString(),
                        Option1 = dr["Option1"].ToString(),
                        Option2 = dr["Option2"].ToString(),
                        Option3 = dr["Option3"].ToString(),
                        Option4 = dr["Option4"].ToString(),
                        CorrectOptionNumber = Convert.ToInt32(dr["CorrectOptionNumber"])
                    };

                    lst.Add(dto);
                }
            }

            return lst;
        }

        public async Task<ContentQuestionDto> GetContentQuestion(int questionId)
        {
            ContentQuestionDto qs = null;

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetById");

                cmd.Parameters.AddWithValue("@QuestionId", questionId);

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    qs = new ContentQuestionDto()
                    {
                        QuestionId = Convert.ToInt32(dr["QuestionId"]),
                        ContentId = Convert.ToInt32(dr["ContentId"]),
                        TopicId = Convert.ToInt32(dr["TopicId"]),
                        ContentName = dr["ContentName"].ToString(),
                        Question = dr["Question"].ToString(),
                        Option1 = dr["Option1"].ToString(),
                        Option2 = dr["Option2"].ToString(),
                        Option3 = dr["Option3"].ToString(),
                        Option4 = dr["Option4"].ToString(),
                        CorrectOptionNumber = Convert.ToInt32(dr["CorrectOptionNumber"])
                    };
                }
            }

            return qs;
        }

        public async Task<List<ContentQuestionDto>> GetDeletedQiestion()
        {
            List<ContentQuestionDto> dlst = new List<ContentQuestionDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int questionid = Convert.ToInt32(dr["QuestionId"].ToString());
                    int contentId = Convert.ToInt32(dr["ContentId"].ToString());
                    string contentname = dr["ContentName"].ToString();
                    string question = dr["Question"].ToString();
                    string option1 = dr["Option1"].ToString();
                    string option2 = dr["Option2"].ToString();
                    string option3 = dr["Option3"].ToString();
                    string option4 = dr["Option4"].ToString();
                    int correctOptionNumber = Convert.ToInt32(dr["CorrectOPtionNumber"].ToString());
                    ContentQuestionDto dto = new ContentQuestionDto()
                    {
                        QuestionId = questionid,
                        ContentId = contentId,
                        ContentName = contentname,
                        Question = question,
                        Option1 = option1,
                        Option2 = option2,
                        Option3 = option3,
                        Option4 = option4,
                        CorrectOptionNumber = correctOptionNumber
                    };
                    dlst.Add(dto);
                }
            }
            return dlst;
        }

        public async Task<int> RestoreContentQuestion(int questionId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@QuestionId", questionId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateContentQuestion(ContentQuestionDto contentQuestion)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblcontent_questions", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@QuestionId", contentQuestion.QuestionId);
                cmd.Parameters.AddWithValue("@ContentId", contentQuestion.ContentId);
                cmd.Parameters.AddWithValue("@Question", contentQuestion.Question);
                cmd.Parameters.AddWithValue("@Option1", contentQuestion.Option1);
                cmd.Parameters.AddWithValue("@Option2", contentQuestion.Option2);
                cmd.Parameters.AddWithValue("@Option3", contentQuestion.Option3);
                cmd.Parameters.AddWithValue("@Option4", contentQuestion.Option4);
                cmd.Parameters.AddWithValue("@CorrectOptionNumber", contentQuestion.CorrectOptionNumber);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }
    }
}
