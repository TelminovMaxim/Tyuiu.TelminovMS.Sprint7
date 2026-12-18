namespace Tyuiu.TelminovMS.Sprint7.Project.V10
{
    partial class FormMain_TMS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            menuStripMain_TMS = new MenuStrip();
            toolStripMenuItemFile_TMS = new ToolStripMenuItem();
            toolStripMenuItemOpen_TMS = new ToolStripMenuItem();
            toolStripMenuItemSave_TMS = new ToolStripMenuItem();
            toolStripMenuItemHelp_TMS = new ToolStripMenuItem();
            toolStripMenuItemGuide_TMS = new ToolStripMenuItem();
            toolStripMenuItemAbout_TMS = new ToolStripMenuItem();
            toolStripActions_TMS = new ToolStrip();
            toolStripButtonOpen_TMS = new ToolStripButton();
            toolStripButtonSave_TMS = new ToolStripButton();
            toolStripSeparator1_TMS = new ToolStripSeparator();
            toolStripButtonAdd_TMS = new ToolStripButton();
            toolStripButtonDelete_TMS = new ToolStripButton();
            toolStripSeparator2_TMS = new ToolStripSeparator();
            panelControls_TMS = new Panel();
            buttonReset_TMS = new Button();
            buttonFilter_TMS = new Button();
            textBoxFilterMax_TMS = new TextBox();
            labelFilterMax_TMS = new Label();
            textBoxFilterMin_TMS = new TextBox();
            labelFilterMin_TMS = new Label();
            buttonSearch_TMS = new Button();
            textBoxSearch_TMS = new TextBox();
            labelSearch_TMS = new Label();
            splitContainerMain_TMS = new SplitContainer();
            dataGridViewOrders_TMS = new DataGridView();
            columnOrderId_TMS = new DataGridViewTextBoxColumn();
            columnClientFio_TMS = new DataGridViewTextBoxColumn();
            columnAccount_TMS = new DataGridViewTextBoxColumn();
            columnAddress_TMS = new DataGridViewTextBoxColumn();
            columnPhone_TMS = new DataGridViewTextBoxColumn();
            columnProduct_TMS = new DataGridViewTextBoxColumn();
            columnPrice_TMS = new DataGridViewTextBoxColumn();
            columnQuantity_TMS = new DataGridViewTextBoxColumn();
            columnTotalCost_TMS = new DataGridViewTextBoxColumn();
            columnDate_TMS = new DataGridViewTextBoxColumn();
            chartOrders_TMS = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxStats_TMS = new GroupBox();
            labelStatsMax_TMS = new Label();
            labelStatsMin_TMS = new Label();
            labelStatsAvg_TMS = new Label();
            labelStatsSum_TMS = new Label();
            labelStatsCount_TMS = new Label();
            openFileDialogCsv_TMS = new OpenFileDialog();
            saveFileDialogCsv_TMS = new SaveFileDialog();
            toolTipMain_TMS = new ToolTip(components);
            menuStripMain_TMS.SuspendLayout();
            toolStripActions_TMS.SuspendLayout();
            panelControls_TMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_TMS).BeginInit();
            splitContainerMain_TMS.Panel1.SuspendLayout();
            splitContainerMain_TMS.Panel2.SuspendLayout();
            splitContainerMain_TMS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders_TMS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartOrders_TMS).BeginInit();
            groupBoxStats_TMS.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain_TMS
            // 
            menuStripMain_TMS.Items.AddRange(new ToolStripItem[] { toolStripMenuItemFile_TMS, toolStripMenuItemHelp_TMS });
            menuStripMain_TMS.Location = new Point(0, 0);
            menuStripMain_TMS.Name = "menuStripMain_TMS";
            menuStripMain_TMS.Size = new Size(1100, 24);
            menuStripMain_TMS.TabIndex = 0;
            // 
            // toolStripMenuItemFile_TMS
            // 
            toolStripMenuItemFile_TMS.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemOpen_TMS, toolStripMenuItemSave_TMS });
            toolStripMenuItemFile_TMS.Name = "toolStripMenuItemFile_TMS";
            toolStripMenuItemFile_TMS.Size = new Size(48, 20);
            toolStripMenuItemFile_TMS.Text = "Файл";
            // 
            // toolStripMenuItemOpen_TMS
            // 
            toolStripMenuItemOpen_TMS.Name = "toolStripMenuItemOpen_TMS";
            toolStripMenuItemOpen_TMS.Size = new Size(180, 22);
            toolStripMenuItemOpen_TMS.Text = "Открыть CSV";
            toolStripMenuItemOpen_TMS.Click += OpenFile_Click;
            // 
            // toolStripMenuItemSave_TMS
            // 
            toolStripMenuItemSave_TMS.Name = "toolStripMenuItemSave_TMS";
            toolStripMenuItemSave_TMS.Size = new Size(180, 22);
            toolStripMenuItemSave_TMS.Text = "Сохранить CSV";
            toolStripMenuItemSave_TMS.Click += SaveFile_Click;
            // 
            // toolStripMenuItemHelp_TMS
            // 
            toolStripMenuItemHelp_TMS.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemGuide_TMS, toolStripMenuItemAbout_TMS });
            toolStripMenuItemHelp_TMS.Name = "toolStripMenuItemHelp_TMS";
            toolStripMenuItemHelp_TMS.Size = new Size(65, 20);
            toolStripMenuItemHelp_TMS.Text = "Справка";
            // 
            // toolStripMenuItemGuide_TMS
            // 
            toolStripMenuItemGuide_TMS.Name = "toolStripMenuItemGuide_TMS";
            toolStripMenuItemGuide_TMS.Size = new Size(221, 22);
            toolStripMenuItemGuide_TMS.Text = "Руководство пользователя";
            toolStripMenuItemGuide_TMS.Click += Guide_Click;
            // 
            // toolStripMenuItemAbout_TMS
            // 
            toolStripMenuItemAbout_TMS.Name = "toolStripMenuItemAbout_TMS";
            toolStripMenuItemAbout_TMS.Size = new Size(221, 22);
            toolStripMenuItemAbout_TMS.Text = "О программе";
            toolStripMenuItemAbout_TMS.Click += About_Click;
            // 
            // toolStripActions_TMS
            // 
            toolStripActions_TMS.Items.AddRange(new ToolStripItem[] { toolStripButtonOpen_TMS, toolStripButtonSave_TMS, toolStripSeparator1_TMS, toolStripButtonAdd_TMS, toolStripButtonDelete_TMS, toolStripSeparator2_TMS });
            toolStripActions_TMS.Location = new Point(0, 24);
            toolStripActions_TMS.Name = "toolStripActions_TMS";
            toolStripActions_TMS.Size = new Size(1100, 25);
            toolStripActions_TMS.TabIndex = 1;
            // 
            // toolStripButtonOpen_TMS
            // 
            toolStripButtonOpen_TMS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_TMS.Name = "toolStripButtonOpen_TMS";
            toolStripButtonOpen_TMS.Size = new Size(58, 22);
            toolStripButtonOpen_TMS.Text = "Открыть";
            toolStripButtonOpen_TMS.Click += OpenFile_Click;
            // 
            // toolStripButtonSave_TMS
            // 
            toolStripButtonSave_TMS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_TMS.Name = "toolStripButtonSave_TMS";
            toolStripButtonSave_TMS.Size = new Size(69, 22);
            toolStripButtonSave_TMS.Text = "Сохранить";
            toolStripButtonSave_TMS.Click += SaveFile_Click;
            // 
            // toolStripSeparator1_TMS
            // 
            toolStripSeparator1_TMS.Name = "toolStripSeparator1_TMS";
            toolStripSeparator1_TMS.Size = new Size(6, 25);
            // 
            // toolStripButtonAdd_TMS
            // 
            toolStripButtonAdd_TMS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAdd_TMS.Name = "toolStripButtonAdd_TMS";
            toolStripButtonAdd_TMS.Size = new Size(105, 22);
            toolStripButtonAdd_TMS.Text = "+ Добавить заказ";
            toolStripButtonAdd_TMS.Click += AddRow_Click;
            // 
            // toolStripButtonDelete_TMS
            // 
            toolStripButtonDelete_TMS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDelete_TMS.Name = "toolStripButtonDelete_TMS";
            toolStripButtonDelete_TMS.Size = new Size(94, 22);
            toolStripButtonDelete_TMS.Text = "- Удалить заказ";
            toolStripButtonDelete_TMS.Click += DeleteRow_Click;
            // 
            // toolStripSeparator2_TMS
            // 
            toolStripSeparator2_TMS.Name = "toolStripSeparator2_TMS";
            toolStripSeparator2_TMS.Size = new Size(6, 25);
            // 
            // panelControls_TMS
            // 
            panelControls_TMS.Controls.Add(buttonReset_TMS);
            panelControls_TMS.Controls.Add(buttonFilter_TMS);
            panelControls_TMS.Controls.Add(textBoxFilterMax_TMS);
            panelControls_TMS.Controls.Add(labelFilterMax_TMS);
            panelControls_TMS.Controls.Add(textBoxFilterMin_TMS);
            panelControls_TMS.Controls.Add(labelFilterMin_TMS);
            panelControls_TMS.Controls.Add(buttonSearch_TMS);
            panelControls_TMS.Controls.Add(textBoxSearch_TMS);
            panelControls_TMS.Controls.Add(labelSearch_TMS);
            panelControls_TMS.Dock = DockStyle.Top;
            panelControls_TMS.Location = new Point(0, 49);
            panelControls_TMS.Name = "panelControls_TMS";
            panelControls_TMS.Size = new Size(1100, 45);
            panelControls_TMS.TabIndex = 2;
            // 
            // buttonReset_TMS
            // 
            buttonReset_TMS.Location = new Point(635, 9);
            buttonReset_TMS.Name = "buttonReset_TMS";
            buttonReset_TMS.Size = new Size(75, 25);
            buttonReset_TMS.TabIndex = 0;
            buttonReset_TMS.Text = "Сброс";
            toolTipMain_TMS.SetToolTip(buttonReset_TMS, "Показать все строки");
            buttonReset_TMS.Click += Reset_Click;
            // 
            // buttonFilter_TMS
            // 
            buttonFilter_TMS.Location = new Point(555, 9);
            buttonFilter_TMS.Name = "buttonFilter_TMS";
            buttonFilter_TMS.Size = new Size(75, 25);
            buttonFilter_TMS.TabIndex = 1;
            buttonFilter_TMS.Text = "Фильтр";
            toolTipMain_TMS.SetToolTip(buttonFilter_TMS, "Показать заказы в заданном диапазоне стоимости");
            buttonFilter_TMS.Click += Filter_Click;
            // 
            // textBoxFilterMax_TMS
            // 
            textBoxFilterMax_TMS.Location = new Point(475, 10);
            textBoxFilterMax_TMS.Name = "textBoxFilterMax_TMS";
            textBoxFilterMax_TMS.Size = new Size(70, 23);
            textBoxFilterMax_TMS.TabIndex = 2;
            // 
            // labelFilterMax_TMS
            // 
            labelFilterMax_TMS.AutoSize = true;
            labelFilterMax_TMS.Location = new Point(450, 14);
            labelFilterMax_TMS.Name = "labelFilterMax_TMS";
            labelFilterMax_TMS.Size = new Size(23, 15);
            labelFilterMax_TMS.TabIndex = 3;
            labelFilterMax_TMS.Text = "до:";
            // 
            // textBoxFilterMin_TMS
            // 
            textBoxFilterMin_TMS.Location = new Point(375, 10);
            textBoxFilterMin_TMS.Name = "textBoxFilterMin_TMS";
            textBoxFilterMin_TMS.Size = new Size(70, 23);
            textBoxFilterMin_TMS.TabIndex = 4;
            // 
            // labelFilterMin_TMS
            // 
            labelFilterMin_TMS.AutoSize = true;
            labelFilterMin_TMS.Location = new Point(310, 14);
            labelFilterMin_TMS.Name = "labelFilterMin_TMS";
            labelFilterMin_TMS.Size = new Size(63, 15);
            labelFilterMin_TMS.TabIndex = 5;
            labelFilterMin_TMS.Text = "Сумма от:";
            // 
            // buttonSearch_TMS
            // 
            buttonSearch_TMS.Location = new Point(215, 9);
            buttonSearch_TMS.Name = "buttonSearch_TMS";
            buttonSearch_TMS.Size = new Size(75, 25);
            buttonSearch_TMS.TabIndex = 6;
            buttonSearch_TMS.Text = "Найти";
            toolTipMain_TMS.SetToolTip(buttonSearch_TMS, "Найти совпадения в таблице");
            buttonSearch_TMS.Click += Search_Click;
            // 
            // textBoxSearch_TMS
            // 
            textBoxSearch_TMS.Location = new Point(60, 10);
            textBoxSearch_TMS.Name = "textBoxSearch_TMS";
            textBoxSearch_TMS.Size = new Size(150, 23);
            textBoxSearch_TMS.TabIndex = 7;
            toolTipMain_TMS.SetToolTip(textBoxSearch_TMS, "Введите ФИО, товар или номер заказа");
            // 
            // labelSearch_TMS
            // 
            labelSearch_TMS.AutoSize = true;
            labelSearch_TMS.Location = new Point(10, 14);
            labelSearch_TMS.Name = "labelSearch_TMS";
            labelSearch_TMS.Size = new Size(45, 15);
            labelSearch_TMS.TabIndex = 8;
            labelSearch_TMS.Text = "Поиск:";
            // 
            // splitContainerMain_TMS
            // 
            splitContainerMain_TMS.Dock = DockStyle.Fill;
            splitContainerMain_TMS.Location = new Point(0, 94);
            splitContainerMain_TMS.Name = "splitContainerMain_TMS";
            // 
            // splitContainerMain_TMS.Panel1
            // 
            splitContainerMain_TMS.Panel1.Controls.Add(dataGridViewOrders_TMS);
            // 
            // splitContainerMain_TMS.Panel2
            // 
            splitContainerMain_TMS.Panel2.Controls.Add(chartOrders_TMS);
            splitContainerMain_TMS.Panel2.Controls.Add(groupBoxStats_TMS);
            splitContainerMain_TMS.Size = new Size(1100, 506);
            splitContainerMain_TMS.SplitterDistance = 700;
            splitContainerMain_TMS.TabIndex = 3;
            // 
            // dataGridViewOrders_TMS
            // 
            dataGridViewOrders_TMS.AllowUserToAddRows = false;
            dataGridViewOrders_TMS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOrders_TMS.Columns.AddRange(new DataGridViewColumn[] { columnOrderId_TMS, columnClientFio_TMS, columnAccount_TMS, columnAddress_TMS, columnPhone_TMS, columnProduct_TMS, columnPrice_TMS, columnQuantity_TMS, columnTotalCost_TMS, columnDate_TMS });
            dataGridViewOrders_TMS.Dock = DockStyle.Fill;
            dataGridViewOrders_TMS.Location = new Point(0, 0);
            dataGridViewOrders_TMS.Name = "dataGridViewOrders_TMS";
            dataGridViewOrders_TMS.Size = new Size(700, 506);
            dataGridViewOrders_TMS.TabIndex = 0;
            dataGridViewOrders_TMS.CellEndEdit += DataGridViewOrders_CellEndEdit;
            // 
            // columnOrderId_TMS
            // 
            columnOrderId_TMS.HeaderText = "№ заказа";
            columnOrderId_TMS.Name = "columnOrderId_TMS";
            // 
            // columnClientFio_TMS
            // 
            columnClientFio_TMS.HeaderText = "ФИО клиента";
            columnClientFio_TMS.Name = "columnClientFio_TMS";
            // 
            // columnAccount_TMS
            // 
            columnAccount_TMS.HeaderText = "№ счёта";
            columnAccount_TMS.Name = "columnAccount_TMS";
            // 
            // columnAddress_TMS
            // 
            columnAddress_TMS.HeaderText = "Адрес";
            columnAddress_TMS.Name = "columnAddress_TMS";
            // 
            // columnPhone_TMS
            // 
            columnPhone_TMS.HeaderText = "Телефон";
            columnPhone_TMS.Name = "columnPhone_TMS";
            // 
            // columnProduct_TMS
            // 
            columnProduct_TMS.HeaderText = "Товар";
            columnProduct_TMS.Name = "columnProduct_TMS";
            // 
            // columnPrice_TMS
            // 
            columnPrice_TMS.HeaderText = "Цена";
            columnPrice_TMS.Name = "columnPrice_TMS";
            // 
            // columnQuantity_TMS
            // 
            columnQuantity_TMS.HeaderText = "Кол-во";
            columnQuantity_TMS.Name = "columnQuantity_TMS";
            // 
            // columnTotalCost_TMS
            // 
            columnTotalCost_TMS.HeaderText = "Стоимость";
            columnTotalCost_TMS.Name = "columnTotalCost_TMS";
            columnTotalCost_TMS.ReadOnly = true;
            // 
            // columnDate_TMS
            // 
            columnDate_TMS.HeaderText = "Дата";
            columnDate_TMS.Name = "columnDate_TMS";
            // 
            // chartOrders_TMS
            // 
            chartArea1.Name = "MainArea";
            chartOrders_TMS.ChartAreas.Add(chartArea1);
            chartOrders_TMS.Dock = DockStyle.Fill;
            chartOrders_TMS.Location = new Point(0, 140);
            chartOrders_TMS.Name = "chartOrders_TMS";
            chartOrders_TMS.Size = new Size(396, 366);
            chartOrders_TMS.TabIndex = 0;
            title1.Name = "Title1";
            title1.Text = "Стоимость заказов по товарам";
            chartOrders_TMS.Titles.Add(title1);
            // 
            // groupBoxStats_TMS
            // 
            groupBoxStats_TMS.Controls.Add(labelStatsMax_TMS);
            groupBoxStats_TMS.Controls.Add(labelStatsMin_TMS);
            groupBoxStats_TMS.Controls.Add(labelStatsAvg_TMS);
            groupBoxStats_TMS.Controls.Add(labelStatsSum_TMS);
            groupBoxStats_TMS.Controls.Add(labelStatsCount_TMS);
            groupBoxStats_TMS.Dock = DockStyle.Top;
            groupBoxStats_TMS.Location = new Point(0, 0);
            groupBoxStats_TMS.Name = "groupBoxStats_TMS";
            groupBoxStats_TMS.Size = new Size(396, 140);
            groupBoxStats_TMS.TabIndex = 1;
            groupBoxStats_TMS.TabStop = false;
            groupBoxStats_TMS.Text = "Статистика по заказам";
            // 
            // labelStatsMax_TMS
            // 
            labelStatsMax_TMS.AutoSize = true;
            labelStatsMax_TMS.Location = new Point(15, 105);
            labelStatsMax_TMS.Name = "labelStatsMax_TMS";
            labelStatsMax_TMS.Size = new Size(79, 15);
            labelStatsMax_TMS.TabIndex = 0;
            labelStatsMax_TMS.Text = "Максимум: 0";
            // 
            // labelStatsMin_TMS
            // 
            labelStatsMin_TMS.AutoSize = true;
            labelStatsMin_TMS.Location = new Point(15, 85);
            labelStatsMin_TMS.Name = "labelStatsMin_TMS";
            labelStatsMin_TMS.Size = new Size(75, 15);
            labelStatsMin_TMS.TabIndex = 1;
            labelStatsMin_TMS.Text = "Минимум: 0";
            // 
            // labelStatsAvg_TMS
            // 
            labelStatsAvg_TMS.AutoSize = true;
            labelStatsAvg_TMS.Location = new Point(15, 65);
            labelStatsAvg_TMS.Name = "labelStatsAvg_TMS";
            labelStatsAvg_TMS.Size = new Size(126, 15);
            labelStatsAvg_TMS.TabIndex = 2;
            labelStatsAvg_TMS.Text = "Средняя стоимость: 0";
            // 
            // labelStatsSum_TMS
            // 
            labelStatsSum_TMS.AutoSize = true;
            labelStatsSum_TMS.Location = new Point(15, 45);
            labelStatsSum_TMS.Name = "labelStatsSum_TMS";
            labelStatsSum_TMS.Size = new Size(97, 15);
            labelStatsSum_TMS.TabIndex = 3;
            labelStatsSum_TMS.Text = "Общая сумма: 0";
            // 
            // labelStatsCount_TMS
            // 
            labelStatsCount_TMS.AutoSize = true;
            labelStatsCount_TMS.Location = new Point(15, 25);
            labelStatsCount_TMS.Name = "labelStatsCount_TMS";
            labelStatsCount_TMS.Size = new Size(84, 15);
            labelStatsCount_TMS.TabIndex = 4;
            labelStatsCount_TMS.Text = "Количество: 0";
            // 
            // openFileDialogCsv_TMS
            // 
            openFileDialogCsv_TMS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // saveFileDialogCsv_TMS
            // 
            saveFileDialogCsv_TMS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // 
            // FormMain_TMS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(splitContainerMain_TMS);
            Controls.Add(panelControls_TMS);
            Controls.Add(toolStripActions_TMS);
            Controls.Add(menuStripMain_TMS);
            MainMenuStrip = menuStripMain_TMS;
            Name = "FormMain_TMS";
            Text = "Управление заказами | Вариант 10 | Тельминов М.С.";
            menuStripMain_TMS.ResumeLayout(false);
            menuStripMain_TMS.PerformLayout();
            toolStripActions_TMS.ResumeLayout(false);
            toolStripActions_TMS.PerformLayout();
            panelControls_TMS.ResumeLayout(false);
            panelControls_TMS.PerformLayout();
            splitContainerMain_TMS.Panel1.ResumeLayout(false);
            splitContainerMain_TMS.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain_TMS).EndInit();
            splitContainerMain_TMS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders_TMS).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartOrders_TMS).EndInit();
            groupBoxStats_TMS.ResumeLayout(false);
            groupBoxStats_TMS.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain_TMS;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemFile_TMS;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemOpen_TMS;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSave_TMS;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemHelp_TMS;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemGuide_TMS;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAbout_TMS;
        private System.Windows.Forms.ToolStrip toolStripActions_TMS;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpen_TMS;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave_TMS;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1_TMS;
        private System.Windows.Forms.ToolStripButton toolStripButtonAdd_TMS;
        private System.Windows.Forms.ToolStripButton toolStripButtonDelete_TMS;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2_TMS;
        private System.Windows.Forms.Panel panelControls_TMS;
        private System.Windows.Forms.Label labelSearch_TMS;
        private System.Windows.Forms.TextBox textBoxSearch_TMS;
        private System.Windows.Forms.Button buttonSearch_TMS;
        private System.Windows.Forms.Label labelFilterMin_TMS;
        private System.Windows.Forms.TextBox textBoxFilterMin_TMS;
        private System.Windows.Forms.Label labelFilterMax_TMS;
        private System.Windows.Forms.TextBox textBoxFilterMax_TMS;
        private System.Windows.Forms.Button buttonFilter_TMS;
        private System.Windows.Forms.Button buttonReset_TMS;
        private System.Windows.Forms.SplitContainer splitContainerMain_TMS;
        private System.Windows.Forms.DataGridView dataGridViewOrders_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnOrderId_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnClientFio_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnAccount_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnAddress_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPhone_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnProduct_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnPrice_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnQuantity_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTotalCost_TMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDate_TMS;
        private System.Windows.Forms.GroupBox groupBoxStats_TMS;
        private System.Windows.Forms.Label labelStatsCount_TMS;
        private System.Windows.Forms.Label labelStatsSum_TMS;
        private System.Windows.Forms.Label labelStatsAvg_TMS;
        private System.Windows.Forms.Label labelStatsMin_TMS;
        private System.Windows.Forms.Label labelStatsMax_TMS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOrders_TMS;
        private System.Windows.Forms.OpenFileDialog openFileDialogCsv_TMS;
        private System.Windows.Forms.SaveFileDialog saveFileDialogCsv_TMS;
        private System.Windows.Forms.ToolTip toolTipMain_TMS;
    }
}