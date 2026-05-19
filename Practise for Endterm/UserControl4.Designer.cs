namespace Practise_for_Endterm
{
    partial class UserControl4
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
            trackBindingSource = new BindingSource(components);
            trackIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            Name = new DataGridViewTextBoxColumn();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { trackIdDataGridViewTextBoxColumn, Name });
            dataGridView1.DataSource = trackBindingSource;
            dataGridView1.Location = new Point(221, 146);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(457, 254);
            dataGridView1.TabIndex = 0;
            // 
            // trackBindingSource
            // 
            trackBindingSource.DataSource = typeof(ChinookModels.Track);
            // 
            // trackIdDataGridViewTextBoxColumn
            // 
            trackIdDataGridViewTextBoxColumn.DataPropertyName = "TrackId";
            trackIdDataGridViewTextBoxColumn.HeaderText = "TrackId";
            trackIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            trackIdDataGridViewTextBoxColumn.Name = "trackIdDataGridViewTextBoxColumn";
            trackIdDataGridViewTextBoxColumn.Width = 125;
            // 
            // Name
            // 
            Name.DataPropertyName = "Name";
            Name.HeaderText = "Name";
            Name.MinimumWidth = 6;
            Name.Name = "Name";
            Name.Width = 125;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(24, 183);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 1;
            // 
            // UserControl4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 255);
            Controls.Add(comboBox1);
            Controls.Add(dataGridView1);
            Name = "UserControl4";
            Size = new Size(729, 443);
            Load += UserControl4_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource trackBindingSource;
        private DataGridViewTextBoxColumn trackIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Name;
        private ComboBox comboBox1;
    }
}
