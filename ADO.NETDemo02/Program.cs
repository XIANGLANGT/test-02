using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

using ADO.NETDemo02;


namespace ADO.NETDemo02
{
    class Program
    {
        static void Main(string[] args)
        {
            #region  第一节（每段代码的相对独立，暂不考虑面向对象的编程方法）

            #region  使用Connection对象连接数据库
            /**  第一节：使用Connection对象连接数据库
            //定义连接字符串
             //string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
             string connString = @"Server=LAPTOP-6O7LV71H\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
             //string connString = "Data Source=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Initial Catalog=StudentManageDB;User Id=sa;Password=password123";
            //创建连接对象
             SqlConnection conn = new SqlConnection(connString);
            //打开连接
             conn.Open();
            //判断连接是否打开
             if (ConnectionState.Open == conn.State)
             {
                 Console.WriteLine("Connection is Opend !");
             }
            //关闭连接
             conn.Close();
            //判断连接是否关闭
             if (ConnectionState.Closed == conn.State)
             {
                 Console.WriteLine("Connection is Closed !");
             }
             Console.ReadLine();
            **/
            #endregion

            #region   创建并使用Command对象
            /**
            //第二节：Command对象
            /**
            ////添加实体
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";

            SqlConnection conn = new SqlConnection(connString);
           
            string sql = "insert into Students(StudentName,Gender,Birthday,StudentIdNo,Age,PhoneNumber,StudentAddress,ClassId)";
            sql += "values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')";
            ////string.Format方法主要用于字符串的复合格式化,在此处用于:占位符替换
            sql = string.Format(sql,"王晓路","男","1990-10-12",126251199010121833,25,"13262432158","天津",1);

            //创建Command对象
            ////方法一
            //SqlCommand cmd = new SqlCommand();
            //cmd.CommandText = sql;
            //cmd.Connection = conn;
            ////方法二
            SqlCommand cmd = new SqlCommand(sql,conn);
            //打开连接
            conn.Open();
            //执行操作
            ////ExecuteNonQuery()方法，用于执行insert、update、delete类型的语句，执行后返回受影响的行数
            ////一般是大于0的整数，等于0 说明没有影响，-1标识执行出错
            int result = cmd.ExecuteNonQuery();
            //关闭连接
            conn.Close();
            if (result == 1)
            {
                Console.WriteLine("添加成功 ！");
            }
            else
            {
                Console.WriteLine("添加失败 ！");
            }

            Console.ReadLine();
            **/
            #endregion

            #region  修改实体(ExecuteNonQuery()方法)
            /**
            ////修改实体
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            SqlConnection conn = new SqlConnection(connString);
            string sql = "update Students set StudentName='{0}' where StudentId={1}";
            sql = string.Format(sql, "王小路", 10005);
            //创建Command对象
            SqlCommand cmd = new SqlCommand(sql, conn);
            //打开连接
            conn.Open();
            //执行操作
            int result = cmd.ExecuteNonQuery();
            //关闭连接
            conn.Close();
            if (result == 1) Console.WriteLine("修改成功 ！");
            else Console.WriteLine("修改失败 ！");
            Console.ReadLine();
            **/
            #endregion

            #region  删除实体(ExecuteNonQuery()方法)
            /**
            ////删除实体
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            SqlConnection conn = new SqlConnection(connString);
            string sql = "delete from Students where StudentId="+10005;
            //创建Command对象
            SqlCommand cmd = new SqlCommand(sql, conn);
            //打开连接
            conn.Open();
            //执行操作
            int result = cmd.ExecuteNonQuery();
            //关闭连接
            conn.Close();
            if (result == 1) Console.WriteLine("删除成功 ！");
            else Console.WriteLine("删除失败 ！");
            Console.ReadLine();
            **/
            #endregion

            #region  同时提交多条SQL语句(ExecuteNonQuery()方法)
            /**
            //同时提交多条SQL语句
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            SqlConnection conn = new SqlConnection(connString);
        
            string sql = "insert into Students(StudentName,Gender,Birthday,StudentIdNo,Age,PhoneNumber,StudentAddress,ClassId)";
            sql += "values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')";

            string sql1 = string.Format(sql, "王晓路1", "男", "1991-10-12", 126251199110121833, 25, "13123452011", "天津", 1);
            string sql2 = string.Format(sql, "王晓路2", "女", "1992-11-12", 126251199211121536, 24, "13225863212", "天津", 1);
            string sql3 = string.Format(sql, "王晓路3", "男", "1993-12-12", 126251199312122153, 23, "13321333623", "天津", 1);

            string Sql = sql1 + ";" + sql2 + ";" + sql3;
            //创建Command对象
            SqlCommand cmd = new SqlCommand(Sql, conn);
            //打开连接
            conn.Open();
            //执行操作
            int result = cmd.ExecuteNonQuery();
            //关闭连接
            conn.Close();
            if (result == 3)
            {
                Console.WriteLine("添加成功 ！");
            }
            else
            {
                Console.WriteLine("添加失败 ！");
            }
            Console.ReadLine();
            **/
            #endregion

            #region  返回最近一次生成的标识列的值(ExecuteScalar()方法)
            /**
            // 返回最近一次生成的标识列的值
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            SqlConnection conn = new SqlConnection(connString);
            // @@identity是数据库中的一个全局变量，里面保存着最近一次生成的标识列的值
            string sql = "insert into Students(StudentName,Gender,Birthday,StudentIdNo,Age,PhoneNumber,StudentAddress,ClassId)";
            sql += "values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}';select @@identity)";

            sql = string.Format(sql, "王晓路4", "男", "1994-13-12", 126251199413121453, 22, "13420331965", "天津", 1);
            
            //创建Command对象
            SqlCommand cmd = new SqlCommand(sql, conn);
            //打开连接
            conn.Open();
            //执行操作
            ////ExecuteScalar()方法返回object类型的结果
            int result = Convert.ToInt32(cmd.ExecuteScalar());  //强制类型转换Convert.ToInt32
            //关闭连接
            conn.Close();
            if (result > 0)
            {
                Console.WriteLine("新学员的学号是：",+ result);
            }
            else
            {
                Console.WriteLine("添加失败 ！");
            }
            Console.ReadLine();
            **/
            #endregion

            #region  返回单一结果查询(ExecuteScalar()方法)
            /**
            //返回单一结果查询
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            SqlConnection conn = new SqlConnection(connString);
            //COUNT(*)是 SQL 中最常用的聚合函数之一,作用是‌:统计数据表中满足条件的记录行数‌
            string sql = "select COUNT(*) from Students";

            SqlCommand cmd = new SqlCommand(sql,conn);

            conn.Open();
            object result = cmd.ExecuteScalar();

            conn.Close();
            Console.WriteLine("学生总数是：{0}",result.ToString());
            Console.ReadLine();
            **/
            #endregion

            #region   查询结果集（ExecuteReader()方法）
            /**
            ////查询结果集
            //定义连接字符串
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            //创建连接对象
            SqlConnection conn = new SqlConnection(connString);
            
            string sql = "select StudentId,StudentName,Gender from Students";
            SqlCommand cmd = new SqlCommand(sql,conn);

            //打开数据库连接
            conn.Open();
            //执行查询方法，返回DataReader对象(结果集)
            SqlDataReader objReader = cmd.ExecuteReader();
            //读取数据
            while (objReader.Read())   //这里的read()方法返回一个布尔型(true/false),判断是否有下一条记录
            {
                Console.WriteLine(objReader["StudentId"].ToString() + "\t" + objReader["StudentName"] 
                    + "\t" + objReader["Gender"].ToString());
            }
            //关闭读取器
            objReader.Close();
            //关闭数据库连接
            conn.Close();

            Console.ReadLine();
            //**/
            #endregion

            #region  多结果集查询（ExecuteReader()方法）
            /**
            //多结果集查询
            string connString = "Server=LAPTOP-6O7LV71H\\MSSQLSERVER2012;Database=StudentManageDB;Uid=sa;Pwd=password123";
            SqlConnection conn = new SqlConnection(connString);

            string sql = "select StudentId,StudentName,Gender from Students;select ClassId,ClassName from StudentClass";
            SqlCommand cmd = new SqlCommand(sql,conn);

            conn.Open();
            SqlDataReader objReader = cmd.ExecuteReader();
            //读取第一个结果集
            while (objReader.Read())
            {
                Console.WriteLine(objReader["StudentId"].ToString()+"\t"+ objReader["StudentName"].ToString() + "\t" + objReader["Gender"].ToString());
            }
            Console.WriteLine("------------------------");
            //判断是否有下一个结果集
            if (objReader.NextResult())
            {
                while (objReader.Read())
                {
                    Console.WriteLine(objReader["ClassId"].ToString() + "\t" + objReader["ClassName"].ToString());
                }
            }
            objReader.Close();
            conn.Close();
            Console.ReadLine();
            **/
            #endregion


            ////通过创建方法并调用方法来实现上述功能
            #region  返回单一结果的查询：查询数据总行数（创建方法GetSingleResult()）
            /**
            /// 返回单一结果的查询
            ///方法一（非静态方法）
            string sql = "select COUNT(*) from Students";
            //通过 调用SQLHelper()类中的GetSingleResult()方法 创建新对象result
            object result = new SQLHelper().GetSingleResult(sql);
            Console.WriteLine(result);
            Console.ReadLine();
            **/
            /**
            ///方法二（静态方法）
            string sql02 = "select COUNT(*) from Students";
            //通过 调用SQLHelper()类中的GetSingleResult()方法 创建新对象result
            object result02 = SQLHelper.GetSingleResult02(sql02);
            Console.WriteLine(result02);
            Console.ReadLine();
            **/
            #endregion

            #region  更新数据操作:执行insert、update、delete类型的SQL语句(创建方法Update())
            /**
            /// 更新数据操作（执行insert、update、delete类型的SQL语句）
            string sql = "Update Students set StudentName='刘晶晶' where StudentId=10007";
            int result = SQLHelper.Update(sql);
            Console.WriteLine(result);
            Console.ReadLine();
            **/
            #endregion

            #region  查询结果集:GetReader()
            /**
            string sql = "select StudentName from Students";
            SqlDataReader objReader = SQLHelper.GetReader(sql);
            while (objReader.Read())   //这里的read()方法返回一个布尔型(true/false),判断是否有下一条记录
            {
                Console.WriteLine(objReader["StudentName"]);
            }
            //关掉读取器，同时自动关闭关联的连接（使用特殊参数CommandBehavior.CloseConnection）
            objReader.Close();  
            Console.ReadLine();
            **/
            #endregion

            #endregion

            #region  添加学员（通过实体类改进代码）

            /**   改进前代码
            //【1】获取用户输入
            Console.WriteLine("请输入学员姓名:");
            string stuName = Console.ReadLine();
            Console.WriteLine("请输入学员性别:");
            string gender = Console.ReadLine();
            Console.WriteLine("请输入学员出生日期:");
            DateTime birthday = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("请输入学员的身份证号码：");
            string stuIdNo = Console.ReadLine();
            Console.WriteLine("请输入学员年龄:");
            int age = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("请输入学员电话:");
            string phoneNumber = Console.ReadLine();
            Console.WriteLine("请输入学员地址:");
            string stuAddress = Console.ReadLine(); 
            Console.WriteLine("请输入学员班级编号:");
            int classId = Convert.ToInt16(Console.ReadLine());
            //【2】调用数据访问方法
            StudentService objStuService = new StudentService();
            int result = objStuService.AddStudent(stuName,gender,birthday,
                stuIdNo,age,phoneNumber,stuAddress,classId);
            //【3】展示结果
            if (result == 1) Console.WriteLine("成功添加一个学员 !");
            else Console.WriteLine("添加学员失败 !");
            Console.ReadLine();
            **/

            /**   通过Student()实体类改进后的代码
            //【1】创建学员对象
            Student objStudent = new Student();
            //【2】通过用户输入封装学员信息
            Console.WriteLine("请输入学员姓名:");
            objStudent.StudentName = Console.ReadLine();
            Console.WriteLine("请输入学员性别:");
            objStudent.Gender = Console.ReadLine();
            Console.WriteLine("请输入学员出生日期:");
            objStudent.Birthday = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("请输入学员的身份证号码：");
            objStudent.StudentIdNo = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("请输入学员年龄:");
            objStudent.Age = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("请输入学员电话:");
            objStudent.PhoneNumber = Console.ReadLine();
            Console.WriteLine("请输入学员地址:");
            objStudent.StudentAddress = Console.ReadLine(); 
            Console.WriteLine("请输入学员班级编号:");
            objStudent.ClassId = Convert.ToInt16(Console.ReadLine());
            //调用数据访问方法
            StudentService objStuService = new StudentService();
            int result = objStuService.AddStudent(objStudent);
            //展示结果
            if (result == 1) Console.WriteLine("成功添加一个学员 !");
            else Console.WriteLine("添加学员失败 !");
            Console.ReadLine();
            **/

            #endregion

            #region 根据studentId返回对应的学生信息
            /**
            //调用数据访问方法获取学员对象
            StudentService objStuService02 = new StudentService();
            Student objStudent02 = objStuService02.GetStudentById("10005");
            //解析对象
            Console.WriteLine(objStudent02.StudentName+"\t"+ objStudent02.Gender);
            Console.ReadLine();
            **/
            #endregion

            #region 调用GetAllStudents()方法获取学员对象
            /**
            //调用数据访问方法获取学员对象
            StudentService objStuService = new StudentService();
            List<Student> list = objStuService.GetAllStudents();
            if (list.Count != 0)
            {
                foreach (Student item in list)  //解析对象
                {
                    Console.WriteLine(item.StudentName + ""
                        + item.Birthday.ToShortDateString() + ""
                        + item.StudentIdNo + ""
                        + item.StudentAddress + "");
                }
            }
            else Console.WriteLine("没有要显示的数据 ! ");
            Console.ReadLine();
            **/
            #endregion

            #region 调用GetStudentExt() 解析组合扩展实体
            /**
            //调用数据访问方法
            StudentService objReader = new StudentService();
            List<StudentExt> list = objReader.GetStudentExt();
            //解析扩展实体对象集合
            foreach (StudentExt item in list)
            {
                Console.WriteLine(item.ObjStudent.StudentId + " "
                    + item.ObjStudent.StudentName + " "
                    + item.ObjClass.ClassName + " "
                    + item.ObjList.CSharp + " "
                    + item.ObjList.SQLServer);
                Console.WriteLine("-----------------------");
            }
            Console.ReadLine();
             **/
            #endregion

            #region 调用GetStudentSimpleExts()  解析简单扩展实体
            ///**
            //调用数据访问方法
            StudentService objReader = new StudentService();
            List<StudentSimpleExt> list = objReader.GetStudentSimpleExts();
            //解析扩展实体对象集合
            foreach (StudentSimpleExt item in list)
            {
                Console.WriteLine(item.StudentId + " "
                    + item.StudentName + " "
                    + item.ClassName + " "
                    + "两门课程的平均成绩：" + item.AvgScore);
                Console.WriteLine("-----------------------");
            }
            Console.ReadLine();
            // **/
            #endregion


        }
    }
}
