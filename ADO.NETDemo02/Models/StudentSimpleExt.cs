using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NETDemo02
{
    public class StudentSimpleExt:Student
    {
        /// <summary>
        /// 定义简单扩展实体
        /// </summary>
        //继承原Student实体类，并扩展自身属性
        public string ClassName { get; set; }
        public int AvgScore { get; set; }  //将AvgScore定义为课程的平均成绩

    }
}
