using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Practise_for_Endterm
{
    public partial class UserControl5 : UserControl
    {
        ChinookModels.ChinookContext context = new ChinookModels.ChinookContext();
        public UserControl5()
        {
            InitializeComponent();
        }
        private void UserControl5_Load(object sender, EventArgs e)
        {
            var q = from x in context.Tracks
                    orderby x.Name
                    select x;
            dataGridView1.DataSource = q.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamReader reader = new StreamReader(openFileDialog.FileName))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] line = reader.ReadLine().Split(';');
                        ChinookModels.Track track = new ChinookModels.Track
                        {
                            Name = line[0],
                            AlbumId = int.Parse(line[1]),
                            MediaTypeId = int.Parse(line[2]),
                            GenreId = int.Parse(line[3]),
                            Milliseconds = int.Parse(line[4])
                        };
                        context.Tracks.Add(track);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                {
                    writer.WriteLine("Name;AlbumId;MediaTypeId;GenreId;Milliseconds");
                    foreach (var track in dataGridView1.DataSource)
                    {
                        writer.WriteLine($"{track.Name};{track.AlbumId};{track.MediaTypeId};{track.GenreId};{track.Milliseconds}");
                    }
                }
            }
        }
    }
}
