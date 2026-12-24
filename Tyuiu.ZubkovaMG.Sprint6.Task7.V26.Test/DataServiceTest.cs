using Tyuiu.ZubkovaMG.Sprint6.Task7.V26.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task7.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "TestInPutFileTask7V26.csv");
            File.WriteAllLines(path, new string[]
            {
                "1;6;3",
                "4;5;2",
                "7;10;9"
            });

            int[,] wait = new int[3, 3]
            {
                { 1, 222, 3 },
                { 4,   5, 2 },
                { 7, 222, 9 }
            };

            int[,] res = ds.GetMatrix(path);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}