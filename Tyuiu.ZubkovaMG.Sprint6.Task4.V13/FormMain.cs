using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task4.V13.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task4.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_ZMG_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_ZMG.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_ZMG.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                int len = valueArray.Length;

                chartFunction_ZMG.ChartAreas[0].AxisX.Title = "Ось X";
                chartFunction_ZMG.ChartAreas[0].AxisY.Title = "Ось Y";

                textBoxResult_ZMG.Text = "";
                chartFunction_ZMG.Series[0].Points.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    chartFunction_ZMG.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_ZMG.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show(
                    "Введены неверные данные",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonSave_ZMG_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V13.txt");
                File.WriteAllText(path, textBoxResult_ZMG.Text);

                DialogResult dialogResult = MessageBox.Show(
                    $"Файл {path} сохранён успешно!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (dialogResult == DialogResult.Yes)
                {
                    Process txt = new Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show(
                    "Сбой при сохранении файла",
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
