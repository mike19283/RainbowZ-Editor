namespace Tilemap_editor
{
    partial class Search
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox_found = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // listBox_found
            // 
            this.listBox_found.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_found.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_found.FormattingEnabled = true;
            this.listBox_found.ItemHeight = 24;
            this.listBox_found.Location = new System.Drawing.Point(0, 0);
            this.listBox_found.Name = "listBox_found";
            this.listBox_found.Size = new System.Drawing.Size(443, 259);
            this.listBox_found.TabIndex = 0;
            // 
            // Search
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(443, 259);
            this.Controls.Add(this.listBox_found);
            this.Name = "Search";
            this.Text = "Search";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_found;
    }
}