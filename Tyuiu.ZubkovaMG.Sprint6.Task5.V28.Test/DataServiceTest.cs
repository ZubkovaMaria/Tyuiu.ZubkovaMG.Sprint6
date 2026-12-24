using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZubkovaMG.Sprint6.Task5.V28.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task5.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "TestInPutFileTask5V28.txt");
            File.WriteAllLines(path, new string[]
            {
                "-13",
                "19",
                "9.9994",
                "10",
                "12.5",
                "-4.1236"
            });

            double[] res = ds.LoadFromDataFile(path);
            double[] wait = new double[] { -13, 9.999, -4.124 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}