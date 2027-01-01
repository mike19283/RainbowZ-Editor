namespace Tilemap_editor
{
    partial class ImageImporter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageImporter));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.downloadImageConverterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox_image = new System.Windows.Forms.PictureBox();
            this.comboBox_imageInfo = new System.Windows.Forms.ComboBox();
            this.button_load = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button_importAll = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_image)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(708, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.downloadImageConverterToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // downloadImageConverterToolStripMenuItem
            // 
            this.downloadImageConverterToolStripMenuItem.Name = "downloadImageConverterToolStripMenuItem";
            this.downloadImageConverterToolStripMenuItem.Size = new System.Drawing.Size(219, 22);
            this.downloadImageConverterToolStripMenuItem.Text = "Download Image Converter";
            this.downloadImageConverterToolStripMenuItem.Click += new System.EventHandler(this.downloadImageConverterToolStripMenuItem_Click);
            // 
            // pictureBox_image
            // 
            this.pictureBox_image.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_image.Location = new System.Drawing.Point(12, 27);
            this.pictureBox_image.Name = "pictureBox_image";
            this.pictureBox_image.Size = new System.Drawing.Size(256, 224);
            this.pictureBox_image.TabIndex = 1;
            this.pictureBox_image.TabStop = false;
            // 
            // comboBox_imageInfo
            // 
            this.comboBox_imageInfo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_imageInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_imageInfo.FormattingEnabled = true;
            this.comboBox_imageInfo.Location = new System.Drawing.Point(12, 277);
            this.comboBox_imageInfo.Name = "comboBox_imageInfo";
            this.comboBox_imageInfo.Size = new System.Drawing.Size(684, 33);
            this.comboBox_imageInfo.TabIndex = 2;
            this.comboBox_imageInfo.SelectedIndexChanged += new System.EventHandler(this.comboBox_imageInfo_SelectedIndexChanged);
            // 
            // button_load
            // 
            this.button_load.Location = new System.Drawing.Point(309, 228);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(75, 23);
            this.button_load.TabIndex = 3;
            this.button_load.Text = "Load";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(296, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(354, 140);
            this.label1.TabIndex = 4;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // button_importAll
            // 
            this.button_importAll.Location = new System.Drawing.Point(621, 228);
            this.button_importAll.Name = "button_importAll";
            this.button_importAll.Size = new System.Drawing.Size(75, 23);
            this.button_importAll.TabIndex = 5;
            this.button_importAll.Text = "Import All";
            this.button_importAll.UseVisualStyleBackColor = true;
            this.button_importAll.Click += new System.EventHandler(this.button_importAll_Click);
            // 
            // ImageImporter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(708, 322);
            this.Controls.Add(this.button_importAll);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_load);
            this.Controls.Add(this.comboBox_imageInfo);
            this.Controls.Add(this.pictureBox_image);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ImageImporter";
            this.Text = "ImageImporter";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_image)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem downloadImageConverterToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox_image;
        private System.Windows.Forms.ComboBox comboBox_imageInfo;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_importAll;
    }
}