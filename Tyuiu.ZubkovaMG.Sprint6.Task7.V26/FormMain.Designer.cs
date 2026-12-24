namespace Tyuiu.ZubkovaMG.Sprint6.Task7.V26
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
            components = new System.ComponentModel.Container();
            panelTop = new System.Windows.Forms.Panel();
            groupBoxTask = new System.Windows.Forms.GroupBox();
            textBoxTask = new System.Windows.Forms.TextBox();
            buttonOpenFile = new System.Windows.Forms.Button();
            buttonDone = new System.Windows.Forms.Button();
            buttonSaveFile = new System.Windows.Forms.Button();
            buttonHelp = new System.Windows.Forms.Button();
            panelCenter = new System.Windows.Forms.Panel();
            panelRight = new System.Windows.Forms.Panel();
            groupBoxOutMatrix = new System.Windows.Forms.GroupBox();
            dataGridViewOutMatrix = new System.Windows.Forms.DataGridView();
            panelLeft = new System.Windows.Forms.Panel();
            groupBoxInMatrix = new System.Windows.Forms.GroupBox();
            dataGridViewInMatrix = new System.Windows.Forms.DataGridView();
            openFileDialogTask = new System.Windows.Forms.OpenFileDialog();
            saveFileDialogMatrix = new System.Windows.Forms.SaveFileDialog();
            toolTipButton = new System.Windows.Forms.ToolTip(components);
            panelTop.SuspendLayout();
            groupBoxTask.SuspendLayout();
            panelCenter.SuspendLayout();
            panelRight.SuspendLayout();
            groupBoxOutMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewOutMatrix)).BeginInit();
            panelLeft.SuspendLayout();
            groupBoxInMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewInMatrix)).BeginInit();
            SuspendLayout();


            panelTop.Controls.Add(buttonHelp);
            panelTop.Controls.Add(buttonSaveFile);
            panelTop.Controls.Add(buttonDone);
            panelTop.Controls.Add(buttonOpenFile);
            panelTop.Controls.Add(groupBoxTask);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(800, 110);
            panelTop.TabIndex = 0;


            groupBoxTask.Controls.Add(textBoxTask);
            groupBoxTask.Location = new System.Drawing.Point(12, 8);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new System.Drawing.Size(520, 94);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";

            textBoxTask.Dock = System.Windows.Forms.DockStyle.Fill;
            textBoxTask.Location = new System.Drawing.Point(3, 19);
            textBoxTask.Multiline = true;
            textBoxTask.Name = "textBoxTask";
            textBoxTask.ReadOnly = true;
            textBoxTask.Size = new System.Drawing.Size(514, 72);
            textBoxTask.TabIndex = 0;
            textBoxTask.Text = "Дан файл InPutFileTask7V26.csv, в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить во втором столбце положительные значения больше 5 на 222. Результат вывести в объект dataGridViewOut. Сохранить результат в файл OutPutFileTask7.csv через saveFileDialog.";


            buttonOpenFile.Location = new System.Drawing.Point(545, 22);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new System.Drawing.Size(55, 55);
            buttonOpenFile.TabIndex = 1;
            buttonOpenFile.Text = "Открыть";
            toolTipButton.SetToolTip(buttonOpenFile, "Загрузить данные из файла");
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += new System.EventHandler(buttonOpenFile_Click);
            buttonOpenFile.MouseEnter += new System.EventHandler(buttonOpenFile_MouseEnter);


            buttonDone.Enabled = false;
            buttonDone.Location = new System.Drawing.Point(608, 22);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new System.Drawing.Size(55, 55);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Старт";
            toolTipButton.SetToolTip(buttonDone, "Выполнить преобразование матрицы");
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += new System.EventHandler(buttonDone_Click);
            buttonDone.MouseEnter += new System.EventHandler(buttonDone_MouseEnter);


            buttonSaveFile.Enabled = false;
            buttonSaveFile.Location = new System.Drawing.Point(671, 22);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new System.Drawing.Size(55, 55);
            buttonSaveFile.TabIndex = 3;
            buttonSaveFile.Text = "Сохр.";
            toolTipButton.SetToolTip(buttonSaveFile, "Сохранить результат в файл");
            buttonSaveFile.UseVisualStyleBackColor = true;
            buttonSaveFile.Click += new System.EventHandler(buttonSaveFile_Click);
            buttonSaveFile.MouseEnter += new System.EventHandler(buttonSaveFile_MouseEnter);


            buttonHelp.Location = new System.Drawing.Point(734, 22);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new System.Drawing.Size(55, 55);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "?";
            toolTipButton.SetToolTip(buttonHelp, "Справка о программе");
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += new System.EventHandler(buttonHelp_Click);
            buttonHelp.MouseEnter += new System.EventHandler(buttonHelp_MouseEnter);


            panelCenter.Controls.Add(panelRight);
            panelCenter.Controls.Add(panelLeft);
            panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            panelCenter.Location = new System.Drawing.Point(0, 110);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new System.Drawing.Size(800, 390);
            panelCenter.TabIndex = 1;


            panelLeft.Controls.Add(groupBoxInMatrix);
            panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            panelLeft.Location = new System.Drawing.Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new System.Windows.Forms.Padding(12, 6, 6, 12);
            panelLeft.Size = new System.Drawing.Size(400, 390);
            panelLeft.TabIndex = 0;


            groupBoxInMatrix.Controls.Add(dataGridViewInMatrix);
            groupBoxInMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBoxInMatrix.Location = new System.Drawing.Point(12, 6);
            groupBoxInMatrix.Name = "groupBoxInMatrix";
            groupBoxInMatrix.Size = new System.Drawing.Size(382, 372);
            groupBoxInMatrix.TabIndex = 0;
            groupBoxInMatrix.TabStop = false;
            groupBoxInMatrix.Text = "Ввод";


            dataGridViewInMatrix.AllowUserToAddRows = false;
            dataGridViewInMatrix.AllowUserToDeleteRows = false;
            dataGridViewInMatrix.ColumnHeadersVisible = false;
            dataGridViewInMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGridViewInMatrix.Location = new System.Drawing.Point(3, 19);
            dataGridViewInMatrix.Name = "dataGridViewInMatrix";
            dataGridViewInMatrix.ReadOnly = true;
            dataGridViewInMatrix.RowHeadersVisible = false;
            dataGridViewInMatrix.Size = new System.Drawing.Size(376, 350);
            dataGridViewInMatrix.TabIndex = 0;


            panelRight.Controls.Add(groupBoxOutMatrix);
            panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            panelRight.Location = new System.Drawing.Point(400, 0);
            panelRight.Name = "panelRight";
            panelRight.Padding = new System.Windows.Forms.Padding(6, 6, 12, 12);
            panelRight.Size = new System.Drawing.Size(400, 390);
            panelRight.TabIndex = 1;


            groupBoxOutMatrix.Controls.Add(dataGridViewOutMatrix);
            groupBoxOutMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBoxOutMatrix.Location = new System.Drawing.Point(6, 6);
            groupBoxOutMatrix.Name = "groupBoxOutMatrix";
            groupBoxOutMatrix.Size = new System.Drawing.Size(382, 372);
            groupBoxOutMatrix.TabIndex = 0;
            groupBoxOutMatrix.TabStop = false;
            groupBoxOutMatrix.Text = "Вывод";


            dataGridViewOutMatrix.AllowUserToAddRows = false;
            dataGridViewOutMatrix.AllowUserToDeleteRows = false;
            dataGridViewOutMatrix.ColumnHeadersVisible = false;
            dataGridViewOutMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGridViewOutMatrix.Location = new System.Drawing.Point(3, 19);
            dataGridViewOutMatrix.Name = "dataGridViewOutMatrix";
            dataGridViewOutMatrix.ReadOnly = true;
            dataGridViewOutMatrix.RowHeadersVisible = false;
            dataGridViewOutMatrix.Size = new System.Drawing.Size(376, 350);
            dataGridViewOutMatrix.TabIndex = 0;


            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 500);
            Controls.Add(panelCenter);
            Controls.Add(panelTop);
            Name = "FormMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 26 | Зубкова М. Г.";
            Load += new System.EventHandler(FormMain_Load);
            panelTop.ResumeLayout(false);
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            panelCenter.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            groupBoxOutMatrix.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dataGridViewOutMatrix)).EndInit();
            panelLeft.ResumeLayout(false);
            groupBoxInMatrix.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(dataGridViewInMatrix)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.TextBox textBoxTask;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonSaveFile;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox groupBoxInMatrix;
        private System.Windows.Forms.DataGridView dataGridViewInMatrix;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupBoxOutMatrix;
        private System.Windows.Forms.DataGridView dataGridViewOutMatrix;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix;
        private System.Windows.Forms.ToolTip toolTipButton;
    }
}