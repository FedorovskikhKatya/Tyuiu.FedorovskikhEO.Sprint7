using System.Globalization;
using System.Text;

namespace Tyuiu.FedorovskikhEO.Sprint7.Project.V12.Lib
{
    public class DataService_FEO
    {
        private const string Header = "Manufacturer;Model;Processor;FrequencyGHz;RamGB;DiskGB;ReleaseDate;Seller;Address;Phone;Notes";

        public List<Computer_FEO> ReadComputers_FEO(string path)
        {
            string text = File.ReadAllText(path, new UTF8Encoding(false, true));
            string[] rows = SplitCsv_FEO(text, '\n');
            List<Computer_FEO> computers = new List<Computer_FEO>();
            if (rows.Length == 0)
                return computers;

            string[] columns = ReadFields_FEO(rows[0]);
            if (columns.Length != 11 || string.Join(";", columns) != Header)
                throw new InvalidDataException("Проверьте заголовок CSV.");
            for (int i = 1; i < rows.Length; i++)
            {
                string[] fields = ReadFields_FEO(rows[i]);
                if (fields.Length != 11)
                    throw new InvalidDataException("В записи " + (i + 1) + " должно быть 11 полей.");

                computers.Add(CreateComputer_FEO(fields, "yyyy-MM-dd"));
            }
            return computers;
        }

        public Computer_FEO CreateComputer_FEO(string[] fields, string dateFormat)
        {
            decimal frequency = decimal.Parse(fields[3], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
            int ram = Convert.ToInt32(fields[4]);
            int disk = Convert.ToInt32(fields[5]);
            DateTime date = DateTime.ParseExact(fields[6], dateFormat, CultureInfo.InvariantCulture);
            return new Computer_FEO(fields[0], fields[1], fields[2], frequency, ram, disk,
                date, fields[7], fields[8], fields[9], fields[10]);
        }

        private string[] ReadFields_FEO(string row)
        {
            if (!row.Contains('"'))
                return row.Split(';');

            string[] fields = SplitCsv_FEO(row, ';');
            for (int i = 0; i < fields.Length; i++)
            {
                string field = fields[i];
                if (field.Length >= 2 && field[0] == '"' && field[field.Length - 1] == '"')
                    fields[i] = field.Substring(1, field.Length - 2).Replace("\"\"", "\"");
            }
            return fields;
        }

        private string[] SplitCsv_FEO(string text, char separator)
        {
            List<string> parts = new List<string>();
            bool inQuotes = false;
            int start = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];
                if (symbol == '"')
                    inQuotes = !inQuotes;
                bool endOfLine = separator == '\n' && symbol == '\r';
                if (!inQuotes && (symbol == separator || endOfLine))
                {
                    parts.Add(text.Substring(start, i - start));
                    if (endOfLine && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;
                    start = i + 1;
                }
            }
            if (inQuotes)
                throw new InvalidDataException("В CSV не закрыты кавычки.");
            if (start < text.Length || separator == ';')
                parts.Add(text.Substring(start));
            return parts.ToArray();
        }

        public void WriteComputers_FEO(string path, List<Computer_FEO> computers)
        {
            List<string> lines = new List<string>();
            lines.Add(Header);
            foreach (Computer_FEO computer in computers)
            {
                string[] fields = { computer.Manufacturer, computer.Model, computer.Processor,
                    computer.FrequencyGHz.ToString(CultureInfo.InvariantCulture), computer.RamGB.ToString(),
                    computer.DiskGB.ToString(), computer.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    computer.Seller, computer.Address, computer.Phone, computer.Notes };

                for (int i = 0; i < fields.Length; i++)
                {
                    string field = fields[i];
                    if (field.Contains(';') || field.Contains('"') || field.Contains('\r') || field.Contains('\n'))
                        fields[i] = "\"" + field.Replace("\"", "\"\"") + "\"";
                }
                lines.Add(string.Join(";", fields));
            }

            string directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
            string temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
            try
            {
                File.WriteAllLines(temporaryPath, lines, Encoding.UTF8);
                File.Move(temporaryPath, path, true);
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
