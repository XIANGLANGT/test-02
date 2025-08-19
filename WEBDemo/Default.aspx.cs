using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ADO.NETDemo02;

namespace WEBDemo
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGetCount_Click(object sender, EventArgs e)
        {
            StudentService studentService = new StudentService();
            int class1 = studentService.GetStuCountByClassId("1");
            int class2 = studentService.GetStuCountByClassId("2");
            this.ltaInfo.Text = string.Format("软件1班的学生总数：{0} 人;  软件2班的学生总数：{1} 人", class1, class2);

        }
    }
}