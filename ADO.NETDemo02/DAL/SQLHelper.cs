using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace ADO.NETDemo02
{
    /// <summary>
    /// 通用数据访问类
    /// </summary>
    public class SQLHelper
    {
        private string connString = "Server=MSSQLSERVER2012;Database=StudentManageDB;Uid=[USER];Pwd=[PASSWORD]";

        #region 返回单一结果的查询(非静态方法):GetSingleResult(string sql)
        /// <summary>
        /// 返回单一结果的查询(非静态方法)，调用：new类名 --》 new类名.方法名
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>

        public object GetSingleResult(string sql)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql,conn);
            conn.Open();
            ////ExecuteScalar()方法返回object类型的结果(可能是字符串或数字)
            object result = cmd.ExecuteScalar();
            conn.Close();
            return result;

        }
        #endregion


        private static string connString02 = "Server=MSSQLSERVER2012;Database=StudentManageDB;Uid=[USER];Pwd=[PASSWORD]";
       
        #region 返回单一结果的查询(静态方法):GetSingleResult02(string sql02)
        /// <summary>
        /// 返回单一结果的查询(静态方法)，调用：类名.方法名
        /// </summary>
        /// <param name="sql02"></param>
        /// <returns></returns>
        public static object GetSingleResult02(string sql02)
        {
            SqlConnection conn = new SqlConnection(connString02);
            SqlCommand cmd = new SqlCommand(sql02, conn);
            conn.Open();
            object result = cmd.ExecuteScalar();
            conn.Close();
            return result;

        }
        #endregion

        #region 更新数据操作（执行insert、update、delete类型的SQL语句）:Update(string sql)
        /// <summary>
        /// 更新数据操作（执行insert、update、delete类型的SQL语句）
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public static int Update(string sql)
        {
            SqlConnection conn = new SqlConnection(connString02);
            SqlCommand cmd = new SqlCommand(sql,conn);
            conn.Open();
            ////ExecuteNonQuery()方法，用于执行insert、update、delete类型的语句，执行后返回受影响的行数
            ////一般是大于0的整数，等于0 说明没有影响，-1标识执行出错
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        #endregion

        #region  返回一个结果集的查询:GetReader(string sql)
        /// <summary>
        /// 返回一个结果集的查询
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public static SqlDataReader GetReader(string sql)
        {
      
            SqlConnection conn = new SqlConnection(connString02);
            SqlCommand cmd = new SqlCommand(sql,conn);
            conn.Open();
            //参数CommandBehavior.CloseConnection能保证从外部关闭DataReader时，与之关联的Connection对象将随之关闭
            SqlDataReader objReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return objReader;
        }
        #endregion




    }
}
