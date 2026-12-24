namespace Tyuiu.ZubkovaMG.Sprint6.Task1.V3
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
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
            textBoxResult_ZMG = new System.Windows.Forms.TextBox();
            groupBoxCondition_ZMG.SuspendLayout();
            groupBoxInput_ZMG.SuspendLayout();
            groupBoxResult_ZMG.SuspendLayout();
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
            textBoxCondition_ZMG.Text = "Написать программу, которая выводит таблицу значений функции F(x) = 5 - 3x + (1 + sin(x)) / (2x - 0.5) на заданном диапазоне [-5; 5] с шагом 1. Произвести проверку деления на ноль. При делении на ноль вернуть значение 0. Значения округлить до двух знаков после запятой.";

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
            buttonDone_ZMG.BackColor = System.Drawing.Color.LightGreen;
            buttonDone_ZMG.Location = new System.Drawing.Point(15, 165);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new System.Drawing.Size(208, 50);
            buttonDone_ZMG.TabIndex = 4;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = false;
            buttonDone_ZMG.Click += buttonDone_ZMG_Click;

            // 
            // buttonHelp_ZMG
            // 
            buttonHelp_ZMG.BackColor = System.Drawing.Color.LightBlue;
            buttonHelp_ZMG.Location = new System.Drawing.Point(15, 228);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new System.Drawing.Size(208, 35);
            buttonHelp_ZMG.TabIndex = 5;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = false;
            buttonHelp_ZMG.Click += buttonHelp_ZMG_Click;

            // 
            // groupBoxResult_ZMG
            // 
            groupBoxResult_ZMG.Controls.Add(textBoxResult_ZMG);
            groupBoxResult_ZMG.Location = new System.Drawing.Point(264, 125);
            groupBoxResult_ZMG.Name = "groupBoxResult_ZMG";
            groupBoxResult_ZMG.Size = new System.Drawing.Size(324, 283);
            groupBoxResult_ZMG.TabIndex = 2;
            groupBoxResult_ZMG.TabStop = false;
            groupBoxResult_ZMG.Text = "Результат";

            // 
            // textBoxResult_ZMG
            // 
            textBoxResult_ZMG.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            textBoxResult_ZMG.Location = new System.Drawing.Point(10, 22);
            textBoxResult_ZMG.Multiline = true;
            textBoxResult_ZMG.Name = "textBoxResult_ZMG";
            textBoxResult_ZMG.ReadOnly = true;
            textBoxResult_ZMG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxResult_ZMG.Size = new System.Drawing.Size(304, 249);
            textBoxResult_ZMG.TabIndex = 0;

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
            Text = "Спринт 6 | Таск 1 | Вариант 3 | Зубкова М. Г.";
            groupBoxCondition_ZMG.ResumeLayout(false);
            groupBoxCondition_ZMG.PerformLayout();
            groupBoxInput_ZMG.ResumeLayout(false);
            groupBoxInput_ZMG.PerformLayout();
            groupBoxResult_ZMG.ResumeLayout(false);
            groupBoxResult_ZMG.PerformLayout();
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
        private System.Windows.Forms.TextBox textBoxResult_ZMG;
    }
}