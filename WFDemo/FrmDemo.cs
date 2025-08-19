using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ADO.NETDemo02;


namespace WFDemo
{
    public partial class FrmDemo : Form
    {
        public FrmDemo()
        {
            InitializeComponent();
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            StudentService studentService = new StudentService();
            int class1 = studentService.GetStuCountByClassId("1");
            int class2 = studentService.GetStuCountByClassId("2");
            this.lblInfo.Text = string.Format("软件1班的学生总数：{0} 人;  软件2班的学生总数：{1} 人", class1,class2);

        }


    }
}
