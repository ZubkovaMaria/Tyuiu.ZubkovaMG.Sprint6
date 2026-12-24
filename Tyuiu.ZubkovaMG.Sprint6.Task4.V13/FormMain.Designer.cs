namespace Tyuiu.ZubkovaMG.Sprint6.Task4.V13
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
            groupBoxInput_ZMG = new System.Windows.Forms.GroupBox();
            labelStartStep_ZMG = new System.Windows.Forms.Label();
            textBoxStartStep_ZMG = new System.Windows.Forms.TextBox();
            labelStopStep_ZMG = new System.Windows.Forms.Label();
            textBoxStopStep_ZMG = new System.Windows.Forms.TextBox();
            buttonDone_ZMG = new System.Windows.Forms.Button();
            buttonSave_ZMG = new System.Windows.Forms.Button();
            buttonHelp_ZMG = new System.Windows.Forms.Button();
            groupBoxResult_ZMG = new System.Windows.Forms.GroupBox();
            textBoxResult_ZMG = new System.Windows.Forms.TextBox();
            groupBoxChart_ZMG = new System.Windows.Forms.GroupBox();
            chartFunction_ZMG = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_ZMG.SuspendLayout();
            groupBoxInput_ZMG.SuspendLayout();
            groupBoxResult_ZMG.SuspendLayout();
            groupBoxChart_ZMG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(chartFunction_ZMG)).BeginInit();
            SuspendLayout();

            // 
            // groupBoxCondition_ZMG
            // 
            groupBoxCondition_ZMG.Controls.Add(textBoxCondition_ZMG);
            groupBoxCondition_ZMG.Location = new System.Drawing.Point(12, 12);
            groupBoxCondition_ZMG.Name = "groupBoxCondition_ZMG";
            groupBoxCondition_ZMG.Size = new System.Drawing.Size(776, 95);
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
            textBoxCondition_ZMG.Size = new System.Drawing.Size(756, 63);
            textBoxCondition_ZMG.TabIndex = 0;
            textBoxCondition_ZMG.Text = "Написать программу, которая выводит таблицу значений функции F(x) = 3x + 2 - (2x - x) / (cos(x) + 1) на заданном диапазоне [-5; 5] с шагом 1. Произвести проверку деления на ноль (вернуть 0). Округлить до двух знаков после запятой. Результат вывести в TextBox, построить график функции и сохранить в файл OutPutFileTask4V13.txt.";

            // 
            // groupBoxInput_ZMG
            // 
            groupBoxInput_ZMG.Controls.Add(buttonHelp_ZMG);
            groupBoxInput_ZMG.Controls.Add(buttonSave_ZMG);
            groupBoxInput_ZMG.Controls.Add(buttonDone_ZMG);
            groupBoxInput_ZMG.Controls.Add(textBoxStopStep_ZMG);
            groupBoxInput_ZMG.Controls.Add(labelStopStep_ZMG);
            groupBoxInput_ZMG.Controls.Add(textBoxStartStep_ZMG);
            groupBoxInput_ZMG.Controls.Add(labelStartStep_ZMG);
            groupBoxInput_ZMG.Location = new System.Drawing.Point(12, 115);
            groupBoxInput_ZMG.Name = "groupBoxInput_ZMG";
            groupBoxInput_ZMG.Size = new System.Drawing.Size(210, 343);
            groupBoxInput_ZMG.TabIndex = 1;
            groupBoxInput_ZMG.TabStop = false;
            groupBoxInput_ZMG.Text = "Ввод данных";

            // 
            // labelStartStep_ZMG
            // 
            labelStartStep_ZMG.AutoSize = true;
            labelStartStep_ZMG.Location = new System.Drawing.Point(15, 28);
            labelStartStep_ZMG.Name = "labelStartStep_ZMG";
            labelStartStep_ZMG.Size = new System.Drawing.Size(87, 15);
            labelStartStep_ZMG.TabIndex = 0;
            labelStartStep_ZMG.Text = "Начало шага:";

            // 
            // textBoxStartStep_ZMG
            // 
            textBoxStartStep_ZMG.Location = new System.Drawing.Point(15, 48);
            textBoxStartStep_ZMG.Name = "textBoxStartStep_ZMG";
            textBoxStartStep_ZMG.Size = new System.Drawing.Size(180, 23);
            textBoxStartStep_ZMG.TabIndex = 1;
            textBoxStartStep_ZMG.Text = "-5";

            // 
            // labelStopStep_ZMG
            // 
            labelStopStep_ZMG.AutoSize = true;
            labelStopStep_ZMG.Location = new System.Drawing.Point(15, 85);
            labelStopStep_ZMG.Name = "labelStopStep_ZMG";
            labelStopStep_ZMG.Size = new System.Drawing.Size(79, 15);
            labelStopStep_ZMG.TabIndex = 2;
            labelStopStep_ZMG.Text = "Конец шага:";

            // 
            // textBoxStopStep_ZMG
            // 
            textBoxStopStep_ZMG.Location = new System.Drawing.Point(15, 105);
            textBoxStopStep_ZMG.Name = "textBoxStopStep_ZMG";
            textBoxStopStep_ZMG.Size = new System.Drawing.Size(180, 23);
            textBoxStopStep_ZMG.TabIndex = 3;
            textBoxStopStep_ZMG.Text = "5";

            // 
            // buttonDone_ZMG
            // 
            buttonDone_ZMG.Location = new System.Drawing.Point(15, 155);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new System.Drawing.Size(180, 48);
            buttonDone_ZMG.TabIndex = 4;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = true;
            buttonDone_ZMG.Click += new System.EventHandler(buttonDone_ZMG_Click);

            // 
            // buttonSave_ZMG
            // 
            buttonSave_ZMG.Location = new System.Drawing.Point(15, 215);
            buttonSave_ZMG.Name = "buttonSave_ZMG";
            buttonSave_ZMG.Size = new System.Drawing.Size(180, 48);
            buttonSave_ZMG.TabIndex = 5;
            buttonSave_ZMG.Text = "Сохранить";
            buttonSave_ZMG.UseVisualStyleBackColor = true;
            buttonSave_ZMG.Click += new System.EventHandler(buttonSave_ZMG_Click);

            // 
            // buttonHelp_ZMG
            // 
            buttonHelp_ZMG.Location = new System.Drawing.Point(15, 275);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new System.Drawing.Size(180, 40);
            buttonHelp_ZMG.TabIndex = 6;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = true;
            buttonHelp_ZMG.Click += new System.EventHandler(buttonHelp_ZMG_Click);

            // 
            // groupBoxResult_ZMG
            // 
            groupBoxResult_ZMG.Controls.Add(textBoxResult_ZMG);
            groupBoxResult_ZMG.Location = new System.Drawing.Point(232, 115);
            groupBoxResult_ZMG.Name = "groupBoxResult_ZMG";
            groupBoxResult_ZMG.Size = new System.Drawing.Size(170, 343);
            groupBoxResult_ZMG.TabIndex = 2;
            groupBoxResult_ZMG.TabStop = false;
            groupBoxResult_ZMG.Text = "Вывод данных";

            // 
            // textBoxResult_ZMG
            // 
            textBoxResult_ZMG.Location = new System.Drawing.Point(10, 22);
            textBoxResult_ZMG.Multiline = true;
            textBoxResult_ZMG.Name = "textBoxResult_ZMG";
            textBoxResult_ZMG.ReadOnly = true;
            textBoxResult_ZMG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxResult_ZMG.Size = new System.Drawing.Size(150, 310);
            textBoxResult_ZMG.TabIndex = 0;

            // 
            // groupBoxChart_ZMG
            // 
            groupBoxChart_ZMG.Controls.Add(chartFunction_ZMG);
            groupBoxChart_ZMG.Location = new System.Drawing.Point(412, 115);
            groupBoxChart_ZMG.Name = "groupBoxChart_ZMG";
            groupBoxChart_ZMG.Size = new System.Drawing.Size(376, 343);
            groupBoxChart_ZMG.TabIndex = 3;
            groupBoxChart_ZMG.TabStop = false;
            groupBoxChart_ZMG.Text = "График функции";

            // 
            // chartFunction_ZMG
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_ZMG.ChartAreas.Add(chartArea1);
            chartFunction_ZMG.Location = new System.Drawing.Point(10, 22);
            chartFunction_ZMG.Name = "chartFunction_ZMG";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            chartFunction_ZMG.Series.Add(series1);
            chartFunction_ZMG.Size = new System.Drawing.Size(356, 310);
            chartFunction_ZMG.TabIndex = 0;
            chartFunction_ZMG.Text = "chartFunction_ZMG";

            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 470);
            Controls.Add(groupBoxChart_ZMG);
            Controls.Add(groupBoxResult_ZMG);
            Controls.Add(groupBoxInput_ZMG);
            Controls.Add(groupBoxCondition_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 13 | Зубкова М. Г.";
            groupBoxCondition_ZMG.ResumeLayout(false);
            groupBoxCondition_ZMG.PerformLayout();
            groupBoxInput_ZMG.ResumeLayout(false);
            groupBoxInput_ZMG.PerformLayout();
            groupBoxResult_ZMG.ResumeLayout(false);
            groupBoxResult_ZMG.PerformLayout();
            groupBoxChart_ZMG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(chartFunction_ZMG)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_ZMG;
        private System.Windows.Forms.TextBox textBoxCondition_ZMG;
        private System.Windows.Forms.GroupBox groupBoxInput_ZMG;
        private System.Windows.Forms.Label labelStartStep_ZMG;
        private System.Windows.Forms.TextBox textBoxStartStep_ZMG;
        private System.Windows.Forms.Label labelStopStep_ZMG;
        private System.Windows.Forms.TextBox textBoxStopStep_ZMG;
        private System.Windows.Forms.Button buttonDone_ZMG;
        private System.Windows.Forms.Button buttonSave_ZMG;
        private System.Windows.Forms.Button buttonHelp_ZMG;
        private System.Windows.Forms.GroupBox groupBoxResult_ZMG;
        private System.Windows.Forms.TextBox textBoxResult_ZMG;
        private System.Windows.Forms.GroupBox groupBoxChart_ZMG;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_ZMG;
    }
}