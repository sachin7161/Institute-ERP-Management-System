using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERPSystem_Services.Implementations
{
    public class EnquiriesService : IEnquiriesService
    {
        public async Task<int> AddEnquiry(EnquiryDto enquiry)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiries", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@CandidateName",enquiry.CandidateName );
                cmd.Parameters.AddWithValue("@EnquiryDate",enquiry.EnquiryDate );
                cmd.Parameters.AddWithValue("@QualificationId",enquiry.QualificationId );
                cmd.Parameters.AddWithValue("@EnquiryFors",enquiry.EnquiryFor );
                cmd.Parameters.AddWithValue("@LeadSources",enquiry.LeadSource );
                cmd.Parameters.AddWithValue("@EmployeeId", enquiry.EmployeeId);
                cmd.Parameters.AddWithValue("@InterestedTrainingMode",enquiry.IntrestingTrainingMode );
                cmd.Parameters.AddWithValue("@InterestedTopics", enquiry.IntrestTopic);
                cmd.Parameters.AddWithValue("@Status", enquiry.Status);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<int> DeleteEnquiry(int enquiryId)
        {
            int cnt=0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiries", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("EnquiryId",enquiryId);
                cnt=await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async Task<List<EnquiryDto>> GetAllDeletedEnquiries()
        {
            List<EnquiryDto>lst=new List<EnquiryDto>();
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd=new SqlCommand("sp_tblenquiries",con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr=await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EId = Convert.ToInt32(dr["EnquiryId"].ToString());
                    string Cname = dr["CandidateName"].ToString();
                    DateTime EnquiryDate = Convert.ToDateTime(dr["EnquiryDate"].ToString);
                    int QualificationId = Convert.ToInt32( dr["QualificationId"].ToString());
                    string QualificationName = dr["QualificationName"].ToString();
                    string EnquiryFors = dr["EnquiryFors"].ToString();
                    string LeadSource = dr["LeadSources"].ToString();
                    int employeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString() ;
                    string InterestedTrainingMode = dr["InterestedTrainingMode"].ToString() ;
                    string InterestedTopics = dr["InterestedTopics"].ToString();
                    string Status = dr["Status"].ToString();
                    EnquiryDto enquiry = new EnquiryDto()
                    {
                        EnquiryId = EId,
                        CandidateName = Cname,
                        EnquiryDate = EnquiryDate,
                        QualificationId = QualificationId,
                        QualificationName = QualificationName,
                        EnquiryFor = EnquiryFors,
                        LeadSource = LeadSource,
                        EmployeeId = employeeId,
                        EmployeeName = EmployeeName,
                        IntrestingTrainingMode = InterestedTrainingMode,
                        IntrestTopic=InterestedTopics,
                        Status=Status
                    };
                    lst.Add(enquiry);

                }
            }
            return lst;
        }

        public async Task<List<EnquiryDto>> GetAllEnquiries()
        {
            List<EnquiryDto> dlst = new List<EnquiryDto>();
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiries", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetDeleted");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EId = Convert.ToInt32(dr["EnquiryId"].ToString());
                    string Cname = dr["CandidateName"].ToString();
                    DateTime EnquiryDate = Convert.ToDateTime(dr["EnquiryDate"].ToString);
                    int QualificationId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string QualificationName = dr["QualificationName"].ToString();
                    string EnquiryFors = dr["EnquiryFors"].ToString();
                    string LeadSource = dr["LeadSources"].ToString();
                    int employeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    string InterestedTrainingMode = dr["InterestedTrainingMode"].ToString();
                    string InterestedTopics = dr["InterestedTopics"].ToString();
                    string Status = dr["Status"].ToString();
                    EnquiryDto enquiry = new EnquiryDto()
                    {
                        EnquiryId = EId,
                        CandidateName = Cname,
                        EnquiryDate = EnquiryDate,
                        QualificationId = QualificationId,
                        QualificationName = QualificationName,
                        EnquiryFor = EnquiryFors,
                        LeadSource = LeadSource,
                        EmployeeId = employeeId,
                        EmployeeName = EmployeeName,
                        IntrestingTrainingMode = InterestedTrainingMode,
                        IntrestTopic = InterestedTopics,
                        Status = Status
                    };
                    dlst.Add(enquiry);

                }
            }
            return dlst;
        }

        public async Task<EnquiryDto> GetEnquiry(int EnquiryId)
        {
            EnquiryDto enquiry = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiries", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int EId = Convert.ToInt32(dr["EnquiryId"].ToString());
                    string Cname = dr["CandidateName"].ToString();
                    DateTime EnquiryDate = Convert.ToDateTime(dr["EnquiryDate"].ToString);
                    int QualificationId = Convert.ToInt32(dr["QualificationId"].ToString());
                    string QualificationName = dr["QualificationName"].ToString();
                    string EnquiryFors = dr["EnquiryFors"].ToString();
                    string LeadSource = dr["LeadSources"].ToString();
                    int employeeId = Convert.ToInt32(dr["EmployeeId"].ToString());
                    string EmployeeName = dr["EmployeeName"].ToString();
                    string InterestedTrainingMode = dr["InterestedTrainingMode"].ToString();
                    string InterestedTopics = dr["InterestedTopics"].ToString();
                    string Status = dr["Status"].ToString();
                    enquiry = new EnquiryDto()
                    {
                        EnquiryId = EId,
                        CandidateName = Cname,
                        EnquiryDate = EnquiryDate,
                        QualificationId = QualificationId,
                        QualificationName = QualificationName,
                        EnquiryFor = EnquiryFors,
                        LeadSource = LeadSource,
                        EmployeeId = employeeId,
                        EmployeeName = EmployeeName,
                        IntrestingTrainingMode = InterestedTrainingMode,
                        IntrestTopic = InterestedTopics,
                        Status = Status
                    };
                    

                }
            }
            return enquiry;
        }

        public async Task<int> RestoreEnquiry(int enquiryId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiries", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("EnquiryId", enquiryId);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }

        public async  Task<int> UpdateEnquiry(EnquiryDto enquiry)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblenquiries", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@EnquiryId", enquiry.EnquiryId);
                cmd.Parameters.AddWithValue("@CandidateName", enquiry.CandidateName);
                cmd.Parameters.AddWithValue("@EnquiryDate", enquiry.EnquiryDate);
                cmd.Parameters.AddWithValue("@QualificationId", enquiry.QualificationId);
                cmd.Parameters.AddWithValue("@EnquiryFors", enquiry.EnquiryFor);
                cmd.Parameters.AddWithValue("@LeadSources", enquiry.LeadSource);
                cmd.Parameters.AddWithValue("@EmployeeId", enquiry.EmployeeId);
                cmd.Parameters.AddWithValue("@InterestedTrainingMode", enquiry.IntrestingTrainingMode);
                cmd.Parameters.AddWithValue("@InterestedTopics", enquiry.IntrestTopic);
                cmd.Parameters.AddWithValue("@Status", enquiry.Status);
                cnt = await cmd.ExecuteNonQueryAsync();
            }
            return cnt;
        }
    }
}
