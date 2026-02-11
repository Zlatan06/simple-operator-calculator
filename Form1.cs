using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace домашна_работа__29._09._2023
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCollection_Click(object sender, EventArgs e)
        {
            int A= int.Parse(txtNumberA.Text); 
            int B= int.Parse(txtNumberB.Text);
            int C= int.Parse(txtNumberC.Text);
            int D= int.Parse(txtNumberD.Text);
            lblMethod.Text = "+";
            int resultUp = A* D + C * B;
            int resultDown = B * D;
            txtResultUp.Text = resultUp.ToString();
            txtResultDown.Text = resultDown.ToString();
        }

        private void btnDividing_Click(object sender, EventArgs e)
        {
            int A = int.Parse(txtNumberA.Text);
            int B = int.Parse(txtNumberB.Text);
            int C = int.Parse(txtNumberC.Text);
            int D = int.Parse(txtNumberD.Text);
            lblMethod.Text = "/";
            int resultUp1 = A*D;
            int resultDown1 = B *C;
            txtResultUp.Text = resultUp1.ToString();
            txtResultDown.Text = resultDown1.ToString();
        }

        private void btnSubtracting_Click(object sender, EventArgs e)
        {
            int A = int.Parse(txtNumberA.Text);
            int B = int.Parse(txtNumberB.Text);
            int C = int.Parse(txtNumberC.Text);
            int D = int.Parse(txtNumberD.Text);
            lblMethod.Text = "-";
            int resultUp2 = A * D - C* B;
            int resultDown2 = B *D;
            txtResultUp.Text = resultUp2.ToString();
            txtResultDown.Text = resultDown2.ToString();
        }

        private void btnMultiplication_Click(object sender, EventArgs e)
        {
            int A = int.Parse(txtNumberA.Text);
            int B = int.Parse(txtNumberB.Text);
            int C = int.Parse(txtNumberC.Text);
            int D = int.Parse(txtNumberD.Text);
            lblMethod.Text = "*";
            int resultUp2 = A * C;
            int resultDown2 = B * D;
            txtResultUp.Text = resultUp2.ToString();
            txtResultDown.Text = resultDown2.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumberA.Text = "";
            txtNumberB.Text = "";
            txtNumberC.Text = "";
            txtNumberD.Text = "";
            txtResultUp.Text = "";
            txtResultDown.Text = "";
            lblMethod.Text = "";
            lblEquels.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {        
            MessageBox.Show(" Thank you for choosing my calculator!");
        }
    }
}
