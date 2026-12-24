namespace Tyuiu.ZubkovaMG.Sprint6.Task4.V13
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
            pictureBoxPhoto_ZMG = new System.Windows.Forms.PictureBox();
            textBoxInfo_ZMG = new System.Windows.Forms.TextBox();
            buttonOk_ZMG = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxPhoto_ZMG)).BeginInit();
            SuspendLayout();

            // 
            // pictureBoxPhoto_ZMG
            // 
            pictureBoxPhoto_ZMG.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pictureBoxPhoto_ZMG.Location = new System.Drawing.Point(12, 12);
            pictureBoxPhoto_ZMG.Name = "pictureBoxPhoto_ZMG";
            pictureBoxPhoto_ZMG.Size = new System.Drawing.Size(135, 165);
            pictureBoxPhoto_ZMG.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBoxPhoto_ZMG.TabIndex = 0;
            pictureBoxPhoto_ZMG.TabStop = false;

            // 
            // textBoxInfo_ZMG
            // 
            textBoxInfo_ZMG.BorderStyle = System.Windows.Forms.BorderStyle.None;
            textBoxInfo_ZMG.Location = new System.Drawing.Point(162, 16);
            textBoxInfo_ZMG.Multiline = true;
            textBoxInfo_ZMG.Name = "textBoxInfo_ZMG";
            textBoxInfo_ZMG.ReadOnly = true;
            textBoxInfo_ZMG.Size = new System.Drawing.Size(326, 110);
            textBoxInfo_ZMG.TabIndex = 1;
            textBoxInfo_ZMG.TabStop = false;
            textBoxInfo_ZMG.Text = "Спринт 6 | Таск 4 | Вариант 13\r\nВыполнила: Зубкова Мария Геннадьевна\r\nГруппа: ИСПб-26-1\r\nТюменский индустриальный университет";

            // 
            // buttonOk_ZMG
            // 
            buttonOk_ZMG.Location = new System.Drawing.Point(388, 142);
            buttonOk_ZMG.Name = "buttonOk_ZMG";
            buttonOk_ZMG.Size = new System.Drawing.Size(100, 35);
            buttonOk_ZMG.TabIndex = 2;
            buttonOk_ZMG.Text = "ОК";
            buttonOk_ZMG.UseVisualStyleBackColor = true;
            buttonOk_ZMG.Click += new System.EventHandler(buttonOk_ZMG_Click);

            // 
            // FormAbout
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(500, 190);
            Controls.Add(buttonOk_ZMG);
            Controls.Add(textBoxInfo_ZMG);
            Controls.Add(pictureBoxPhoto_ZMG);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)(pictureBoxPhoto_ZMG)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxPhoto_ZMG;
        private System.Windows.Forms.TextBox textBoxInfo_ZMG;
        private System.Windows.Forms.Button buttonOk_ZMG;
    }
}





