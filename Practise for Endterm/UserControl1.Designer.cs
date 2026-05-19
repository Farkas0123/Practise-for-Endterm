namespace Practise_for_Endterm
{
    partial class UserControl1
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            artistIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            albumsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            artistBindingSource = new BindingSource(components);
            label1 = new Label();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)artistBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { artistIdDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn, albumsDataGridViewTextBoxColumn });
            dataGridView1.DataSource = artistBindingSource;
            dataGridView1.Location = new Point(252, 70);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(557, 376);
            dataGridView1.TabIndex = 0;
            // 
            // artistIdDataGridViewTextBoxColumn
            // 
            artistIdDataGridViewTextBoxColumn.DataPropertyName = "ArtistId";
            artistIdDataGridViewTextBoxColumn.HeaderText = "ArtistId";
            artistIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            artistIdDataGridViewTextBoxColumn.Name = "artistIdDataGridViewTextBoxColumn";
            artistIdDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            nameDataGridViewTextBoxColumn.Width = 125;
            // 
            // albumsDataGridViewTextBoxColumn
            // 
            albumsDataGridViewTextBoxColumn.DataPropertyName = "Albums";
            albumsDataGridViewTextBoxColumn.HeaderText = "Albums";
            albumsDataGridViewTextBoxColumn.MinimumWidth = 6;
            albumsDataGridViewTextBoxColumn.Name = "albumsDataGridViewTextBoxColumn";
            albumsDataGridViewTextBoxColumn.Width = 125;
            // 
            // artistBindingSource
            // 
            artistBindingSource.DataSource = typeof(ChinookModels.Artist);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 33);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 1;
            label1.Text = "First";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(19, 70);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search...";
            textBox1.Size = new Size(168, 27);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "UserControl1";
            Size = new Size(834, 468);
            Load += UserControl1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)artistBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn artistIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn albumsDataGridViewTextBoxColumn;
        private BindingSource artistBindingSource;
        private Label label1;
        private TextBox textBox1;
    }
}
