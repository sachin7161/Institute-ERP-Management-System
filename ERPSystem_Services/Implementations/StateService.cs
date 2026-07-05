using ERPSystem_Dtos;
using ERPSystem_Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Data;
namespace ERPSystem_Services.Implementations
{
    public class StateService : IStateService
    {
        public async Task<int> AddState(StateDto state)
        {
            int cnt = 0;
            using(SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@StateName", state.StateName);
                 cnt =await cmd.ExecuteNonQueryAsync();

            }
            return cnt;

        }

        public async Task<int> DeleteState(int Id)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Delete");
                cmd.Parameters.AddWithValue("@StateId",Id);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }

        public async Task<StateDto> GetState(int Id)
        {
            StateDto st = null;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetById");
                cmd.Parameters.AddWithValue("@StateId", Id);
                SqlDataReader dr = await cmd.ExecuteReaderAsync();
                if (dr.Read())
                {
                    int SId = Convert.ToInt32(dr["StateId"].ToString());
                    string SName = dr["StateName"].ToString();

                      st = new StateDto()
                    {
                        StateId = SId,
                        StateName = SName
                    };

                }
            }
            return st;
        }

        public async Task<List<StateDto>> GetStates()
        {
            List<StateDto> lst = new List<StateDto>();
            using (SqlConnection con=new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType= CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "GetAll");
                SqlDataReader dr =await cmd.ExecuteReaderAsync();
                while (dr.Read())
                {
                    int SId = Convert.ToInt32(dr["StateId"].ToString());
                    string SName = dr["StateName"].ToString();

                    StateDto sdto = new StateDto()
                    { StateId=SId,
                     StateName=SName
                    };
                    lst.Add(sdto);
                }
            }
            return lst;
        }

        public async Task<int> RestoreState(int StateId)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Restore");
                cmd.Parameters.AddWithValue("@StateId", StateId);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;

        }

        public async Task<int> UpdateState(StateDto state)
        {
            int cnt = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Update");
                cmd.Parameters.AddWithValue("@StateId", state.StateId);
                cmd.Parameters.AddWithValue("@StateName", state.StateName);
                cnt = await cmd.ExecuteNonQueryAsync();

            }
            return cnt;
        }
    }
}
