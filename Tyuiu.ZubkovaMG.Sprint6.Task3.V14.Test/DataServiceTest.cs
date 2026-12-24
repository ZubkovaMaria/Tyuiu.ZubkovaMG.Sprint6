using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZubkovaMG.Sprint6.Task3.V14.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task3.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[5, 5]
            {
                {  1,   4,  -5, -12,  -8 },
                { -7, -20,  11, -13,   6 },
                {  2, -12,   1, -12,   3 },
                { -1,  -7, -20,  -6,  17 },
                { -3,   3,   2,  13, -17 }
            };

            int[,] wait = new int[5, 5]
            {
                {  1,   4,  -5, -12,  -8 },
                { -7,   0,  11, -13,   0 },
                {  2, -12,   1, -12,   3 },
                { -1,  -7, -20,  -6,  17 },
                { -3,   3,   2,  13, -17 }
            };

            int[,] res = ds.Calculate(mtrx);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}





