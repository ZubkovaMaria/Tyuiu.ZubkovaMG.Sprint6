using System;
using System.Windows.Forms;

namespace Tyuiu.ZubkovaMG.Sprint6.Task5.V28
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
        }

        private void buttonOk_ZMG_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}