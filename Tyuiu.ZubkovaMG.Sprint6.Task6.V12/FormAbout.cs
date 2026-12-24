using System;
using System.Windows.Forms;

namespace Tyuiu.ZubkovaMG.Sprint6.Task6.V12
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