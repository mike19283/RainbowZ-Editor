namespace Tilemap_editor
{
    partial class KongFamilyViewer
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
            this.pictureBox_kongFamily = new System.Windows.Forms.PictureBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button_view = new System.Windows.Forms.Button();
            this.button_reverseTilemap = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button_shift = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_kongFamily)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_kongFamily
            // 
            this.pictureBox_kongFamily.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_kongFamily.Location = new System.Drawing.Point(40, 38);
            this.pictureBox_kongFamily.Name = "pictureBox_kongFamily";
            this.pictureBox_kongFamily.Size = new System.Drawing.Size(256, 224);
            this.pictureBox_kongFamily.TabIndex = 0;
            this.pictureBox_kongFamily.TabStop = false;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(40, 292);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(164, 32);
            this.comboBox1.TabIndex = 1;
            // 
            // button_view
            // 
            this.button_view.Location = new System.Drawing.Point(221, 292);
            this.button_view.Name = "button_view";
            this.button_view.Size = new System.Drawing.Size(75, 23);
            this.button_view.TabIndex = 2;
            this.button_view.Text = "View";
            this.button_view.UseVisualStyleBackColor = true;
            this.button_view.Click += new System.EventHandler(this.button_view_Click);
            // 
            // button_reverseTilemap
            // 
            this.button_reverseTilemap.Location = new System.Drawing.Point(221, 358);
            this.button_reverseTilemap.Name = "button_reverseTilemap";
            this.button_reverseTilemap.Size = new System.Drawing.Size(75, 23);
            this.button_reverseTilemap.TabIndex = 3;
            this.button_reverseTilemap.Text = "Reverse Tilemap";
            this.button_reverseTilemap.UseVisualStyleBackColor = true;
            this.button_reverseTilemap.Click += new System.EventHandler(this.button_reverseTilemap_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(40, 358);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Sprites";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_shift
            // 
            this.button_shift.Location = new System.Drawing.Point(221, 415);
            this.button_shift.Name = "button_shift";
            this.button_shift.Size = new System.Drawing.Size(75, 23);
            this.button_shift.TabIndex = 5;
            this.button_shift.Text = "Shift";
            this.button_shift.UseVisualStyleBackColor = true;
            this.button_shift.Click += new System.EventHandler(this.button_shift_Click);
            // 
            // KongFamilyViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 450);
            this.Controls.Add(this.button_shift);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_reverseTilemap);
            this.Controls.Add(this.button_view);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.pictureBox_kongFamily);
            this.Name = "KongFamilyViewer";
            this.Text = "KongFamilyViewer";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_kongFamily)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_kongFamily;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button_view;
        private System.Windows.Forms.Button button_reverseTilemap;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button_shift;
    }
}