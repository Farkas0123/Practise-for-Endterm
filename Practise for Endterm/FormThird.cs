using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practise_for_Endterm
{
    public partial class FormThird : Form
    {
        ChinookModels.ChinookContext context = new ChinookModels.ChinookContext();
        public FormThird()
        {
            InitializeComponent();
        }

        private void FormThird_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Please fill in all the fields.");
                return;
            }
            ChinookModels.Customer c = new ChinookModels.Customer();
            c.FirstName = textBox1.Text;
            c.LastName = textBox2.Text;
            c.Email = textBox3.Text;
            context.Customers.Add(c);
            context.SaveChanges();
            
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
