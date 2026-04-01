using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double[] arr = textBox1.Text.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();

                One one = new One(arr.Length);
                one.SetData(arr);

                double sum1 = one.SumOddIndices();
                double sum2 = one.SumBetweenNegatives();

                one.Compress();

                textBox3.Text = "Сума непарних індексів: " + sum1 + "\r\n";
                textBox3.Text += "Сума між від’ємними: " + sum2 + "\r\n";
                textBox3.Text += "Стиснутий масив: ";

                for (int i = 0; i < one.Data.Length; i++)
                {
                    textBox3.Text += one.Data[i] + " ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double[] arr = textBox2.Text.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();

                int rows = int.Parse(textBox4.Text);
                int cols = int.Parse(textBox5.Text);

                Two two = new Two(rows, cols);
                double[,] matrix = new double[rows, cols];

                int k = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        matrix[i, j] = arr[k++];
                    }
                }

                two.SetData(matrix);

                int r = int.Parse(textBox6.Text);
                int c = int.Parse(textBox7.Text);

                string res1 = two.CompareWith(r, c);
                string res2 = two.CompareElements(0, 0, r, c);

                textBox8.Text = "Порівняння з верхнім правим: " + res1 + "\r\n";
                textBox8.Text += "Порівняння елементів: " + res2 + "\r\n";
                textBox8.Text += "Масив:\r\n";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        textBox8.Text += matrix[i, j] + " ";
                    }
                    textBox8.Text += "\r\n";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
