namespace Tyuiu.ZubkovaMG.Sprint6.Task6.V12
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
            groupBoxButtons_ZMG = new System.Windows.Forms.GroupBox();
            buttonOpenFile_ZMG = new System.Windows.Forms.Button();
            buttonDone_ZMG = new System.Windows.Forms.Button();
            buttonHelp_ZMG = new System.Windows.Forms.Button();
            groupBoxIn_ZMG = new System.Windows.Forms.GroupBox();
            textBoxIn_ZMG = new System.Windows.Forms.TextBox();
            groupBoxOut_ZMG = new System.Windows.Forms.GroupBox();
            textBoxOut_ZMG = new System.Windows.Forms.TextBox();
            openFileDialogTask_ZMG = new System.Windows.Forms.OpenFileDialog();
            groupBoxCondition_ZMG.SuspendLayout();
            groupBoxButtons_ZMG.SuspendLayout();
            groupBoxIn_ZMG.SuspendLayout();
            groupBoxOut_ZMG.SuspendLayout();
            SuspendLayout();

            // 
            // groupBoxCondition_ZMG
            // 
            groupBoxCondition_ZMG.Controls.Add(textBoxCondition_ZMG);
            groupBoxCondition_ZMG.Location = new System.Drawing.Point(12, 12);
            groupBoxCondition_ZMG.Name = "groupBoxCondition_ZMG";
            groupBoxCondition_ZMG.Size = new System.Drawing.Size(756, 85);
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
            textBoxCondition_ZMG.Size = new System.Drawing.Size(736, 52);
            textBoxCondition_ZMG.TabIndex = 0;
            textBoxCondition_ZMG.Text = "Дан файл InPutFileTask6V12.txt, который может находиться в любом месте на диске. Загрузить файл в textBoxIn через openFileDialog. Вывести слова, в которых встречается w, в результирующую строку и вывести её в textBoxOut.";

            // 
            // groupBoxButtons_ZMG
            // 
            groupBoxButtons_ZMG.Controls.Add(buttonHelp_ZMG);
            groupBoxButtons_ZMG.Controls.Add(buttonDone_ZMG);
            groupBoxButtons_ZMG.Controls.Add(buttonOpenFile_ZMG);
            groupBoxButtons_ZMG.Location = new System.Drawing.Point(12, 105);
            groupBoxButtons_ZMG.Name = "groupBoxButtons_ZMG";
            groupBoxButtons_ZMG.Size = new System.Drawing.Size(756, 65);
            groupBoxButtons_ZMG.TabIndex = 1;
            groupBoxButtons_ZMG.TabStop = false;
            groupBoxButtons_ZMG.Text = "Управление";

            // 
            // buttonOpenFile_ZMG
            // 
            buttonOpenFile_ZMG.Location = new System.Drawing.Point(12, 20);
            buttonOpenFile_ZMG.Name = "buttonOpenFile_ZMG";
            buttonOpenFile_ZMG.Size = new System.Drawing.Size(180, 35);
            buttonOpenFile_ZMG.TabIndex = 0;
            buttonOpenFile_ZMG.Text = "Открыть файл";
            buttonOpenFile_ZMG.UseVisualStyleBackColor = true;
            buttonOpenFile_ZMG.Click += new System.EventHandler(buttonOpenFile_ZMG_Click);

            // 
            // buttonDone_ZMG
            // 
            buttonDone_ZMG.Enabled = false;
            buttonDone_ZMG.Location = new System.Drawing.Point(205, 20);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new System.Drawing.Size(180, 35);
            buttonDone_ZMG.TabIndex = 1;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = true;
            buttonDone_ZMG.Click += new System.EventHandler(buttonDone_ZMG_Click);

            // 
            // buttonHelp_ZMG
            // 
            buttonHelp_ZMG.Location = new System.Drawing.Point(674, 20);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new System.Drawing.Size(70, 35);
            buttonHelp_ZMG.TabIndex = 2;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = true;
            buttonHelp_ZMG.Click += new System.EventHandler(buttonHelp_ZMG_Click);

            // 
            // groupBoxIn_ZMG
            // 
            groupBoxIn_ZMG.Controls.Add(textBoxIn_ZMG);
            groupBoxIn_ZMG.Location = new System.Drawing.Point(12, 178);
            groupBoxIn_ZMG.Name = "groupBoxIn_ZMG";
            groupBoxIn_ZMG.Size = new System.Drawing.Size(372, 280);
            groupBoxIn_ZMG.TabIndex = 2;
            groupBoxIn_ZMG.TabStop = false;
            groupBoxIn_ZMG.Text = "Ввод данных";

            // 
            // textBoxIn_ZMG
            // 
            textBoxIn_ZMG.Location = new System.Drawing.Point(10, 22);
            textBoxIn_ZMG.Multiline = true;
            textBoxIn_ZMG.Name = "textBoxIn_ZMG";
            textBoxIn_ZMG.ReadOnly = true;
            textBoxIn_ZMG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxIn_ZMG.Size = new System.Drawing.Size(352, 246);
            textBoxIn_ZMG.TabIndex = 0;

            // 
            // groupBoxOut_ZMG
            // 
            groupBoxOut_ZMG.Controls.Add(textBoxOut_ZMG);
            groupBoxOut_ZMG.Location = new System.Drawing.Point(396, 178);
            groupBoxOut_ZMG.Name = "groupBoxOut_ZMG";
            groupBoxOut_ZMG.Size = new System.Drawing.Size(372, 280);
            groupBoxOut_ZMG.TabIndex = 3;
            groupBoxOut_ZMG.TabStop = false;
            groupBoxOut_ZMG.Text = "Вывод данных";

            // 
            // textBoxOut_ZMG
            // 
            textBoxOut_ZMG.Location = new System.Drawing.Point(10, 22);
            textBoxOut_ZMG.Multiline = true;
            textBoxOut_ZMG.Name = "textBoxOut_ZMG";
            textBoxOut_ZMG.ReadOnly = true;
            textBoxOut_ZMG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxOut_ZMG.Size = new System.Drawing.Size(352, 246);
            textBoxOut_ZMG.TabIndex = 0;

            // 
            // openFileDialogTask_ZMG
            // 
            openFileDialogTask_ZMG.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(780, 470);
            Controls.Add(groupBoxOut_ZMG);
            Controls.Add(groupBoxIn_ZMG);
            Controls.Add(groupBoxButtons_ZMG);
            Controls.Add(groupBoxCondition_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 12 | Зубкова М. Г.";
            groupBoxCondition_ZMG.ResumeLayout(false);
            groupBoxCondition_ZMG.PerformLayout();
            groupBoxButtons_ZMG.ResumeLayout(false);
            groupBoxIn_ZMG.ResumeLayout(false);
            groupBoxIn_ZMG.PerformLayout();
            groupBoxOut_ZMG.ResumeLayout(false);
            groupBoxOut_ZMG.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_ZMG;
        private System.Windows.Forms.TextBox textBoxCondition_ZMG;
        private System.Windows.Forms.GroupBox groupBoxButtons_ZMG;
        private System.Windows.Forms.Button buttonOpenFile_ZMG;
        private System.Windows.Forms.Button buttonDone_ZMG;
        private System.Windows.Forms.Button buttonHelp_ZMG;
        private System.Windows.Forms.GroupBox groupBoxIn_ZMG;
        private System.Windows.Forms.TextBox textBoxIn_ZMG;
        private System.Windows.Forms.GroupBox groupBoxOut_ZMG;
        private System.Windows.Forms.TextBox textBoxOut_ZMG;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_ZMG;
    }
}