using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZubkovaMG.Sprint6.Task6.V12.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task6.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "TestInPutFileTask6V12.txt");
            File.WriteAllLines(path, new string[]
            {
                "hello world test",
                "new window cat",
                "dog how"
            });

            string res = ds.CollectTextFromFile(path);
            string wait = "world new window how";

            Assert.AreEqual(wait, res);
        }
    }
}





