namespace Tilemap_editor
{
    partial class LevelIDDisplay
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
            this.listBox_id = new System.Windows.Forms.ListBox();
            this.numericUpDown_id = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_search = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_search2 = new System.Windows.Forms.TextBox();
            this.textBox_search3 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_id)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox_id
            // 
            this.listBox_id.Dock = System.Windows.Forms.DockStyle.Left;
            this.listBox_id.FormattingEnabled = true;
            this.listBox_id.ItemHeight = 24;
            this.listBox_id.Location = new System.Drawing.Point(0, 0);
            this.listBox_id.Margin = new System.Windows.Forms.Padding(6);
            this.listBox_id.Name = "listBox_id";
            this.listBox_id.Size = new System.Drawing.Size(444, 539);
            this.listBox_id.TabIndex = 0;
            this.listBox_id.SelectedIndexChanged += new System.EventHandler(this.listBox_id_SelectedIndexChanged);
            this.listBox_id.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_id_MouseDown);
            // 
            // numericUpDown_id
            // 
            this.numericUpDown_id.Hexadecimal = true;
            this.numericUpDown_id.Location = new System.Drawing.Point(501, 55);
            this.numericUpDown_id.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_id.Name = "numericUpDown_id";
            this.numericUpDown_id.Size = new System.Drawing.Size(120, 29);
            this.numericUpDown_id.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(525, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "ID";
            // 
            // textBox_search
            // 
            this.textBox_search.Location = new System.Drawing.Point(501, 147);
            this.textBox_search.Name = "textBox_search";
            this.textBox_search.Size = new System.Drawing.Size(120, 29);
            this.textBox_search.TabIndex = 0;
            this.textBox_search.TextChanged += new System.EventHandler(this.textBox_search_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(501, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "Search";
            // 
            // textBox_search2
            // 
            this.textBox_search2.Location = new System.Drawing.Point(501, 203);
            this.textBox_search2.Name = "textBox_search2";
            this.textBox_search2.Size = new System.Drawing.Size(120, 29);
            this.textBox_search2.TabIndex = 1;
            this.textBox_search2.TextChanged += new System.EventHandler(this.textBox_search_TextChanged);
            // 
            // textBox_search3
            // 
            this.textBox_search3.Location = new System.Drawing.Point(505, 266);
            this.textBox_search3.Name = "textBox_search3";
            this.textBox_search3.Size = new System.Drawing.Size(120, 29);
            this.textBox_search3.TabIndex = 2;
            this.textBox_search3.TextChanged += new System.EventHandler(this.textBox_search_TextChanged);
            // 
            // LevelIDDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 539);
            this.Controls.Add(this.textBox_search3);
            this.Controls.Add(this.textBox_search2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_search);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown_id);
            this.Controls.Add(this.listBox_id);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "LevelIDDisplay";
            this.Text = "LevelIDDisplay";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_id)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_id;
        private System.Windows.Forms.NumericUpDown numericUpDown_id;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_search;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_search2;
        private System.Windows.Forms.TextBox textBox_search3;
    }
}