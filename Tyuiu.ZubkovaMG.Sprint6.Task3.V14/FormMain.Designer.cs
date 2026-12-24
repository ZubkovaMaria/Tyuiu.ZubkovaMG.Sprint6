namespace Tyuiu.ZubkovaMG.Sprint6.Task3.V14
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
            groupBoxMatrix_ZMG = new System.Windows.Forms.GroupBox();
            dataGridViewMatrix_ZMG = new System.Windows.Forms.DataGridView();
            groupBoxResult_ZMG = new System.Windows.Forms.GroupBox();
            dataGridViewResult_ZMG = new System.Windows.Forms.DataGridView();
            buttonDone_ZMG = new System.Windows.Forms.Button();
            buttonHelp_ZMG = new System.Windows.Forms.Button();
            groupBoxCondition_ZMG.SuspendLayout();
            groupBoxMatrix_ZMG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewMatrix_ZMG)).BeginInit();
            groupBoxResult_ZMG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewResult_ZMG)).BeginInit();
            SuspendLayout();

            // 
            // groupBoxCondition_ZMG
            // 
            groupBoxCondition_ZMG.Controls.Add(textBoxCondition_ZMG);
            groupBoxCondition_ZMG.Location = new System.Drawing.Point(12, 12);
            groupBoxCondition_ZMG.Name = "groupBoxCondition_ZMG";
            groupBoxCondition_ZMG.Size = new System.Drawing.Size(616, 85);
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
            textBoxCondition_ZMG.Size = new System.Drawing.Size(596, 52);
            textBoxCondition_ZMG.TabIndex = 0;
            textBoxCondition_ZMG.Text = "Дан массив 5 на 5 элементов. Заменить четные значения во второй строке на 0. Результат вывести в DataGridView.";

            // 
            // groupBoxMatrix_ZMG
            // 
            groupBoxMatrix_ZMG.Controls.Add(dataGridViewMatrix_ZMG);
            groupBoxMatrix_ZMG.Location = new System.Drawing.Point(12, 105);
            groupBoxMatrix_ZMG.Name = "groupBoxMatrix_ZMG";
            groupBoxMatrix_ZMG.Size = new System.Drawing.Size(300, 195);
            groupBoxMatrix_ZMG.TabIndex = 1;
            groupBoxMatrix_ZMG.TabStop = false;
            groupBoxMatrix_ZMG.Text = "Исходные данные";

            // 
            // dataGridViewMatrix_ZMG
            // 
            dataGridViewMatrix_ZMG.AllowUserToAddRows = false;
            dataGridViewMatrix_ZMG.AllowUserToDeleteRows = false;
            dataGridViewMatrix_ZMG.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatrix_ZMG.ColumnHeadersVisible = false;
            dataGridViewMatrix_ZMG.Location = new System.Drawing.Point(10, 22);
            dataGridViewMatrix_ZMG.Name = "dataGridViewMatrix_ZMG";
            dataGridViewMatrix_ZMG.ReadOnly = true;
            dataGridViewMatrix_ZMG.RowHeadersVisible = false;
            dataGridViewMatrix_ZMG.RowTemplate.Height = 28;
            dataGridViewMatrix_ZMG.Size = new System.Drawing.Size(280, 160);
            dataGridViewMatrix_ZMG.TabIndex = 0;

            // 
            // groupBoxResult_ZMG
            // 
            groupBoxResult_ZMG.Controls.Add(dataGridViewResult_ZMG);
            groupBoxResult_ZMG.Location = new System.Drawing.Point(328, 105);
            groupBoxResult_ZMG.Name = "groupBoxResult_ZMG";
            groupBoxResult_ZMG.Size = new System.Drawing.Size(300, 195);
            groupBoxResult_ZMG.TabIndex = 2;
            groupBoxResult_ZMG.TabStop = false;
            groupBoxResult_ZMG.Text = "Результат";

            // 
            // dataGridViewResult_ZMG
            // 
            dataGridViewResult_ZMG.AllowUserToAddRows = false;
            dataGridViewResult_ZMG.AllowUserToDeleteRows = false;
            dataGridViewResult_ZMG.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_ZMG.ColumnHeadersVisible = false;
            dataGridViewResult_ZMG.Location = new System.Drawing.Point(10, 22);
            dataGridViewResult_ZMG.Name = "dataGridViewResult_ZMG";
            dataGridViewResult_ZMG.ReadOnly = true;
            dataGridViewResult_ZMG.RowHeadersVisible = false;
            dataGridViewResult_ZMG.RowTemplate.Height = 28;
            dataGridViewResult_ZMG.Size = new System.Drawing.Size(280, 160);
            dataGridViewResult_ZMG.TabIndex = 0;

            // 
            // buttonDone_ZMG
            // 
            buttonDone_ZMG.Location = new System.Drawing.Point(12, 315);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new System.Drawing.Size(160, 45);
            buttonDone_ZMG.TabIndex = 3;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = true;
            buttonDone_ZMG.Click += new System.EventHandler(buttonDone_ZMG_Click);

            // 
            // buttonHelp_ZMG
            // 
            buttonHelp_ZMG.Location = new System.Drawing.Point(185, 315);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new System.Drawing.Size(60, 45);
            buttonHelp_ZMG.TabIndex = 4;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = true;
            buttonHelp_ZMG.Click += new System.EventHandler(buttonHelp_ZMG_Click);

            // 
            // FormMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 380);
            Controls.Add(buttonHelp_ZMG);
            Controls.Add(buttonDone_ZMG);
            Controls.Add(groupBoxResult_ZMG);
            Controls.Add(groupBoxMatrix_ZMG);
            Controls.Add(groupBoxCondition_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 14 | Зубкова М. Г.";
            Load += new System.EventHandler(FormMain_Load);
            groupBoxCondition_ZMG.ResumeLayout(false);
            groupBoxCondition_ZMG.PerformLayout();
            groupBoxMatrix_ZMG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dataGridViewMatrix_ZMG)).EndInit();
            groupBoxResult_ZMG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dataGridViewResult_ZMG)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_ZMG;
        private System.Windows.Forms.TextBox textBoxCondition_ZMG;
        private System.Windows.Forms.GroupBox groupBoxMatrix_ZMG;
        private System.Windows.Forms.DataGridView dataGridViewMatrix_ZMG;
        private System.Windows.Forms.GroupBox groupBoxResult_ZMG;
        private System.Windows.Forms.DataGridView dataGridViewResult_ZMG;
        private System.Windows.Forms.Button buttonDone_ZMG;
        private System.Windows.Forms.Button buttonHelp_ZMG;
    }
}