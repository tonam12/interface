using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        private Form1 mainForm;
        int current;
        int newpass;
        int repeat;

        public Form2(Form1 form1)
        {
            InitializeComponent();
            mainForm = form1;
        }
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtcurrent_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnewpass_TextChanged(object sender, EventArgs e)
        {
            newpass = int.Parse(txtnewpass.Text);
        }

        private void txtrepeat_TextChanged(object sender, EventArgs e)
        {
            repeat = int.Parse(txtrepeat.Text);
        }
    }
}
