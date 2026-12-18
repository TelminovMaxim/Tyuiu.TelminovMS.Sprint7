using System.Text;

namespace Tyuiu.TelminovMS.Sprint7.Project.V10.Lib
{
    public class DataService
    {
        // Чтение CSV в двумерный массив строк
        public string[,] LoadFromFileData(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int rows = lines.Length;
            if (rows == 0) return new string[0, 0];

            int cols = lines[0].Split(';').Length;
            string[,] data = new string[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    data[i, j] = values[j];
                }
            }
            return data;
        }

        // Сохранение двумерного массива в CSV
        public void SaveToFileData(string path, string[,] data)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string line = "";
                for (int j = 0; j < cols; j++)
                {
                    line += data[i, j];
                    if (j < cols - 1) line += ";";
                }
                lines[i] = line;
            }
            // UTF8 с BOM, чтобы Excel не ломал русские буквы
            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        // Статистика по 8-му столбцу (Стоимость)
        public int GetCount(string[,] data)
        {
            return data.GetLength(0);
        }

        public double GetSum(string[,] data)
        {
            double sum = 0;
            for (int i = 0; i < data.GetLength(0); i++)
            {
                sum += Convert.ToDouble(data[i, 8]);
            }
            return Math.Round(sum, 2);
        }

        public double GetAverage(string[,] data)
        {
            if (data.GetLength(0) == 0) return 0;
            return Math.Round(GetSum(data) / GetCount(data), 2);
        }

        public double GetMin(string[,] data)
        {
            if (data.GetLength(0) == 0) return 0;
            double min = Convert.ToDouble(data[0, 8]);
            for (int i = 1; i < data.GetLength(0); i++)
            {
                double val = Convert.ToDouble(data[i, 8]);
                if (val < min) min = val;
            }
            return min;
        }

        public double GetMax(string[,] data)
        {
            if (data.GetLength(0) == 0) return 0;
            double max = Convert.ToDouble(data[0, 8]);
            for (int i = 1; i < data.GetLength(0); i++)
            {
                double val = Convert.ToDouble(data[i, 8]);
                if (val > max) max = val;
            }
            return max;
        }

    }
}
