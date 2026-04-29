using System.Data.SqlClient;

namespace DAL
{
    public class Dclass
    {
        public int insertdata(string username, string password)
        {
            int i = 0;
            
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=logindb;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into login values('" + username + "','"+password+"')",conn);

           
            cmd.ExecuteNonQuery();
            conn.Close();
         
            return i;
        }


        

    }
}
