namespace Tyuiu.ZubkovaMG.Sprint6.Task5.V28
{
    partial class FormMain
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition_ZMG = new System.Windows.Forms.GroupBox();
            textBoxCondition_ZMG = new System.Windows.Forms.TextBox();
            groupBoxButtons_ZMG = new System.Windows.Forms.GroupBox();
            buttonDone_ZMG = new System.Windows.Forms.Button();
            buttonOpenFile_ZMG = new System.Windows.Forms.Button();
            buttonHelp_ZMG = new System.Windows.Forms.Button();
            groupBoxResult_ZMG = new System.Windows.Forms.GroupBox();
            dataGridViewNums_ZMG = new System.Windows.Forms.DataGridView();
            ColumnIndex_ZMG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColumnValue_ZMG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            groupBoxChart_ZMG = new System.Windows.Forms.GroupBox();
            chartDiag_ZMG = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_ZMG.SuspendLayout();
            groupBoxButtons_ZMG.SuspendLayout();
            groupBoxResult_ZMG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewNums_ZMG)).BeginInit();
            groupBoxChart_ZMG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(chartDiag_ZMG)).BeginInit();
            SuspendLayout();

            // 
            // groupBoxCondition_ZMG
            // 
            groupBoxCondition_ZMG.Controls.Add(textBoxCondition_ZMG);
            groupBoxCondition_ZMG.Location = new System.Drawing.Point(12, 12);
            groupBoxCondition_ZMG.Name = "groupBoxCondition_ZMG";
            groupBoxCondition_ZMG.Size = new System.Drawing.Size(776, 90);
            groupBoxCondition_ZMG.TabIndex = 0;
            groupBoxCondition_ZMG.TabStop = false;
            groupBoxCondition_ZMG.Text = "Условие";

            // 
            // textBoxCondition_ZMG
            // 
            textBoxCondition_ZMG.Location = new System.Drawing.Point(10, 22);
            textBoxCondition_ZMG.Multiline = true;
            textBoxCondition_ZMG.Name = "textBoxCondition_ZMG";
            textBoxCondition_ZMG.ReadOnly = true;
            textBoxCondition_ZMG.Size = new System.Drawing.Size(756, 58);
            textBoxCondition_ZMG.TabIndex = 0;
            textBoxCondition_ZMG.Text = "Прочитать данные из файла InPutFileTask5V28.txt. Вывести в dataGridView. Вывести все числа, меньше 10. Построить диаграмму по этим значениям. У вещественных значений округлить до трёх знаков после запятой.";

            // 
            // groupBoxButtons_ZMG
            // 
            groupBoxButtons_ZMG.Controls.Add(buttonHelp_ZMG);
            groupBoxButtons_ZMG.Controls.Add(buttonOpenFile_ZMG);
            groupBoxButtons_ZMG.Controls.Add(buttonDone_ZMG);
            groupBoxButtons_ZMG.Location = new System.Drawing.Point(12, 110);
            groupBoxButtons_ZMG.Name = "groupBoxButtons_ZMG";
            groupBoxButtons_ZMG.Size = new System.Drawing.Size(776, 65);
            groupBoxButtons_ZMG.TabIndex = 1;
            groupBoxButtons_ZMG.TabStop = false;
            groupBoxButtons_ZMG.Text = "Управление";

            // 
            // buttonDone_ZMG
            // 
            buttonDone_ZMG.Location = new System.Drawing.Point(12, 20);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new System.Drawing.Size(180, 35);
            buttonDone_ZMG.TabIndex = 0;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = true;
            buttonDone_ZMG.Click += new System.EventHandler(buttonDone_ZMG_Click);

            // 
            // buttonOpenFile_ZMG
            // 
            buttonOpenFile_ZMG.Location = new System.Drawing.Point(205, 20);
            buttonOpenFile_ZMG.Name = "buttonOpenFile_ZMG";
            buttonOpenFile_ZMG.Size = new System.Drawing.Size(180, 35);
            buttonOpenFile_ZMG.TabIndex = 1;
            buttonOpenFile_ZMG.Text = "Открыть файл";
            buttonOpenFile_ZMG.UseVisualStyleBackColor = true;
            buttonOpenFile_ZMG.Click += new System.EventHandler(buttonOpenFile_ZMG_Click);

            // 
            // buttonHelp_ZMG
            // 
            buttonHelp_ZMG.Location = new System.Drawing.Point(694, 20);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new System.Drawing.Size(70, 35);
            buttonHelp_ZMG.TabIndex = 2;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = true;
            buttonHelp_ZMG.Click += new System.EventHandler(buttonHelp_ZMG_Click);

            // 
            // groupBoxResult_ZMG
            // 
            groupBoxResult_ZMG.Controls.Add(dataGridViewNums_ZMG);
            groupBoxResult_ZMG.Location = new System.Drawing.Point(12, 183);
            groupBoxResult_ZMG.Name = "groupBoxResult_ZMG";
            groupBoxResult_ZMG.Size = new System.Drawing.Size(260, 295);
            groupBoxResult_ZMG.TabIndex = 2;
            groupBoxResult_ZMG.TabStop = false;
            groupBoxResult_ZMG.Text = "Вывод данных";

            // 
            // dataGridViewNums_ZMG
            // 
            dataGridViewNums_ZMG.AllowUserToAddRows = false;
            dataGridViewNums_ZMG.AllowUserToDeleteRows = false;
            dataGridViewNums_ZMG.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNums_ZMG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_ZMG.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { ColumnIndex_ZMG, ColumnValue_ZMG });
            dataGridViewNums_ZMG.Location = new System.Drawing.Point(10, 22);
            dataGridViewNums_ZMG.Name = "dataGridViewNums_ZMG";
            dataGridViewNums_ZMG.ReadOnly = true;
            dataGridViewNums_ZMG.RowHeadersVisible = false;
            dataGridViewNums_ZMG.Size = new System.Drawing.Size(240, 260);
            dataGridViewNums_ZMG.TabIndex = 0;

            // 
            // ColumnIndex_ZMG
            // 
            ColumnIndex_ZMG.HeaderText = "№";
            ColumnIndex_ZMG.Name = "ColumnIndex_ZMG";
            ColumnIndex_ZMG.ReadOnly = true;

            // 
            // ColumnValue_ZMG
            // 
            ColumnValue_ZMG.HeaderText = "Значение";
            ColumnValue_ZMG.Name = "ColumnValue_ZMG";
            ColumnValue_ZMG.ReadOnly = true;

            // 
            // groupBoxChart_ZMG
            // 
            groupBoxChart_ZMG.Controls.Add(chartDiag_ZMG);
            groupBoxChart_ZMG.Location = new System.Drawing.Point(282, 183);
            groupBoxChart_ZMG.Name = "groupBoxChart_ZMG";
            groupBoxChart_ZMG.Size = new System.Drawing.Size(506, 295);
            groupBoxChart_ZMG.TabIndex = 3;
            groupBoxChart_ZMG.TabStop = false;
            groupBoxChart_ZMG.Text = "Диаграмма";

            // 
            // chartDiag_ZMG
            // 
            chartArea1.Name = "ChartArea1";
            chartDiag_ZMG.ChartAreas.Add(chartArea1);
            chartDiag_ZMG.Location = new System.Drawing.Point(10, 22);
            chartDiag_ZMG.Name = "chartDiag_ZMG";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Name = "Series1";
            chartDiag_ZMG.Series.Add(series1);
            chartDiag_ZMG.Size = new System.Drawing.Size(486, 260);
            chartDiag_ZMG.TabIndex = 0;
            chartDiag_ZMG.Text = "chartDiag_ZMG";

            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 490);
            Controls.Add(groupBoxChart_ZMG);
            Controls.Add(groupBoxResult_ZMG);
            Controls.Add(groupBoxButtons_ZMG);
            Controls.Add(groupBoxCondition_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 28 | Зубкова М. Г.";
            groupBoxCondition_ZMG.ResumeLayout(false);
            groupBoxCondition_ZMG.PerformLayout();
            groupBoxButtons_ZMG.ResumeLayout(false);
            groupBoxResult_ZMG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dataGridViewNums_ZMG)).EndInit();
            groupBoxChart_ZMG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(chartDiag_ZMG)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_ZMG;
        private System.Windows.Forms.TextBox textBoxCondition_ZMG;
        private System.Windows.Forms.GroupBox groupBoxButtons_ZMG;
        private System.Windows.Forms.Button buttonDone_ZMG;
        private System.Windows.Forms.Button buttonOpenFile_ZMG;
        private System.Windows.Forms.Button buttonHelp_ZMG;
        private System.Windows.Forms.GroupBox groupBoxResult_ZMG;
        private System.Windows.Forms.DataGridView dataGridViewNums_ZMG;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnIndex_ZMG;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnValue_ZMG;
        private System.Windows.Forms.GroupBox groupBoxChart_ZMG;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_ZMG;
    }
}