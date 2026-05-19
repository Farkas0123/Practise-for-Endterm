using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practise_for_Endterm
{
    public partial class UserControl2 : UserControl
    {
        ChinookModels.ChinookContext context = new ChinookModels.ChinookContext();
        private ChinookModels.Customer NewCust { get; set; }
        public UserControl2()
        {
            InitializeComponent();
        }
        public UserControl2(ChinookModels.Customer c)
        {
            NewCust = c;
            InitializeComponent();
        }

        private void UserControl2_Load(object sender, EventArgs e)
        {
            var q = from x in context.Customers
                    orderby x.FirstName, x.LastName
                    select x;
            customerBindingSource.DataSource = q.ToList();
        }

        private void customerBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (customerBindingSource.Current == null)
            {
                return;
            }
            ChinookModels.Customer c = (ChinookModels.Customer)customerBindingSource.Current;
            var q = from x in context.Customers
                    where x.CustomerId == c.CustomerId
                    select x;
            textBox1.Text = q.FirstOrDefault().FirstName + " " + q.FirstOrDefault().LastName;
        }

        private void buttonFormation_Click(object sender, EventArgs e)
        {
            FormThird f = new FormThird();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var q = from x in context.Customers
                    orderby x.FirstName, x.LastName
                    select x;
            customerBindingSource.DataSource = q.ToList();
            MessageBox.Show("Data refreshed.");
        }
    }
}
