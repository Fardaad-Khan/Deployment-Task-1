using System;
using System.Drawing;
using System.Windows.Forms;
using MathLibrary; // reference the DLL

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        double num1 = 0, num2 = 0;
        string operation = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
            AddButtons();
            textBox1.Text = "0"; 
        }

        
        private void Number_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0" || isOperationPerformed)
                textBox1.Text = "";

            Button btn = (Button)sender;
            textBox1.Text += btn.Text;
            isOperationPerformed = false;
        }

       
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string op = btn.Text;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                textBox1.Text = "Invalid Input";
                return;
            }

            
            if (op == "^2")
            {
                double result = AdvancedMath.Square(num1);
                textBox1.Text = result.ToString();
                num1 = result;
                isOperationPerformed = true;
                return;
            }
            else if (op == "^3")
            {
                double result = AdvancedMath.Cube(num1);
                textBox1.Text = result.ToString();
                num1 = result;
                isOperationPerformed = true;
                return;
            }

            
            operation = op;
            isOperationPerformed = true;
            textBox1.Text = "";
        }

        
        private void Equals_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out num2))
            {
                textBox1.Text = "Invalid Input";
                return;
            }

            double result = 0;
            switch (operation)
            {
                case "+": result = num1 + num2; break;
                case "-": result = num1 - num2; break;
                case "*": result = num1 * num2; break;
                case "/": result = (num2 != 0) ? num1 / num2 : double.NaN; break;
                default: result = num2; break;
            }

            textBox1.Text = result.ToString();
            num1 = result;
            isOperationPerformed = true;
        }

       
        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            num1 = num2 = 0;
            operation = "";
            isOperationPerformed = false;
        }

      
        private void AddButtons()
        {
            string[,] buttons = {
                {"7","8","9","/"},
                {"4","5","6","*"},
                {"1","2","3","-"},
                {"0","C","=","+"},
                {"^2","^3","",""}  // advanced operations
            };

            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowStyles.Clear();

            int rows = buttons.GetLength(0);
            int cols = 4;

            for (int i = 0; i < cols; i++)
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            for (int i = 0; i < rows; i++)
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));

            tableLayoutPanel1.RowCount = rows;

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    string txt = buttons[row, col];
                    if (string.IsNullOrEmpty(txt)) continue;

                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                    btn.Text = txt;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.ForeColor = Color.Black;
                    btn.BackColor = (txt == "+" || txt == "-" || txt == "*" || txt == "/" || txt.StartsWith("^"))
                                     ? Color.Orange
                                     : (txt == "C" ? Color.LightCoral : Color.LightGray);

                    if (char.IsDigit(txt[0]))
                        btn.Click += Number_Click;
                    else if (txt == "C")
                        btn.Click += Clear_Click;
                    else if (txt == "=")
                        btn.Click += Equals_Click;
                    else
                        btn.Click += Operator_Click;

                    tableLayoutPanel1.Controls.Add(btn, col, row);
                }
            }
        }
    }
}
