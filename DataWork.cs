using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace TeaShopMIS
{
    internal class DataWork
    {
        // 添加数据库连接字符串
        //private static string connstr = "Data Source=localhost;Initial Catalog=DB_TeaShop;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        private static string connstr = ConfigurationManager.AppSettings["DBconn"];
        //ConfigurationSettings Appsettings["DBconn"]

        /// <param name="str">输入参数：查询语句</param>
        /// <returns>返回值：数据表</returns>
        public static DataTable DataQuery(string str)
        {
            SqlConnection conn = new SqlConnection(connstr);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(str, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();
            return dt;
        }

        /// <param name="str">输入参数：增删改语句</param>
        /// <returns>返回值：受影响行数</returns>
        public static int DataExcute(string str)
        {
            SqlConnection conn = new SqlConnection(connstr);
            conn.Open();
            SqlCommand cmd = new SqlCommand(str, conn);
            int i = cmd.ExecuteNonQuery();
            conn.Close();
            return i;
        }

        /// <param name="str">输入参数：插入语句</param>
        /// <returns>返回值：生成的记录ID</returns>
        public static int ExecuteScalar(string str)
        {
            SqlConnection conn = new SqlConnection(connstr);
            conn.Open();
            SqlCommand cmd = new SqlCommand(str, conn);
            int i = int.Parse(cmd.ExecuteScalar().ToString());
            conn.Close();
            return i;
        }
    }
}