using System;
using System.Windows.Forms;


namespace mypro
{
    public partial class Form1 : Form
    {      
        double num1, num2, result;
        string prosses;
        string hestory = "";
        public Form1()
        {
            InitializeComponent();
        }
        bool read_value1 ()
        {
            if (prosses == null)
            {
                if (Num.Text != string.Empty)
                {
                    num1 = Convert.ToDouble(Num.Text);
                    Result1.Text = num1.ToString();
                    Num.Text = "";
                    return true;
                }
                else
                {
                    MessageBox.Show("add number !");
                    Num.Text = "";
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
        void read_value2()
        {
            if (Num.Text != string.Empty )
            {
                num2 = Convert.ToDouble(Num.Text);
                
                switch (prosses)
                {
                    case "+":
                        result = num1 + num2;                  
                        Result1.Text +=" + "+ num2 + " = " + result.ToString() ;
                        hestory +=num1 + " + " + num2 + " = " + result.ToString() + "\n";
                        break;
                    case "-":
                        result = num1 - num2;
                        Result1.Text += " - " + num2 + " = " + result.ToString() ;
                        hestory += num1 + " - " + num2 + " = " + result.ToString() + "\n";
                        break;
                    case "*":
                        result = num1 * num2;
                        Result1.Text += " * " + num2 + " = " + result.ToString() ;
                        hestory += num1 + " * " + num2 + " = " + result.ToString() + "\n";
                        break;
                    case "/":
                        result = num1 / num2;
                        Result1.Text += " / " + num2 + " = " + result.ToString() ;
                        hestory += num1 + " / " + num2 + " = " + result.ToString() + "\n";
                        break;
                }
                num2 = 0;
                num1 = result;
                Num.Text = "";
            }
            else
            {
                MessageBox.Show("add number !");
                Num.Text = "";
            }
        }
        void repadding()
        {
            proosetext.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);
        }

        private void sum_Click(object sender, EventArgs e)
        {
            if (read_value1())
            {
                proosetext.BackColor = System.Drawing.Color.Cyan;
                repadding();
                proosetext.Text = "+";
                prosses = "+";               
            }

        }
        private void niuse_Click(object sender, EventArgs e)
        {
            if (read_value1())
            {
                proosetext.BackColor = System.Drawing.Color.DarkTurquoise;
                repadding();
                proosetext.Text = "-";
                prosses = "-";
            }

        }
        private void multy_Click(object sender, EventArgs e)
        {
            if (read_value1())
            {
                proosetext.BackColor = System.Drawing.Color.DarkCyan;
                proosetext.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
                proosetext.Text = "*";
                prosses = "*";
            }
        }
        private void divie_Click(object sender, EventArgs e)
        {
            if (read_value1())
            {
                proosetext.BackColor = System.Drawing.Color.SteelBlue;
                repadding();
                proosetext.Text = "/";
                prosses = "/";
            }
        }

        private void b1_Click(object sender, EventArgs e)
        {
            Num.Text += 1;
        }
        private void b2_Click_1(object sender, EventArgs e)
        {
            Num.Text += 2;       
        }
        private void b3_Click_1(object sender, EventArgs e)
        {
            Num.Text += 3;
        }
        private void b4_Click(object sender, EventArgs e)
        {
            Num.Text += 4;
        }
        private void b5_Click(object sender, EventArgs e)
        {
            Num.Text += 5;
        }
          
        private void b6_Click_1(object sender, EventArgs e)
        {
            Num.Text += 6;
        }
        private void b7_Click_1(object sender, EventArgs e)
        {
            Num.Text += 7;
        }

        private void b8_Click_1(object sender, EventArgs e)
        {
            Num.Text += 8;
        }
        private void b9_Click_1(object sender, EventArgs e)
        {
            Num.Text += 9;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Num.Text += 0;           
        }            
        private void resaltfinal_Click(object sender, EventArgs e)
        {
            read_value2();
        }
        private void bdot_Click(object sender, EventArgs e)
        {
            Num.Text += ".";
        }
    

        private void mxmtes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("hi");
        }

        private void Result1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            MessageBox.Show(hestory);
        }

        private void bclear_Click(object sender, EventArgs e)
        {
            Num.Text = "";
            Result1.Text = "";
            num1 = num2 = 0;
            prosses = null;
            proosetext.Text = "";
            
        }      
    }
}
