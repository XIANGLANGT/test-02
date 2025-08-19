using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NETDemo02
{
    /// <summary>
    /// 组合扩展实体
    /// </summary>
    public class StudentExt
    {
        public StudentExt()
        {
            ObjStudent = new Student();
            ObjClass = new StudentClass();
            ObjList = new StudentList();
        }
        public Student ObjStudent { get; set; }
        public StudentClass ObjClass { get; set; }
        public StudentList ObjList { get; set; }

    }
}
