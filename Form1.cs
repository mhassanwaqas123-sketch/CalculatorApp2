using System;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // Number buttons 1-9
        private void button1_Click(object sender, EventArgs e) { NumberButton("1"); }
        private void button2_Click(object sender, EventArgs e) { NumberButton("2"); }
        private void button3_Click(object sender, EventArgs e) { NumberButton("3"); }
        private void button4_Click(object sender, EventArgs e) { NumberButton("4"); }
        private void button5_Click(object sender, EventArgs e) { NumberButton("5"); }
        private void button6_Click(object sender, EventArgs e) { NumberButton("6"); }
        private void button7_Click(object sender, EventArgs e) { NumberButton("7"); }
        private void button8_Click(object sender, EventArgs e) { NumberButton("8"); }
        private void button9_Click(object sender, EventArgs e) { NumberButton("9"); }

        // 0 button
        private void button15_click(object sender, EventArgs e)
        {
            OperatorButton("*");
        }

        // Reusable number function
        private void NumberButton(string number)
        {
            if (textBox1.Text == "0" || isOperationPerformed)
                textBox1.Clear();

            isOperationPerformed = false;
            textBox1.Text += number;
        }

        // + button
        private void button11_Click(object sender, EventArgs e)
        {
            OperatorButton("+");
        }

        // - button
        private void button12_Click(object sender, EventArgs e)
        {
            OperatorButton("-");
        }

        // ÷ button
        private void button13_Click(object sender, EventArgs e)
        {
            OperatorButton("/");
        }

        // × button
        private void button10_click(object sender, EventArgs e)
        {
            NumberButton("0");
        }

        // Reusable operator function
        private void OperatorButton(string operation)
        {
            if (textBox1.Text == "")
                return;

            resultValue = Double.Parse(textBox1.Text);
            operationPerformed = operation;
            isOperationPerformed = true;
        }

        // = button
        private void button14_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || operationPerformed == "")
                return;

            double currentNumber = Double.Parse(textBox1.Text);

            if (operationPerformed == "+")
            {
                textBox1.Text = (resultValue + currentNumber).ToString();
            }
            else if (operationPerformed == "-")
            {
                textBox1.Text = (resultValue - currentNumber).ToString();
            }
            else if (operationPerformed == "*")
            {
                textBox1.Text = (resultValue * currentNumber).ToString();
            }
            else if (operationPerformed == "/")
            {
                if (currentNumber == 0)
                {
                    textBox1.Text = "Cannot divide by zero";
                    operationPerformed = "";
                    isOperationPerformed = true;
                    return;
                }

                textBox1.Text = (resultValue / currentNumber).ToString();
            }

            resultValue = Double.Parse(textBox1.Text);
            operationPerformed = "";
            isOperationPerformed = true;
        }

        // Unused events
        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void button5_MouseCaptureChanged(object sender, EventArgs e) { }
    }
}