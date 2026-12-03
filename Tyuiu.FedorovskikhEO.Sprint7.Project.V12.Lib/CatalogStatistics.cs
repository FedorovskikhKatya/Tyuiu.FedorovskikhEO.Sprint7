namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib
{
    public class CatalogStatistics_FEO
    {
        public int Count_FEO { get; private set; }
        public long TotalRam_FEO { get; private set; }
        public decimal AverageRam_FEO { get; private set; }
        public int MinRam_FEO { get; private set; }
        public int MaxRam_FEO { get; private set; }
        public List<string> Manufacturers_FEO { get; } = new List<string>();
        public List<int> ManufacturerCounts_FEO { get; } = new List<int>();

        public void AddComputer_FEO(string manufacturer, int ram)
        {
            if (Count_FEO == 0 || ram < MinRam_FEO)
                MinRam_FEO = ram;
            if (Count_FEO == 0 || ram > MaxRam_FEO)
                MaxRam_FEO = ram;
            Count_FEO++;
            TotalRam_FEO += ram;
            AverageRam_FEO = (decimal)TotalRam_FEO / Count_FEO;

            for (int i = 0; i < Manufacturers_FEO.Count; i++)
            {
                if (string.Equals(Manufacturers_FEO[i], manufacturer, StringComparison.OrdinalIgnoreCase))
                {
                    ManufacturerCounts_FEO[i]++;
                    return;
                }
            }
            Manufacturers_FEO.Add(manufacturer);
            ManufacturerCounts_FEO.Add(1);
        }
    }
}
