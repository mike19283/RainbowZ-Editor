namespace Tilemap_editor
{
    partial class BananaPatternEdit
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
            this.listBox_bananaPatterns = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox_bananaPattern = new System.Windows.Forms.PictureBox();
            this.textBox_input = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button_apply = new System.Windows.Forms.Button();
            this.button_write = new System.Windows.Forms.Button();
            this.button_copy = new System.Windows.Forms.Button();
            this.checkBox_quick = new System.Windows.Forms.CheckBox();
            this.button_importAll = new System.Windows.Forms.Button();
            this.button_exportAll = new System.Windows.Forms.Button();
            this.button_exportSingle = new System.Windows.Forms.Button();
            this.button_importSingle = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_bananaPattern)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox_bananaPatterns
            // 
            this.listBox_bananaPatterns.Dock = System.Windows.Forms.DockStyle.Right;
            this.listBox_bananaPatterns.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_bananaPatterns.FormattingEnabled = true;
            this.listBox_bananaPatterns.ItemHeight = 24;
            this.listBox_bananaPatterns.Location = new System.Drawing.Point(680, 0);
            this.listBox_bananaPatterns.Name = "listBox_bananaPatterns";
            this.listBox_bananaPatterns.Size = new System.Drawing.Size(120, 450);
            this.listBox_bananaPatterns.TabIndex = 0;
            this.listBox_bananaPatterns.SelectedIndexChanged += new System.EventHandler(this.listBox_bananaPatterns_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.pictureBox_bananaPattern);
            this.panel1.Location = new System.Drawing.Point(1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(673, 304);
            this.panel1.TabIndex = 1;
            // 
            // pictureBox_bananaPattern
            // 
            this.pictureBox_bananaPattern.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_bananaPattern.Location = new System.Drawing.Point(0, 0);
            this.pictureBox_bananaPattern.Name = "pictureBox_bananaPattern";
            this.pictureBox_bananaPattern.Size = new System.Drawing.Size(100, 50);
            this.pictureBox_bananaPattern.TabIndex = 0;
            this.pictureBox_bananaPattern.TabStop = false;
            // 
            // textBox_input
            // 
            this.textBox_input.Location = new System.Drawing.Point(49, 344);
            this.textBox_input.MaxLength = 50;
            this.textBox_input.Name = "textBox_input";
            this.textBox_input.Size = new System.Drawing.Size(311, 20);
            this.textBox_input.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 319);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Text";
            // 
            // button_apply
            // 
            this.button_apply.Location = new System.Drawing.Point(49, 394);
            this.button_apply.Name = "button_apply";
            this.button_apply.Size = new System.Drawing.Size(75, 23);
            this.button_apply.TabIndex = 4;
            this.button_apply.Text = "Apply";
            this.button_apply.UseVisualStyleBackColor = true;
            this.button_apply.Click += new System.EventHandler(this.button_apply_Click);
            // 
            // button_write
            // 
            this.button_write.Location = new System.Drawing.Point(285, 394);
            this.button_write.Name = "button_write";
            this.button_write.Size = new System.Drawing.Size(75, 23);
            this.button_write.TabIndex = 5;
            this.button_write.Text = "Write";
            this.button_write.UseVisualStyleBackColor = true;
            this.button_write.Click += new System.EventHandler(this.button_write_Click);
            // 
            // button_copy
            // 
            this.button_copy.Location = new System.Drawing.Point(583, 354);
            this.button_copy.Name = "button_copy";
            this.button_copy.Size = new System.Drawing.Size(75, 23);
            this.button_copy.TabIndex = 6;
            this.button_copy.Text = "Selected";
            this.button_copy.UseVisualStyleBackColor = true;
            this.button_copy.Visible = false;
            this.button_copy.Click += new System.EventHandler(this.button_copy_Click);
            // 
            // checkBox_quick
            // 
            this.checkBox_quick.AutoSize = true;
            this.checkBox_quick.Checked = true;
            this.checkBox_quick.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_quick.Location = new System.Drawing.Point(583, 331);
            this.checkBox_quick.Name = "checkBox_quick";
            this.checkBox_quick.Size = new System.Drawing.Size(50, 17);
            this.checkBox_quick.TabIndex = 7;
            this.checkBox_quick.Text = "Load";
            this.checkBox_quick.UseVisualStyleBackColor = true;
            this.checkBox_quick.Visible = false;
            // 
            // button_importAll
            // 
            this.button_importAll.Location = new System.Drawing.Point(498, 353);
            this.button_importAll.Name = "button_importAll";
            this.button_importAll.Size = new System.Drawing.Size(75, 23);
            this.button_importAll.TabIndex = 8;
            this.button_importAll.Text = "Import all";
            this.button_importAll.UseVisualStyleBackColor = true;
            this.button_importAll.Click += new System.EventHandler(this.button_importAll_Click);
            // 
            // button_exportAll
            // 
            this.button_exportAll.Location = new System.Drawing.Point(498, 394);
            this.button_exportAll.Name = "button_exportAll";
            this.button_exportAll.Size = new System.Drawing.Size(75, 23);
            this.button_exportAll.TabIndex = 9;
            this.button_exportAll.Text = "Export all";
            this.button_exportAll.UseVisualStyleBackColor = true;
            this.button_exportAll.Click += new System.EventHandler(this.button_exportAll_Click);
            // 
            // button_exportSingle
            // 
            this.button_exportSingle.Location = new System.Drawing.Point(401, 394);
            this.button_exportSingle.Name = "button_exportSingle";
            this.button_exportSingle.Size = new System.Drawing.Size(75, 23);
            this.button_exportSingle.TabIndex = 11;
            this.button_exportSingle.Text = "Export single";
            this.button_exportSingle.UseVisualStyleBackColor = true;
            this.button_exportSingle.Click += new System.EventHandler(this.button_exportSingle_Click);
            // 
            // button_importSingle
            // 
            this.button_importSingle.Location = new System.Drawing.Point(401, 353);
            this.button_importSingle.Name = "button_importSingle";
            this.button_importSingle.Size = new System.Drawing.Size(75, 23);
            this.button_importSingle.TabIndex = 10;
            this.button_importSingle.Text = "Import single";
            this.button_importSingle.UseVisualStyleBackColor = true;
            this.button_importSingle.Click += new System.EventHandler(this.button_importSingle_Click);
            // 
            // BananaPatternEdit
            // 
            this.AcceptButton = this.button_apply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_exportSingle);
            this.Controls.Add(this.button_importSingle);
            this.Controls.Add(this.button_exportAll);
            this.Controls.Add(this.button_importAll);
            this.Controls.Add(this.checkBox_quick);
            this.Controls.Add(this.button_copy);
            this.Controls.Add(this.button_write);
            this.Controls.Add(this.button_apply);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_input);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.listBox_bananaPatterns);
            this.Name = "BananaPatternEdit";
            this.Text = "BananaPatternEdit";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_bananaPattern)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_bananaPatterns;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox_bananaPattern;
        private System.Windows.Forms.TextBox textBox_input;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_apply;
        private System.Windows.Forms.Button button_write;
        private System.Windows.Forms.Button button_copy;
        private System.Windows.Forms.CheckBox checkBox_quick;
        private System.Windows.Forms.Button button_importAll;
        private System.Windows.Forms.Button button_exportAll;
        private System.Windows.Forms.Button button_exportSingle;
        private System.Windows.Forms.Button button_importSingle;
    }
}