using System.ComponentModel;
using Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib
{
    public class Computer_FEO
    {
        public string Manufacturer { get; }
        public string Model { get; }
        public string Processor { get; }
        public decimal FrequencyGHz { get; }
        public int RamGB { get; }
        public int DiskGB { get; }
        public DateTime ReleaseDate { get; }
        public string Seller { get; }
        public string Address { get; }
        public string Phone { get; }
        public string Notes { get; }

        public Computer_FEO(string manufacturer, string model, string processor, decimal frequencyGHz,
            int ramGB, int diskGB, DateTime releaseDate, string seller, string address, string phone, string notes)
        {
            Manufacturer = manufacturer;
            Model = model;
            Processor = processor;
            FrequencyGHz = frequencyGHz;
            RamGB = ramGB;
            DiskGB = diskGB;
            ReleaseDate = releaseDate;
            Seller = seller;
            Address = address;
            Phone = phone;
            Notes = notes;

        }           
    }
}

