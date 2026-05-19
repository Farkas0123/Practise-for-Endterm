namespace Practise_for_Endterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void firstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            UserControl1 uc1 = new UserControl1();
            panel1.Controls.Add(uc1);
            uc1.Dock = DockStyle.Fill;
        }

        private void secondToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserControl2 uc2 = new UserControl2();
            panel1.Controls.Clear();
            panel1.Controls.Add(uc2);
            uc2.Dock = DockStyle.Fill;
        }

        private void fourthToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserControl4 uc4 = new UserControl4();
            panel1.Controls.Clear();
            panel1.Controls.Add(uc4);
            uc4.Dock = DockStyle.Fill;
        }

        private void fifthToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserControl5 uc5 = new UserControl5();
            panel1.Controls.Clear();
            panel1.Controls.Add(uc5);
            uc5.Dock = DockStyle.Fill;
        }
    }
}
