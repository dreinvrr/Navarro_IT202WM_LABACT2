using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Navarro_IT202WM_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            textBox1.Focus();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double absoluteValue = Math.Abs(num1);
            double absoluteValue2 = Math.Abs(num2);
            double absoluteValue3 = Math.Abs(num3);
            double absoluteValue4 = Math.Abs(num4);
            double absoluteValue5 = Math.Abs(num5);

            double squareRoot = Math.Round(Math.Sqrt(num1), 2);
            double squareRoot2 = Math.Round(Math.Sqrt(num2), 2);
            double squareRoot3 = Math.Round(Math.Sqrt(num3), 2);
            double squareRoot4 = Math.Round(Math.Sqrt(num4), 2);
            double squareRoot5 = Math.Round(Math.Sqrt(num5), 2);

            double floorValue = Math.Floor(num1);
            double floorValue2 = Math.Floor(num2);
            double floorValue3 = Math.Floor(num3);
            double floorValue4 = Math.Floor(num4);
            double floorValue5 = Math.Floor(num5);

            double maxValue = Math.Max(num1, Math.Max(num2, Math.Max(num3, Math.Max(num4, num5))));
            double minValue = Math.Min(num1, Math.Min(num2, Math.Min(num3, Math.Min(num4, num5))));

            labelResult.Text =
            $"Absolute Value: {absoluteValue}, {absoluteValue2}, {absoluteValue3}, {absoluteValue4}, {absoluteValue5}\n" +
            $"Square Root: {squareRoot}, {squareRoot2}, {squareRoot3}, {squareRoot4}, {squareRoot5}\n" +
            $"Floor Value: {floorValue}, {floorValue2}, {floorValue3}, {floorValue4}, {floorValue5}\n" +
            $"Maximum Value: {maxValue}\n" +
            $"Minimum Value: {minValue}";
        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }
    }
}
