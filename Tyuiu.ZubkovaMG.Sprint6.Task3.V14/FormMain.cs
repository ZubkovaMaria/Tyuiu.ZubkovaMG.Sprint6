using System;
using System.Windows.Forms;
using Tyuiu.ZubkovaMG.Sprint6.Task3.V14.Lib;

namespace Tyuiu.ZubkovaMG.Sprint6.Task3.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5]
        {
            {  1,   4,  -5, -12,  -8 },
            { -7, -20,  11, -13,   6 },
            {  2, -12,   1, -12,   3 },
            { -1,  -7, -20,  -6,  17 },
            { -3,   3,   2,  13, -17 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetLength(0);
            int columns = mtrx.GetLength(1);

            dataGridViewMatrix_ZMG.ColumnCount = columns;
            dataGridViewMatrix_ZMG.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_ZMG.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_ZMG_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(mtrx);
            int rows = res.GetLength(0);
            int columns = res.GetLength(1);

            dataGridViewResult_ZMG.ColumnCount = columns;
            dataGridViewResult_ZMG.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_ZMG.Rows[i].Cells[j].Value = Convert.ToString(res[i, j]);
                }
            }
        }

        private void buttonHelp_ZMG_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}