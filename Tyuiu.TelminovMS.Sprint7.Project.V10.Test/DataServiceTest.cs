using Tyuiu.TelminovMS.Sprint7.Project.V10.Lib;

namespace Tyuiu.TelminovMS.Sprint7.Project.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckGetCount()
        {
            DataService ds = new DataService();
            string[,] data = new string[,]
            {
                { "1", "Иванов И.И.", "101", "Тюмень", "8999", "Мышь", "500", "2", "1000", "2026-12-18" },
                { "2", "Петров П.П.", "102", "Тюмень", "8998", "Клавиатура", "3000", "1", "3000", "2026-12-19" }
            };

            Assert.AreEqual(2, ds.GetCount(data));
        }

        [TestMethod]
        public void CheckGetSum()
        {
            DataService ds = new DataService();
            string[,] data = new string[,]
            {
                { "1", "Иванов И.И.", "101", "Тюмень", "8999", "Мышь", "500", "2", "1000", "2026-12-18" },
                { "2", "Петров П.П.", "102", "Тюмень", "8998", "Клавиатура", "3000", "1", "3000", "2026-12-19" }
            };

            Assert.AreEqual(4000, ds.GetSum(data));
        }

        [TestMethod]
        public void CheckGetAverage()
        {
            DataService ds = new DataService();
            string[,] data = new string[,]
            {
                { "1", "Иванов И.И.", "101", "Тюмень", "8999", "Мышь", "500", "2", "1000", "2026-12-18" },
                { "2", "Петров П.П.", "102", "Тюмень", "8998", "Клавиатура", "3000", "1", "3000", "2026-12-19" }
            };

            Assert.AreEqual(2000, ds.GetAverage(data));
        }

        [TestMethod]
        public void CheckGetMin()
        {
            DataService ds = new DataService();
            string[,] data = new string[,]
            {
                { "1", "Иванов И.И.", "101", "Тюмень", "8999", "Мышь", "500", "2", "1000", "2026-12-18" },
                { "2", "Петров П.П.", "102", "Тюмень", "8998", "Клавиатура", "3000", "1", "3000", "2026-12-19" }
            };

            Assert.AreEqual(1000, ds.GetMin(data));
        }

        [TestMethod]
        public void CheckGetMax()
        {
            DataService ds = new DataService();
            string[,] data = new string[,]
            {
                { "1", "Иванов И.И.", "101", "Тюмень", "8999", "Мышь", "500", "2", "1000", "2026-12-18" },
                { "2", "Петров П.П.", "102", "Тюмень", "8998", "Клавиатура", "3000", "1", "3000", "2026-12-19" }
            };

            Assert.AreEqual(3000, ds.GetMax(data));
        }
    }
}
