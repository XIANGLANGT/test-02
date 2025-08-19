using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ADO.NETDemo02;

using System.Data;
using System.Data.SqlClient;

namespace ADO.NETDemo02
{
    /// <summary>
    /// 学员信息数据访问类
    /// </summary>
    public class StudentService
    {
        #region  AddStudent() 添加学员对象
        /**
        /// <summary>
        /// 添加学员对象
        /// </summary>
        /// <param name="stuName"></param>
        /// <param name="gender"></param>
        /// <param name="birthday"></param>
        /// <param name="stuIdNo"></param>
        /// <param name="age"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="stuAddress"></param>
        /// <param name="classId"></param>
        /// <returns></returns>
        public int AddStudent(string stuName, string gender, DateTime birthday, string stuIdNo, int age, string phoneNumber, string stuAddress, int classId)
        {
            string sql = "insert into Students(StudentName,Gender,Birthday,StudentIdNo,Age,PhoneNumber,StudentAddress,ClassId)";
            sql += "values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')";
            ////string.Format方法主要用于字符串的复合格式化,在此处用于:占位符替换
            sql = string.Format(sql, stuName, gender, birthday, stuIdNo, age, phoneNumber, stuAddress, classId);

            return SQLHelper.Update(sql);

        }
        **/


        /// <summary>
        /// 添加学员对象(使用 实体类Student 对 方法AddStudent 的参数进行简化)
        /// </summary>
        /// <param name="stuName"></param>
        /// <param name="gender"></param>
        /// <param name="birthday"></param>
        /// <param name="stuIdNo"></param>
        /// <param name="age"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="stuAddress"></param>
        /// <param name="classId"></param>
        /// <returns></returns>
        public int AddStudent(Student objStudent)
        {
            string sql = "insert into Students(StudentName,Gender,Birthday,StudentIdNo,Age,PhoneNumber,StudentAddress,ClassId)";
            sql += "values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')";
            ////string.Format方法主要用于字符串的复合格式化,在此处用于:占位符替换
            ///通过  实体类名.属性名   对Student类进行数据解析
            sql = string.Format(sql, objStudent.StudentName, objStudent.Gender, objStudent.Birthday, objStudent.StudentIdNo, objStudent.Age, objStudent.PhoneNumber, objStudent.StudentAddress, objStudent.ClassId);

            return SQLHelper.Update(sql);

        }
        #endregion

        #region    GetStuCountByClassId()  返回总行数
        /// <summary>
        /// 返回总行数
        /// </summary>
        /// <param name="classId"></param>
        /// <returns></returns>
        public int GetStuCountByClassId(string classId)
        {
            string sql = "select COUNT(*) from Students where ClassId="+classId;
            return Convert.ToInt32(SQLHelper.GetSingleResult02(sql));
        

        }
        #endregion

        #region  GetStudentById()  根据studentId返回对应的学生信息
        public Student GetStudentById(string studentId)
        {
            string sql = "select StudentName,Gender,Birthday,StudentIdNo,StudentAddress from Students where StudentId={0}";
            sql = string.Format(sql,studentId);
            //执行查询
            SqlDataReader objReader = SQLHelper.GetReader(sql);
            //读取并封装对象
            Student objStudent = null;
            if (objReader.Read())   //如果objReader.Read()返回true则执行if内的语句
            {
                
                //方法一
                //objStudent = new Student();
                //objStudent.StudentName = objReader["StudentName"].ToString();
                //objStudent.Gender = objReader["Gender"].ToString();
                //objStudent.Birthday = Convert.ToDateTime(objReader["Birthday"]);
                //objStudent.StudentIdNo = Convert.ToDecimal(objReader["StudentIdNo"]);
                //objStudent.StudentAddress = objReader["StudentAddress"].ToString();
                
                //方法二(使用对象初始化器)
                objStudent = new Student()
                {
                StudentName = objReader["StudentName"].ToString(),
                Gender = objReader["Gender"].ToString(),
                Birthday = Convert.ToDateTime(objReader["Birthday"]),
                StudentIdNo = Convert.ToDecimal(objReader["StudentIdNo"]),
                StudentAddress = objReader["StudentAddress"].ToString()
                };
            }
            objReader.Close();
            return objStudent;
        }


        #endregion

        #region  GetAllStudents()  返回List泛型集合（使用SQL进行单表查询，将结果集封装为List泛型集合）
        /// <summary>
        /// 封装多个对象到List泛型集合中
        /// </summary>
        /// <returns></returns>
        public List<Student> GetAllStudents()
        {
            string sql = "select StudentName,Gender,Birthday,StudentIdNo,StudentAddress from Students";
            SqlDataReader objReader = SQLHelper.GetReader(sql);
            List<Student> stuList = new List<Student>();
            /**
            //方法一：使用对象初始化器
            while (objReader.Read())
            {
                Student objStudent = new Student()
                {
                    StudentName = objReader["StudentName"].ToString(),
                    Gender = objReader["Gender"].ToString(),
                    Birthday = Convert.ToDateTime(objReader["Birthday"]),
                    StudentIdNo = Convert.ToDecimal(objReader["StudentIdNo"]),
                    StudentAddress = objReader["StudentAddress"].ToString()
                };
                //将对象保存到集合
                stuList.Add(objStudent);
            }
            **/
            //方法二：使用集合初始化器+对象初始化器
            while (objReader.Read())
            {
                stuList.Add(new Student()
                {
                    StudentName = objReader["StudentName"].ToString(),
                    Gender = objReader["Gender"].ToString(),
                    Birthday = Convert.ToDateTime(objReader["Birthday"]),
                    StudentIdNo = Convert.ToDecimal(objReader["StudentIdNo"]),
                    StudentAddress = objReader["StudentAddress"].ToString()
                });
            }

            objReader.Close();
            return stuList;
        }

        #endregion

        #region GetStudentExt()  封装组合扩展实体（使用SQL内连接进行多表查询，将结果集封装为List泛型集合）
        public List<StudentExt> GetStudentExt()
        {
            //使用SQL语句的内连接
            string sql = "select Students.StudentId,StudentName,ClassName,CSharp,SQLServer from Students";
            sql += " inner join StudentClass on Students.ClassId=StudentClass.ClassId";   //记得在语句前加空格
            sql += " inner join StudentList on Students.StudentId=StudentList.StudentId";   //记得在语句前加空格
            //执行程序查询并封装对象
            SqlDataReader objReader = SQLHelper.GetReader(sql);
            List<StudentExt> extList = new List<StudentExt>();
            while (objReader.Read())
            {
                StudentExt ext = new StudentExt();
                ext.ObjStudent = new Student()
                {
                    StudentName = objReader["StudentName"].ToString(),
                    StudentId = Convert.ToInt32(objReader["StudentId"])
                };
                ext.ObjClass = new StudentClass()
                {
                    ClassName = objReader["ClassName"].ToString()
                };
                ext.ObjList = new StudentList()
                {
                    CSharp = Convert.ToInt32(objReader["CSharp"]),
                    SQLServer = Convert.ToInt32(objReader["SQLServer"])
                };
                extList.Add(ext);
            }
            objReader.Close();
            return extList;

        }
        #endregion

        #region   GetStudentSimpleExts() 封装简单扩展实体
        /// <summary>
        /// 查询学员成绩
        /// </summary>
        /// <returns></returns>
        public List<StudentSimpleExt> GetStudentSimpleExts()
        {
            //使用SQL语句的内连接
            string sql = "select Students.StudentId,StudentName,ClassName,CSharp,SQLServer,";
            sql += "AvgScore=(CSharp+SQLServer)/2";   //将AvgScore定义为两门课程的平均成绩
            sql += " from Students";   //记得在语句前加空格
            sql += " inner join StudentClass on StudentClass.ClassId=Students.ClassId";   //记得在语句前加空格
            sql += " inner join StudentList on Students.StudentId=StudentList.StudentId";   //记得在语句前加空格
            //执行程序查询并封装对象
            SqlDataReader objReader = SQLHelper.GetReader(sql);
            List<StudentSimpleExt> list = new List<StudentSimpleExt>();
            while (objReader.Read())
            {
                list.Add(new StudentSimpleExt()
                {
                    StudentName = objReader["StudentName"].ToString(),
                    StudentId = Convert.ToInt32(objReader["StudentId"]),
                    ClassName = objReader["ClassName"].ToString(),
                    AvgScore = Convert.ToInt32(objReader["AvgScore"])
                } );
            }
            objReader.Close();
            return list;
        }


        #endregion


    }
}
