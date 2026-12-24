using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZubkovaMG.Sprint6.Task3.V14.Lib
{
    public class DataService : ISprint6Task3V14
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();

            if (rows > 1)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (result[1, j] % 2 == 0)
                    {
                        result[1, j] = 0;
                    }
                }
            }

            return result;
        }
    }
}



