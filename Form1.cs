using System.Reflection.Emit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TP_MODUL3_103022430007
{
    public partial class Form1 : Form
    {
        int total = 0;
        int currentNum = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button_tambah_Click(object sender, EventArgs e)
        {
            label1.Text += "+";
        }

        private void button_0_Click(object sender, EventArgs e)
        {
            label1.Text += "0";
        }

        private void button_2_Click(object sender, EventArgs e)
        {
            label1.Text += "2";
        }

        private void button_3_Click(object sender, EventArgs e)
        {
            label1.Text += "3";
        }

        private void button_4_Click(object sender, EventArgs e)
        {
            label1.Text += "4";
        }

        private void button_5_Click(object sender, EventArgs e)
        {
            label1.Text += "5";
        }

        private void button_6_Click(object sender, EventArgs e)
        {
            label1.Text += "6";
        }

        private void button_7_Click(object sender, EventArgs e)
        {
            label1.Text += "7";
        }

        private void button_8_Click(object sender, EventArgs e)
        {
            label1.Text += "8";
        }

        private void button_9_Click(object sender, EventArgs e)
        {
            label1.Text += "9";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label1.Text += "1";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string[] nums = label1.Text.Split('+');
            for (int i = 0; i < nums.Length; i++)
            {
                total += int.Parse(nums[i]);
            }

            label1.Text = total.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
