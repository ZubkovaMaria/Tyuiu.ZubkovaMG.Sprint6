using System;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task2.V21.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task2.V21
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

                dataGridViewFunction_ZMG.Rows.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    dataGridViewFunction_ZMG.Rows.Add(
                        Convert.ToString(startStep),
                        Convert.ToString(valueArray[i])
                    );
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

        private void buttonHelp_ZMG_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}