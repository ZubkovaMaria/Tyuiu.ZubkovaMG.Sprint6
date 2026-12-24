using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZubkovaMG.Sprint6.Task4.V13.Lib
{
    public class DataService : ISprint6Task4V13
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) + 1;
                double y;

                if (Math.Abs(denominator) < 1e-9)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round(3 * x + 2 - (2 * x - x) / denominator, 2);
                }

                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}