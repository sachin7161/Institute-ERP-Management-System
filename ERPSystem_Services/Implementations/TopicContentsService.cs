using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class TopicContentsService : ITopicContentsService
    {
        public async Task<int> AddContent(TopicContentDto Tcontent)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@TopicId", Tcontent.TopicId);
                cmd.Parameters.AddWithValue("@ContentName",Tcontent.ContentName );
                cmd.Parameters.AddWithValue("@video_file", Tcontent.VideoFile);
                cmd.Parameters.AddWithValue("@ppts", Tcontent.Ppts);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteContent(int contentId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@ContentId",contentId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<TopicContentDto>> GetAllContent()
        {
           List<TopicContentDto> list = new List<TopicContentDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType= System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int ContentId = Convert.ToInt32(dr["ContentId"].ToString());
                    int TopicId = Convert.ToInt32(dr["TopicId"].ToString()) ;
                    string ContentName = dr["ContentName"].ToString();
                    string TopicName = dr["TopicName"].ToString();
                    string videoFile = dr["video_file"].ToString();
                    string PPt = dr["PPts"].ToString() ;

                    TopicContentDto dto = new TopicContentDto()
                    {
                        ContentId = ContentId,
                        TopicId = TopicId,
                        TopicName=TopicName,
                        ContentName = ContentName,
                        VideoFile = videoFile,
                        Ppts = PPt
                    };
                    list.Add(dto);
                }
               
            }
            return list;
        }

        public async Task<TopicContentDto> GetContentById(int contentId)
        {
            TopicContentDto content = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@ContentId", contentId);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int ContentId = Convert.ToInt32(dr["ContentId"].ToString());
                    int TopicId = Convert.ToInt32(dr["TopicId"].ToString());
                    string ContentName = dr["ContentName"].ToString();
                    string videoFile = dr["video_file"].ToString();
                    string PPt = dr["PPts"].ToString();

                   content = new TopicContentDto()
                    {
                        ContentId = ContentId,
                        TopicId = TopicId,
                        ContentName = ContentName,
                        VideoFile = videoFile,
                        Ppts = PPt
                    };
                    
                }

            }
            return content;
        }

        public async Task<List<TopicContentDto>> GetDeleteContetn()
        {
            List<TopicContentDto> dlist = new List<TopicContentDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int ContentId = Convert.ToInt32(dr["ContentId"].ToString());
                    int TopicId = Convert.ToInt32(dr["TopicId"].ToString());
                    string ContentName = dr["ContentName"].ToString();
                    string videoFile = dr["video_file"].ToString();
                    string PPt = dr["PPts"].ToString();

                    TopicContentDto dto = new TopicContentDto()
                    {
                        ContentId = ContentId,
                        TopicId = TopicId,
                        ContentName = ContentName,
                        VideoFile = videoFile,
                        Ppts = PPt
                    };
                    dlist.Add(dto);
                }

            }
            return dlist;
        }

        public async Task<int> RestoreContent(int contentId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@ContentId", contentId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateContent(TopicContentDto Tcontent)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@ContentId", Tcontent.ContentId);
                cmd.Parameters.AddWithValue("@TopicId", Tcontent.TopicId);
                cmd.Parameters.AddWithValue("@ContentName", Tcontent.ContentName);
                cmd.Parameters.AddWithValue("@video_file", Tcontent.VideoFile);
                cmd.Parameters.AddWithValue("@ppts", Tcontent.Ppts);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<TopicContentDto>> GetContentByTopicId(int topicId)
        {
            List<TopicContentDto> list = new List<TopicContentDto>();

            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_tbltopic_contents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@type", "GetByTopicId"); 
                cmd.Parameters.AddWithValue("@TopicId", topicId);

                SqlDataReader dr = await cmd.ExecuteReaderAsync();

                while (dr.Read())
                {
                    list.Add(new TopicContentDto()
                    {
                        ContentId = Convert.ToInt32(dr["ContentId"]),
                        ContentName = dr["ContentName"].ToString()
                    });
                }
            }

            return list;
        }
    }
}
