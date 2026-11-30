using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Test
{
    [TestClass]
    public class DataServiceTest_FEO
    {
        private readonly DataService_FEO dataService = new DataService_FEO();
        private readonly string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        [TestMethod]
        public void ReadComputerFields_FEO()
        {
            string path = Path.Combine(dataFolder, "special-fields.csv");
            string[] lines = File.ReadAllLines(path);
            string[] fields = lines[1].Split(';');

            List<Computer_FEO> computers = dataService.ReadComputers_FEO(path);

            Computer_FEO computer = computers[0];
            Assert.AreEqual(fields[0], computer.Manufacturer);
            Assert.AreEqual(fields[1], computer.Model);
            Assert.AreEqual(fields[2], computer.Processor);
            Assert.AreEqual(Convert.ToDecimal(fields[3], CultureInfo.InvariantCulture), computer.FrequencyGHz);
            Assert.AreEqual(Convert.ToInt32(fields[4]), computer.RamGB);
            Assert.AreEqual(Convert.ToInt32(fields[5]), computer.DiskGB);
            Assert.AreEqual(fields[6], computer.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            Assert.AreEqual(fields[7], computer.Seller);
            Assert.AreEqual(fields[8], computer.Address);
            Assert.AreEqual(fields[9], computer.Phone);
            Assert.AreEqual(fields[10], computer.Notes);
        }

        [TestMethod]
        public void ReadCsv_FEO()
        {
            string path = Path.Combine(dataFolder, "special-fields.csv");
            List<Computer_FEO> computers = dataService.ReadComputers_FEO(path);

            Assert.AreEqual(2, computers.Count);
            Assert.AreEqual("", computers[1].Address);
            StringAssert.Contains(computers[1].Notes, ";");
            StringAssert.Contains(computers[1].Notes, "\"");
            StringAssert.Contains(computers[1].Notes.Replace("\r\n", "\n"), "\n\n");
        }
    }
}
