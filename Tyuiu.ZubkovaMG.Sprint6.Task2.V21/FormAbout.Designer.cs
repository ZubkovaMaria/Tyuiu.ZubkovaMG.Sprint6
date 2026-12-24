namespace Tyuiu.ZubkovaMG.Sprint6.Task2.V21
{
    partial class FormAbout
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
            textBoxInfo_ZMG = new System.Windows.Forms.TextBox();
            buttonOk_ZMG = new System.Windows.Forms.Button();
            SuspendLayout();

            // 
            // textBoxInfo_ZMG
            // 
            textBoxInfo_ZMG.BorderStyle = System.Windows.Forms.BorderStyle.None;
            textBoxInfo_ZMG.Location = new System.Drawing.Point(20, 20);
            textBoxInfo_ZMG.Multiline = true;
            textBoxInfo_ZMG.Name = "textBoxInfo_ZMG";
            textBoxInfo_ZMG.ReadOnly = true;
            textBoxInfo_ZMG.Size = new System.Drawing.Size(340, 100);
            textBoxInfo_ZMG.TabIndex = 0;
            textBoxInfo_ZMG.TabStop = false;
            textBoxInfo_ZMG.Text = "Спринт 6 | Таск 2 | Вариант 21\r\nВыполнила: Зубкова Мария Геннадьевна\r\nГруппа: ИСПб-26-1\r\nТюменский индустриальный университет";

            // 
            // buttonOk_ZMG
            // 
            buttonOk_ZMG.Location = new System.Drawing.Point(260, 130);
            buttonOk_ZMG.Name = "buttonOk_ZMG";
            buttonOk_ZMG.Size = new System.Drawing.Size(100, 30);
            buttonOk_ZMG.TabIndex = 1;
            buttonOk_ZMG.Text = "ОК";
            buttonOk_ZMG.UseVisualStyleBackColor = true;
            buttonOk_ZMG.Click += new System.EventHandler(buttonOk_ZMG_Click);

            // 
            // FormAbout
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(380, 175);
            Controls.Add(buttonOk_ZMG);
            Controls.Add(textBoxInfo_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox textBoxInfo_ZMG;
        private System.Windows.Forms.Button buttonOk_ZMG;
    }
}