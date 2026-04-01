using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab18
{
    public class Two
    {
        private double[,] data;

        public Two(int rows, int cols)
        {
            data = new double[rows, cols];
        }

        public double[,] Data
        {
            get { return data; }
            set { data = value; }
        }

        public void SetData(double[,] input)
        {
            if (input.GetLength(0) != data.GetLength(0) || input.GetLength(1) != data.GetLength(1))
            {
                throw new ArgumentException("Не той розмір масиву");
            }

            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    data[i, j] = input[i, j];
                }
            }
        }

        public string CompareWith(int row, int col)
        {
            double element = data[row, col];
            int lastCol = data.GetLength(1) - 1;
            double topRight = data[0, lastCol];

            if (Math.Abs(topRight) > Math.Abs(element))
            {
                return "Верхній правий елемент більше за абсолютну величину";
            }
            else if (Math.Abs(topRight) < Math.Abs(element))
            {
                return "Елемент більше за абсолютною величиною ніж верхній правий елемент";
            }
            else
            {
                return "Абсолютні величини рівні";
            }
        }

        public string CompareElements(int row1, int col1, int row2, int col2)
        {
            double a = data[row1, col1];
            double b = data[row2, col2];

            if (a < b)
            {
                return "Елемент а менше за b";
            }
            else if (a > b)
            {
                return "Елемент b менше за а";
            }
            else
            {
                return "Елементи рівні";
            }
        }

        public void Print()
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(data[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
