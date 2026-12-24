using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task6.V12.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task6.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_ZMG_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_ZMG.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_ZMG.FileName;
                textBoxIn_ZMG.Text = File.ReadAllText(openFilePath);
                groupBoxIn_ZMG.Text = "Ввод данных: " + openFilePath;
                buttonDone_ZMG.Enabled = true;
            }
        }

        private void buttonDone_ZMG_Click(object sender, EventArgs e)
        {
            textBoxOut_ZMG.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_ZMG_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}