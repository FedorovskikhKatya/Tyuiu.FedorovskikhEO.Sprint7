using System.Globalization;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib
{
    public class CatalogQuery_FEO
    {
        public List<string[]> SelectRows_FEO(List<string[]> rows, string search, string manufacturer, int sortIndex)
        {
            List<string[]> result = new List<string[]>();
            int[] searchColumns = { 0, 1, 2, 7 };
            search = search.Trim();
            foreach (string[] row in rows)
            {
                if (manufacturer != "" && !string.Equals(row[0], manufacturer, StringComparison.OrdinalIgnoreCase))
                    continue;

                bool found = search == "";
                foreach (int column in searchColumns)
                {
                    if (!string.IsNullOrEmpty(row[column]) && row[column].Contains(search, StringComparison.OrdinalIgnoreCase))
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                    continue;

                int position = result.Count;
                while (sortIndex > 0 && position > 0 && ComesBefore_FEO(row, result[position - 1], sortIndex))
                    position--;
                result.Insert(position, row);
            }
            return result;
        }

        private bool ComesBefore_FEO(string[] first, string[] second, int sortIndex)
        {
            if (sortIndex == 1)
                return string.Compare(first[1], second[1], StringComparison.CurrentCultureIgnoreCase) < 0;
            if (sortIndex == 2)
            {
                if (!int.TryParse(first[4], out int firstRam))
                    return false;
                if (!int.TryParse(second[4], out int secondRam))
                    return true;
                return firstRam < secondRam;
            }

            if (!ReadFrequency_FEO(first[3], out decimal firstFrequency))
                return false;
            if (!ReadFrequency_FEO(second[3], out decimal secondFrequency))
                return true;
            return firstFrequency > secondFrequency;
        }

        private bool ReadFrequency_FEO(string text, out decimal frequency)
        {
            return decimal.TryParse(text?.Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out frequency);
        }
    }
}
