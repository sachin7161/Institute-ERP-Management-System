using ERPSystem_Dtos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace n1
{
    public class Program
    {
        static void Main(string[] args)
        {
            int id = 0;
            using (SqlConnection con = new SqlConnection(Database.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_tblstates", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", "Insert");
                cmd.Parameters.AddWithValue("@StateName", "Goaa");
                // var output = new SqlParameter("@OutputStateId", SqlDbType.Int);
                //cmd.Parameters.AddWithValue("@OutputStateId", id);
                SqlParameter outputParam = new SqlParameter("@OutputStateId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);
                cmd.ExecuteNonQuery();
                id = (int)outputParam.Value;

            }
            Console.WriteLine(id);
        }
    }
}