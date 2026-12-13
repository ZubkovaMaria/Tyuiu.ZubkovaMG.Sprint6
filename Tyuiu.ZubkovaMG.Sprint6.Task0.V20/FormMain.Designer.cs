namespace Tyuiu.ZubkovaMG.Sprint6.Task0.V20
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

        private void InitializeComponent()
        {
            groupBoxTask_ZMG = new GroupBox();
            textBoxTask_ZMG = new TextBox();
            groupBoxInput_ZMG = new GroupBox();
            labelVarX_ZMG = new Label();
            textBoxVarX_ZMG = new TextBox();
            groupBoxResult_ZMG = new GroupBox();
            labelResult_ZMG = new Label();
            textBoxResult_ZMG = new TextBox();
            buttonDone_ZMG = new Button();
            buttonHelp_ZMG = new Button();

            groupBoxTask_ZMG.SuspendLayout();
            groupBoxInput_ZMG.SuspendLayout();
            groupBoxResult_ZMG.SuspendLayout();
            SuspendLayout();

            // groupBoxTask_ZMG
            groupBoxTask_ZMG.Controls.Add(textBoxTask_ZMG);
            groupBoxTask_ZMG.Location = new Point(12, 12);
            groupBoxTask_ZMG.Name = "groupBoxTask_ZMG";
            groupBoxTask_ZMG.Size = new Size(460, 110);
            groupBoxTask_ZMG.TabIndex = 0;
            groupBoxTask_ZMG.TabStop = false;
            groupBoxTask_ZMG.Text = "Условие";

            // textBoxTask_ZMG
            textBoxTask_ZMG.Location = new Point(10, 24);
            textBoxTask_ZMG.Multiline = true;
            textBoxTask_ZMG.Name = "textBoxTask_ZMG";
            textBoxTask_ZMG.ReadOnly = true;
            textBoxTask_ZMG.Size = new Size(440, 74);
            textBoxTask_ZMG.TabIndex = 0;
            textBoxTask_ZMG.Text = "Дано выражение y(x) = (3x^4 + 1) / x^3. Вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.";

            // groupBoxInput_ZMG
            groupBoxInput_ZMG.Controls.Add(textBoxVarX_ZMG);
            groupBoxInput_ZMG.Controls.Add(labelVarX_ZMG);
            groupBoxInput_ZMG.Location = new Point(12, 132);
            groupBoxInput_ZMG.Name = "groupBoxInput_ZMG";
            groupBoxInput_ZMG.Size = new Size(220, 95);
            groupBoxInput_ZMG.TabIndex = 1;
            groupBoxInput_ZMG.TabStop = false;
            groupBoxInput_ZMG.Text = "Ввод данных";

            // labelVarX_ZMG
            labelVarX_ZMG.AutoSize = true;
            labelVarX_ZMG.Location = new Point(12, 30);
            labelVarX_ZMG.Name = "labelVarX_ZMG";
            labelVarX_ZMG.Size = new Size(92, 15);
            labelVarX_ZMG.TabIndex = 0;
            labelVarX_ZMG.Text = "Переменная X:";

            // textBoxVarX_ZMG
            textBoxVarX_ZMG.Location = new Point(12, 52);
            textBoxVarX_ZMG.Name = "textBoxVarX_ZMG";
            textBoxVarX_ZMG.Size = new Size(192, 23);
            textBoxVarX_ZMG.TabIndex = 1;
            textBoxVarX_ZMG.Text = "3";
            textBoxVarX_ZMG.KeyPress += textBoxVarX_ZMG_KeyPress;

            // groupBoxResult_ZMG
            groupBoxResult_ZMG.Controls.Add(textBoxResult_ZMG);
            groupBoxResult_ZMG.Controls.Add(labelResult_ZMG);
            groupBoxResult_ZMG.Location = new Point(252, 132);
            groupBoxResult_ZMG.Name = "groupBoxResult_ZMG";
            groupBoxResult_ZMG.Size = new Size(220, 95);
            groupBoxResult_ZMG.TabIndex = 2;
            groupBoxResult_ZMG.TabStop = false;
            groupBoxResult_ZMG.Text = "Вывод данных";

            // labelResult_ZMG
            labelResult_ZMG.AutoSize = true;
            labelResult_ZMG.Location = new Point(12, 30);
            labelResult_ZMG.Name = "labelResult_ZMG";
            labelResult_ZMG.Size = new Size(68, 15);
            labelResult_ZMG.TabIndex = 0;
            labelResult_ZMG.Text = "Результат:";

            // textBoxResult_ZMG
            textBoxResult_ZMG.Location = new Point(12, 52);
            textBoxResult_ZMG.Name = "textBoxResult_ZMG";
            textBoxResult_ZMG.ReadOnly = true;
            textBoxResult_ZMG.Size = new Size(192, 23);
            textBoxResult_ZMG.TabIndex = 1;

            // buttonDone_ZMG
            buttonDone_ZMG.Location = new Point(252, 240);
            buttonDone_ZMG.Name = "buttonDone_ZMG";
            buttonDone_ZMG.Size = new Size(165, 36);
            buttonDone_ZMG.TabIndex = 3;
            buttonDone_ZMG.Text = "Выполнить";
            buttonDone_ZMG.UseVisualStyleBackColor = true;
            buttonDone_ZMG.Click += buttonDone_ZMG_Click;

            // buttonHelp_ZMG
            buttonHelp_ZMG.Location = new Point(427, 240);
            buttonHelp_ZMG.Name = "buttonHelp_ZMG";
            buttonHelp_ZMG.Size = new Size(45, 36);
            buttonHelp_ZMG.TabIndex = 4;
            buttonHelp_ZMG.Text = "?";
            buttonHelp_ZMG.UseVisualStyleBackColor = true;
            buttonHelp_ZMG.Click += buttonHelp_ZMG_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 290);
            Controls.Add(buttonHelp_ZMG);
            Controls.Add(buttonDone_ZMG);
            Controls.Add(groupBoxResult_ZMG);
            Controls.Add(groupBoxInput_ZMG);
            Controls.Add(groupBoxTask_ZMG);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнила: Зубкова М. Г. | ИСПб-26-1";

            groupBoxTask_ZMG.ResumeLayout(false);
            groupBoxTask_ZMG.PerformLayout();
            groupBoxInput_ZMG.ResumeLayout(false);
            groupBoxInput_ZMG.PerformLayout();
            groupBoxResult_ZMG.ResumeLayout(false);
            groupBoxResult_ZMG.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_ZMG;
        private TextBox textBoxTask_ZMG;
        private GroupBox groupBoxInput_ZMG;
        private Label labelVarX_ZMG;
        private TextBox textBoxVarX_ZMG;
        private GroupBox groupBoxResult_ZMG;
        private Label labelResult_ZMG;
        private TextBox textBoxResult_ZMG;
        private Button buttonDone_ZMG;
        private Button buttonHelp_ZMG;
    }
}