using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab18
{
    public class One
    {
        private double[] data;

        public One(int size)
        {
            data = new double[size];
        }

        public double[] Data
        {
            get { return data; }
            set { data = value; }
        }

        public void SetData(double[] input)
        {
            if (input.Length != data.Length)
            {
                throw new ArgumentException("Не той розмір масиву");
            }

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = input[i];
            }
        }

        public double SumOddIndices()
        {
            double sum = 0;
            for (int i = 1; i < data.Length; i += 2)
            {
                sum += data[i];
            }
            return sum;
        }

        public double SumBetweenNegatives()
        {
            int first = -1, last = -1;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] < 0)
                {
                    first = (first == -1) ? i : first;
                    last = i;
                }
            }
            if (first == -1 || last == -1 || last - first <= 1)
            {
                return 0;
            }

            double sum = 0;
            for (int i = first + 1; i < last; i++)
            {
                sum += data[i];
            }
            return sum;
        }

        public void Compress()
        {
            int index = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (Math.Abs(data[i]) > 1)
                {
                    data[index++] = data[i];
                }
            }

            for (int i = index; i < data.Length; i++)
            {
                data[i] = 0;
            }
        }

        public void Print()
        {
            foreach (var item in data)
            {
                Console.Write(item + "\t");
            }
            Console.WriteLine();
        }
    }
}
