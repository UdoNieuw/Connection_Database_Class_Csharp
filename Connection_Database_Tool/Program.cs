//Insert to System
using System.Data.SqlClient;

//Database connection class - within namespace
public class DBConn
{
    private static string connString = "[Connection String]";
    public static SqlConnection GetConnection()
    {
        SqlConnection con = new SqlConnection(connString);
        return con;
    }
}