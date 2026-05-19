using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practise_for_Endterm
{
    public partial class UserControl1 : UserControl
    {
        ChinookModels.ChinookContext context = new ChinookModels.ChinookContext();
        public UserControl1()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            var q = from x in context.Artists
                    orderby x.Name
                    select x;
            artistBindingSource.DataSource = q.ToList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var q2 = from x in context.Artists where x.Name.Contains(textBox1.Text) orderby x.Name select x;
            artistBindingSource.DataSource = q2.ToList();
        }
    }
}
