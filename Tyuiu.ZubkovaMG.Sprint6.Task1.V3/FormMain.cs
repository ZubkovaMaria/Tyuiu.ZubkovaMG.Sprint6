using System;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task1.V3.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task1.V3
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

                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_ZMG.Text = "";
                textBoxResult_ZMG.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_ZMG.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_ZMG.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}     |  {1, 5:f2}   |", startStep, valueArray[i]);
                    textBoxResult_ZMG.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_ZMG.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_ZMG_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы ИСПб-26-1 Зубкова Мария Геннадьевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}