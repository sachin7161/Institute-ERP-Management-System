using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class QualificationService : IQualificationService
    {
        public async Task<int> AddQuelification(QualificationDto Qualification)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblqualifications", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@QualificationName", Qualification.QualificationName);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteQualification(int QualificationId)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblqualifications",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@QualificationId", QualificationId);
                cnt=await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<QualificationDto> GetQualification(int QualificationId)
        {
            QualificationDto qu = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblqualifications", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@QualificationId",QualificationId);
                SqlDataReader dr= await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int qid = Convert.ToInt32(dr["QualificationId"].ToString());
                    string qname = (dr["QualificationName"].ToString());

                   qu = new QualificationDto()
                   {
                        QualificationId = qid,
                        QualificationName = qname
                    };
                }

            }
            return qu;
        }

        public async Task<List<QualificationDto>> GetAllQualifications()
        {
            List<QualificationDto> list = new List<QualificationDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblqualifications", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=cmd.ExecuteReader();
                while (dr.Read())
                {
                    int qid = Convert.ToInt32(dr["QualificationId"].ToString());
                    string qname = (dr["QualificationName"].ToString());
                    QualificationDto q = new QualificationDto()
                    {
                        QualificationId = qid,
                        QualificationName = qname
                    };
                    list.Add(q);
                }

            }
            return list;
        }

        public async Task<int> RestoreQualification(int qualificationid)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblqualifications", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure ;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@QualificationId", qualificationid);
                cnt= await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> UpdateQualification(QualificationDto Qualification)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblqualifications", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure ;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("QualificationId",Qualification.QualificationId);
                cmd.Parameters.AddWithValue("QualificationName",Qualification.QualificationName);
                cnt= await cmd.ExecuteNonQueryAsync();
            }
            return cnt ;
        }

        public async Task<List<QualificationDto>> GetDeletedQualification()
        {
            List<QualificationDto> dlist = new List<QualificationDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblqualifications", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int qid = Convert.ToInt32(dr["QualificationId"].ToString());
                    string qname = (dr["QualificationName"].ToString());
                    QualificationDto q = new QualificationDto()
                    {
                        QualificationId = qid,
                        QualificationName = qname
                    };
                    dlist.Add(q);
                }

            }
            return dlist;
        }
    }
}
