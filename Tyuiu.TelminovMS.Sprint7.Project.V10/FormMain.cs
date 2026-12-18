using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.TelminovMS.Sprint7.Project.V10.Lib;

namespace Tyuiu.TelminovMS.Sprint7.Project.V10
{
    public partial class FormMain_TMS : Form
    {
        DataService ds = new DataService();

        public FormMain_TMS()
        {
            InitializeComponent();
        }

        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Приложение для учёта заказов (Вариант 10)\nВыполнил: Тельминов М.С., группа ИСТНб-26-1", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Guide_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1. Откройте CSV-файл или добавьте заказ кнопкой '+ Добавить заказ'.\n2. Редактируйте ячейки прямо в таблице (Стоимость считается автоматически).\n3. Сортировка работает по клику на заголовок столбца.\n4. Используйте поиск, фильтр и кнопку 'Сохранить'.", "Руководство пользователя", MessageBoxButtons.OK, MessageBoxIcon.Question);
        }

        private void DataGridViewOrders_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6 || e.ColumnIndex == 7)
            {
                try
                {
                    int row = e.RowIndex;
                    double price = Convert.ToDouble(dataGridViewOrders_TMS.Rows[row].Cells[6].Value);
                    int qty = Convert.ToInt32(dataGridViewOrders_TMS.Rows[row].Cells[7].Value);

                    dataGridViewOrders_TMS.Rows[row].Cells[8].Value = (price * qty).ToString();
                    UpdateStatsAndChart();
                }
                catch
                {
                    MessageBox.Show("Введите корректное число в цену или количество!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void OpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogCsv_TMS.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[,] data = ds.LoadFromFileData(openFileDialogCsv_TMS.FileName);
                    dataGridViewOrders_TMS.Rows.Clear();

                    int rows = data.GetLength(0);
                    int cols = data.GetLength(1);

                    for (int i = 0; i < rows; i++)
                    {
                        string[] row = new string[cols];
                        for (int j = 0; j < cols; j++)
                        {
                            row[j] = data[i, j];
                        }
                        dataGridViewOrders_TMS.Rows.Add(row);
                    }
                    UpdateStatsAndChart();
                }
                catch
                {
                    MessageBox.Show("Не удалось открыть файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile_Click(object sender, EventArgs e)
        {
            if (saveFileDialogCsv_TMS.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int rows = dataGridViewOrders_TMS.Rows.Count;
                    string[,] data = new string[rows, 10];

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            if (dataGridViewOrders_TMS.Rows[i].Cells[j].Value != null)
                            {
                                data[i, j] = dataGridViewOrders_TMS.Rows[i].Cells[j].Value.ToString();
                            }
                            else
                            {
                                data[i, j] = "";
                            }
                        }
                    }

                    ds.SaveToFileData(saveFileDialogCsv_TMS.FileName, data);
                    MessageBox.Show("Файл успешно сохранён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Не удалось сохранить файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddRow_Click(object sender, EventArgs e)
        {
            int nextId = dataGridViewOrders_TMS.Rows.Count + 1;
            dataGridViewOrders_TMS.Rows.Add(
                nextId.ToString(), "Новый клиент", "000", "Тюмень", "89000000000",
                "Товар", "100", "1", "100", DateTime.Now.ToString("yyyy-MM-dd")
            );
            UpdateStatsAndChart();
        }

        private void DeleteRow_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders_TMS.CurrentRow != null)
            {
                dataGridViewOrders_TMS.Rows.Remove(dataGridViewOrders_TMS.CurrentRow);
                UpdateStatsAndChart();
            }
        }

        private void Search_Click(object sender, EventArgs e)
        {
            string query = textBoxSearch_TMS.Text.ToLower();

            for (int i = 0; i < dataGridViewOrders_TMS.Rows.Count; i++)
            {
                bool found = false;
                for (int j = 0; j < 10; j++)
                {
                    if (dataGridViewOrders_TMS.Rows[i].Cells[j].Value != null)
                    {
                        string text = dataGridViewOrders_TMS.Rows[i].Cells[j].Value.ToString().ToLower();
                        if (text.Contains(query))
                        {
                            found = true;
                        }
                    }
                }
                dataGridViewOrders_TMS.Rows[i].Visible = found;
            }
            UpdateStatsAndChart();
        }

        private void Filter_Click(object sender, EventArgs e)
        {
            try
            {
                double min = 0;
                double max = 999999999;

                if (textBoxFilterMin_TMS.Text != "")
                {
                    min = Convert.ToDouble(textBoxFilterMin_TMS.Text);
                }
                if (textBoxFilterMax_TMS.Text != "")
                {
                    max = Convert.ToDouble(textBoxFilterMax_TMS.Text);
                }

                for (int i = 0; i < dataGridViewOrders_TMS.Rows.Count; i++)
                {
                    double cost = Convert.ToDouble(dataGridViewOrders_TMS.Rows[i].Cells[8].Value);

                    if (cost >= min && cost <= max)
                    {
                        dataGridViewOrders_TMS.Rows[i].Visible = true;
                    }
                    else
                    {
                        dataGridViewOrders_TMS.Rows[i].Visible = false;
                    }
                }
                UpdateStatsAndChart();
            }
            catch
            {
                MessageBox.Show("Введите числа в поля фильтра!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            textBoxSearch_TMS.Text = "";
            textBoxFilterMin_TMS.Text = "";
            textBoxFilterMax_TMS.Text = "";

            for (int i = 0; i < dataGridViewOrders_TMS.Rows.Count; i++)
            {
                dataGridViewOrders_TMS.Rows[i].Visible = true;
            }
            UpdateStatsAndChart();
        }

        private void UpdateStatsAndChart()
        {
            int count = 0;
            for (int i = 0; i < dataGridViewOrders_TMS.Rows.Count; i++)
            {
                if (dataGridViewOrders_TMS.Rows[i].Visible == true)
                {
                    count++;
                }
            }

            string[,] data = new string[count, 10];
            int r = 0;

            for (int i = 0; i < dataGridViewOrders_TMS.Rows.Count; i++)
            {
                if (dataGridViewOrders_TMS.Rows[i].Visible == true)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        if (dataGridViewOrders_TMS.Rows[i].Cells[j].Value != null)
                        {
                            data[r, j] = dataGridViewOrders_TMS.Rows[i].Cells[j].Value.ToString();
                        }
                        else
                        {
                            data[r, j] = "";
                        }
                    }
                    r++;
                }
            }

            labelStatsCount_TMS.Text = "Количество: " + ds.GetCount(data);
            labelStatsSum_TMS.Text = "Общая сумма: " + ds.GetSum(data);
            labelStatsAvg_TMS.Text = "Средняя стоимость: " + ds.GetAverage(data);
            labelStatsMin_TMS.Text = "Минимум: " + ds.GetMin(data);
            labelStatsMax_TMS.Text = "Максимум: " + ds.GetMax(data);

            chartOrders_TMS.Series.Clear();
            Series series = new Series("Стоимость");
            series.ChartType = SeriesChartType.Column;
            series.IsXValueIndexed = true;

            for (int i = 0; i < count; i++)
            {
                string product = data[i, 5];
                double cost = Convert.ToDouble(data[i, 8]);
                series.Points.AddXY(product, cost);
            }

            chartOrders_TMS.ChartAreas[0].AxisX.Interval = 1;
            chartOrders_TMS.Series.Add(series);
        }
    }
}