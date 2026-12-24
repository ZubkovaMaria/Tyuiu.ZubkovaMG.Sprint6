using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ZubkovaMG.Sprint6.Task5.V28.Lib
{
    public class DataService : ISprint6Task5V28
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            List<double> numsList = new List<double>();

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string normalized = line.Trim().Replace(',', '.');
                    double val = Convert.ToDouble(normalized, CultureInfo.InvariantCulture);
                    numsList.Add(Math.Round(val, 3));
                }
            }

            len = numsList.Count;
            double[] numsArray = numsList.Where(val => val < 10).ToArray();
            return numsArray;
        }
    }
}