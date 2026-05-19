using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practise_for_Endterm
{
    public partial class UserControl4 : UserControl
    {
        ChinookModels.ChinookContext context = new();
        public UserControl4()
        {
            InitializeComponent();
        }

        private void UserControl4_Load(object sender, EventArgs e)
        {
            var q = from x in context.Tracks
                    orderby x.Name
                    select x;
            trackBindingSource.DataSource = q.ToList();

            var g = from x in context.Tracks
                    group x by x.Genre;
            comboBox1.DataSource = g.ToList();
        }

    }
}
