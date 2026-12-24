namespace Tyuiu.ZubkovaMG.Sprint6.Task2.V21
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
            groupBoxCondition_ZMG = new System.Windows.Forms.GroupBox();
            textBoxCondition_ZMG = new System.Windows.Forms.TextBox();
            groupBoxInput_ZMG = new System.Windows.Forms.GroupBox();
            buttonHelp_ZMG = new System.Windows.Forms.Button();
            buttonDone_ZMG = new System.Windows.Forms.Button();
            textBoxStopStep_ZMG = new System.Windows.Forms.TextBox();
            labelStopStep_ZMG = new System.Windows.Forms.Label();
            textBoxStartStep_ZMG = new System.Windows.Forms.TextBox();
            labelStartStep_ZMG = new System.Windows.Forms.Label();
            groupBoxResult_ZMG = new System.Windows.Forms.GroupBox();
            dataGridViewFunction_ZMG = new System.Windows.Forms.DataGridView();
            ColumnX_ZMG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColumnFX_ZMG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            groupBoxCondition_ZMG.SuspendLayout();
            groupBoxInput_ZMG.SuspendLayout();
            groupBoxResult_ZMG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewFunction_ZMG)).BeginInit();
            SuspendLayout();

            // 
            // groupBoxCondition_ZMG
            // 
            groupBoxCondition_ZMG.Controls.Add(textBoxCondition_ZMG);
            groupBoxCondition_ZMG.Location = new System.Drawing.Point(12, 12);
            groupBoxCondition_ZMG.Name = "groupBoxCondition_ZMG";
            groupBoxCondition_ZMG.Size = new System.Drawing.Size(576, 105);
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
            textBoxCondition_ZMG.Size = new System.Drawing.Size(556, 73);
            textBoxCondition_ZMG.TabIndex = 0;
            textBoxCondition_ZMG.Text = "Написать программу, которая выводит таблицу значений функции F(x) = cos(x) + cos(x) / (x + 2) - 3x на заданном диапазоне [-5; 5] с шагом 1. Произвести проверку деления на ноль. При делении на ноль вернуть значение 0. Значения занести в DataGridView и округлить до двух знаков после запятой.";

            // 
            // groupBoxInput_ZMG
            // 
            groupBoxInput_ZMG.Controls.Add(buttonHelp_ZMG);
            groupBoxInput_ZMG.Controls.Add(buttonDone_ZMG);
            groupBoxInput_ZMG.Controls.Add(textBoxStopStep_ZMG);
            groupBoxInput_ZMG.Controls.Add(labelStopStep_ZMG);
            groupBoxInput_ZMG.Controls.Add(textBoxStartStep_ZMG);
            groupBoxInput_ZMG.Controls.Add(labelStartStep_ZMG);
            groupBoxInput_ZMG.Location = new System.Drawing.Point(12, 125);
            groupBoxInput_ZMG.Name = "groupBoxInput_ZMG";
            groupBoxInput_ZMG.Size = new System.Drawing.Size(240, 283);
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
            textBoxStartStep_ZMG.Location = new System.Drawing.Point(15, 50);
            textBoxStartStep_ZMG.Name = "textBoxStartStep_ZMG";
            textBoxStartStep_ZMG.Size = new System.Drawing.Size(208, 23);
            textBoxStartStep_ZMG.TabIndex = 1;
            textBoxStartStep_ZMG.Text = "-5";

            // 
            // labelStopStep_ZMG
            // 
            labelStopStep_ZMG.AutoSize = true;
            labelStopStep_ZMG.Location = new System.Drawing.Point(15, 92);
            labelStopStep_ZMG.Name = "labelStopStep_ZMG";
            labelStopStep_ZMG.Size = new System.Drawing.Size(79, 15);
            labelStopStep_ZMG.TabIndex = 2;
            labelStopStep_ZMG.Text = "Конец шага:";

            // 
            // textBoxStopStep_ZMG
            // 
            textBoxStopStep_ZMG.Location = new System.Drawing.Point(15, 114);
            textBoxStopStep_ZMG.Name = "textBoxStopStep_ZMG";
            textBoxStopStep_ZMG.Size = new System.Drawing.Size(208, 23);
            textBoxStopStep_ZMG.TabIndex = 3;
            textBoxStopStep_ZMG.Text = "5";

            // 
            // buttonDone_ZMG
            // 
            buttonDone_ZMG.Location = new System.Drawing.Point(15, 165);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new System.Drawing.Size(208, 50);
            buttonDone_ZMG.TabIndex = 4;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = true;
            buttonDone_ZMG.Click += new System.EventHandler(buttonDone_ZMG_Click);

            // 
            // buttonHelp_ZMG
            // 
            buttonHelp_ZMG.Location = new System.Drawing.Point(15, 228);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new System.Drawing.Size(208, 35);
            buttonHelp_ZMG.TabIndex = 5;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = true;
            buttonHelp_ZMG.Click += new System.EventHandler(buttonHelp_ZMG_Click);

            // 
            // groupBoxResult_ZMG
            // 
            groupBoxResult_ZMG.Controls.Add(dataGridViewFunction_ZMG);
            groupBoxResult_ZMG.Location = new System.Drawing.Point(264, 125);
            groupBoxResult_ZMG.Name = "groupBoxResult_ZMG";
            groupBoxResult_ZMG.Size = new System.Drawing.Size(324, 283);
            groupBoxResult_ZMG.TabIndex = 2;
            groupBoxResult_ZMG.TabStop = false;
            groupBoxResult_ZMG.Text = "Результат";

            // 
            // dataGridViewFunction_ZMG
            // 
            dataGridViewFunction_ZMG.AllowUserToAddRows = false;
            dataGridViewFunction_ZMG.AllowUserToDeleteRows = false;
            dataGridViewFunction_ZMG.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunction_ZMG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_ZMG.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { ColumnX_ZMG, ColumnFX_ZMG });
            dataGridViewFunction_ZMG.Location = new System.Drawing.Point(10, 22);
            dataGridViewFunction_ZMG.Name = "dataGridViewFunction_ZMG";
            dataGridViewFunction_ZMG.ReadOnly = true;
            dataGridViewFunction_ZMG.RowHeadersVisible = false;
            dataGridViewFunction_ZMG.Size = new System.Drawing.Size(304, 249);
            dataGridViewFunction_ZMG.TabIndex = 0;

            // 
            // ColumnX_ZMG
            // 
            ColumnX_ZMG.HeaderText = "X";
            ColumnX_ZMG.Name = "ColumnX_ZMG";
            ColumnX_ZMG.ReadOnly = true;

            // 
            // ColumnFX_ZMG
            // 
            ColumnFX_ZMG.HeaderText = "F(x)";
            ColumnFX_ZMG.Name = "ColumnFX_ZMG";
            ColumnFX_ZMG.ReadOnly = true;

            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(600, 420);
            Controls.Add(groupBoxResult_ZMG);
            Controls.Add(groupBoxInput_ZMG);
            Controls.Add(groupBoxCondition_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 21 | Зубкова М. Г.";
            groupBoxCondition_ZMG.ResumeLayout(false);
            groupBoxCondition_ZMG.PerformLayout();
            groupBoxInput_ZMG.ResumeLayout(false);
            groupBoxInput_ZMG.PerformLayout();
            groupBoxResult_ZMG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dataGridViewFunction_ZMG)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_ZMG;
        private System.Windows.Forms.TextBox textBoxCondition_ZMG;
        private System.Windows.Forms.GroupBox groupBoxInput_ZMG;
        private System.Windows.Forms.Button buttonHelp_ZMG;
        private System.Windows.Forms.Button buttonDone_ZMG;
        private System.Windows.Forms.TextBox textBoxStopStep_ZMG;
        private System.Windows.Forms.Label labelStopStep_ZMG;
        private System.Windows.Forms.TextBox textBoxStartStep_ZMG;
        private System.Windows.Forms.Label labelStartStep_ZMG;
        private System.Windows.Forms.GroupBox groupBoxResult_ZMG;
        private System.Windows.Forms.DataGridView dataGridViewFunction_ZMG;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnX_ZMG;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnFX_ZMG;
    }
}
