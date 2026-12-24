using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task5.V28.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task5.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        string path = @"C:\DataSprint6\InPutDataFileTask5V28.txt";

        private void buttonDone_ZMG_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewNums_ZMG.Rows.Clear();
                chartDiag_ZMG.Series[0].Points.Clear();

                chartDiag_ZMG.ChartAreas[0].AxisX.Title = "Ось X";
                chartDiag_ZMG.ChartAreas[0].AxisY.Title = "Ось Y";

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewNums_ZMG.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartDiag_ZMG.Series[0].Points.AddXY(i, numsMass[i]);
                }
            }
            catch
            {
                MessageBox.Show(
                    "Ошибка при чтении файла. Проверьте наличие InPutFileTask5V28.txt в папке с программой.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonOpenFile_ZMG_Click(object sender, EventArgs e)
        {
            try
            {
                Process txt = new Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
            catch
            {
                MessageBox.Show(
                    "Не удалось открыть файл.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonHelp_ZMG_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}