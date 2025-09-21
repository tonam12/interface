using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        SerialPort serialPort;
        string password = "1234"; // mật khẩu đúng
        string inputPass = "";     
        float b = 31.0f;      
        System.Windows.Forms.Timer FanCheckTimer;
        string lastFanStatus = "";
        float tempp;
        public Form1()
        {

            InitializeComponent();
            serialPort = new SerialPort("COM5", 9600);
            serialPort.DataReceived += SerialPort_DataReceived;
            serialPort.Open();
            txtsetfan.Text = b.ToString("0");
            serialPort.WriteLine("pass:" + password);
        }




        private void btn1_Click(object sender, EventArgs e)
        {
            inputPass += 1;
            textBox1.Text = inputPass;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txttemparate_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            inputPass += 2;
            textBox1.Text = inputPass;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            inputPass += 3;
            textBox1.Text = inputPass;
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            inputPass += btn.Text;
            textBox1.Text = inputPass;
        }
       
        private void btn4_Click(object sender, EventArgs e)
        {
            inputPass += 4;
            textBox1.Text = inputPass;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            inputPass += 5;
            textBox1.Text = inputPass;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            inputPass += 6;
            textBox1.Text = inputPass;
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            inputPass += btn.Text;
            textBox1.Text = inputPass;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            inputPass += 7;
            textBox1.Text = inputPass;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            inputPass += 8;
            textBox1.Text = inputPass;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            inputPass += 9;
            textBox1.Text = inputPass;
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            inputPass += btn.Text;
            textBox1.Text = inputPass;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            inputPass += 0;
            textBox1.Text = inputPass;
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            inputPass += btn.Text;
            textBox1.Text = inputPass;
        }
        private async void button15_Click(object sender, EventArgs e)
        {

           if(inputPass == password)
            {
                MessageBox.Show(
                "open door",
                "Thong Bao",
                MessageBoxButtons.OK,
                MessageBoxIcon.Question);
            }
            else
            {
                MessageBox.Show(
                "pass sai",
                "Thong Bao",
                MessageBoxButtons.OK,
                MessageBoxIcon.Question);
            }
            await Task.Delay(200);
            inputPass = "";
            textBox1.Text = inputPass;

        }

        private async void button13_Click(object sender, EventArgs e)
        {
            inputPass = "";
            await Task.Delay(200);
            textBox1.Text = inputPass;
        }

        private void txtHum_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblpass_Click(object sender, EventArgs e)
        {

        }

               
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            // Tăng 0.5
            if (float.TryParse(txtsetfan.Text, out float currentValue))
            {
                currentValue += 0.5f;
                txtsetfan.Text = currentValue.ToString("0.0"); // format 1 chữ số sau dấu .
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            // Giảm 0.5
            if (float.TryParse(txtsetfan.Text, out float currentValue))
            {
                currentValue -= 0.5f;
                txtsetfan.Text = currentValue.ToString("0.0");
            }
        }
        private void txtsettemparute_TextChanged(object sender, EventArgs e)
        {

        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!serialPort.IsOpen) return;

                string data = serialPort.ReadLine().Trim(); // đọc đến \n
                this.Invoke((MethodInvoker)delegate
                {
                    if(data == "PASS_CORRECT")
                    {
                        MessageBox.Show("Mo cua",
                            "CANH BAO",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                    }
                    else if (data == "PASS_WRONG")
                    {
                        MessageBox.Show("DOT NHAP",
                            "CANH BAO",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }


                    string[] parts = data.Split(',');
                    if (parts.Length >= 2)
                    {
                        txtTemp.Text = parts[0].Trim() + " °C";   // nhiệt độ
                        txtHum.Text = parts[1].Trim() + " %";     // độ ẩm
                        tempp = float.Parse(parts[0].Trim());
                    }
                    if (float.TryParse(txtsetfan.Text, out float setValue))
                    {
                        if (tempp > setValue)
                        {
                            serialPort.WriteLine("fan:ON");
                        }
                        else
                        {
                            serialPort.WriteLine("fan:OFF");
                        }
                    }

                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi nhận dữ liệu: " + ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form2 frm = new Form2();   // Tạo đối tượng Form2
            frm.ShowDialog();          // Hiển thị Form2 dưới dạng hộp thoại
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

     
    }
}
 