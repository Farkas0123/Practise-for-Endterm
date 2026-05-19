namespace Practise_for_Endterm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            firstToolStripMenuItem = new ToolStripMenuItem();
            secondToolStripMenuItem = new ToolStripMenuItem();
            thirdToolStripMenuItem = new ToolStripMenuItem();
            fourthToolStripMenuItem = new ToolStripMenuItem();
            fifthToolStripMenuItem = new ToolStripMenuItem();
            sixthToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Location = new Point(12, 67);
            panel1.Name = "panel1";
            panel1.Size = new Size(1004, 408);
            panel1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1027, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { firstToolStripMenuItem, secondToolStripMenuItem, thirdToolStripMenuItem, fourthToolStripMenuItem, fifthToolStripMenuItem, sixthToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // firstToolStripMenuItem
            // 
            firstToolStripMenuItem.Name = "firstToolStripMenuItem";
            firstToolStripMenuItem.Size = new Size(224, 26);
            firstToolStripMenuItem.Text = "First";
            firstToolStripMenuItem.Click += firstToolStripMenuItem_Click;
            // 
            // secondToolStripMenuItem
            // 
            secondToolStripMenuItem.Name = "secondToolStripMenuItem";
            secondToolStripMenuItem.Size = new Size(224, 26);
            secondToolStripMenuItem.Text = "Second";
            secondToolStripMenuItem.Click += secondToolStripMenuItem_Click;
            // 
            // thirdToolStripMenuItem
            // 
            thirdToolStripMenuItem.Name = "thirdToolStripMenuItem";
            thirdToolStripMenuItem.Size = new Size(224, 26);
            thirdToolStripMenuItem.Text = "Third";
            // 
            // fourthToolStripMenuItem
            // 
            fourthToolStripMenuItem.Name = "fourthToolStripMenuItem";
            fourthToolStripMenuItem.Size = new Size(224, 26);
            fourthToolStripMenuItem.Text = "Fourth";
            fourthToolStripMenuItem.Click += fourthToolStripMenuItem_Click;
            // 
            // fifthToolStripMenuItem
            // 
            fifthToolStripMenuItem.Name = "fifthToolStripMenuItem";
            fifthToolStripMenuItem.Size = new Size(224, 26);
            fifthToolStripMenuItem.Text = "Fifth";
            fifthToolStripMenuItem.Click += fifthToolStripMenuItem_Click;
            // 
            // sixthToolStripMenuItem
            // 
            sixthToolStripMenuItem.Name = "sixthToolStripMenuItem";
            sixthToolStripMenuItem.Size = new Size(224, 26);
            sixthToolStripMenuItem.Text = "Sixth";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(224, 26);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1027, 483);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem firstToolStripMenuItem;
        private ToolStripMenuItem secondToolStripMenuItem;
        private ToolStripMenuItem thirdToolStripMenuItem;
        private ToolStripMenuItem fourthToolStripMenuItem;
        private ToolStripMenuItem fifthToolStripMenuItem;
        private ToolStripMenuItem sixthToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
    }
}
