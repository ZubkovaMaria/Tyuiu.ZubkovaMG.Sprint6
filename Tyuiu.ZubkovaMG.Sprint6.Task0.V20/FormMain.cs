using System;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task0.V20.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task0.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_ZMG_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult_ZMG.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_ZMG.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_ZMG_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != 8) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_ZMG_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 0 выполнила студентка группы ИСПб-26-1 Зубкова Мария Геннадьевна",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
