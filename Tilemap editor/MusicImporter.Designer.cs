namespace Tilemap_editor
{
    partial class MusicImporter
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
            this.listBox_trackList = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label_offset = new System.Windows.Forms.Label();
            this.label_size = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_import = new System.Windows.Forms.Button();
            this.button_export = new System.Windows.Forms.Button();
            this.label_trackNumber = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.listBox_given = new System.Windows.Forms.ListBox();
            this.button_transfer = new System.Windows.Forms.Button();
            this.numericUpDown_beta = new System.Windows.Forms.NumericUpDown();
            this.button_beta = new System.Windows.Forms.Button();
            this.label_givenSize = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.listBox_waveforms = new System.Windows.Forms.ListBox();
            this.numericUpDown_waveform = new System.Windows.Forms.NumericUpDown();
            this.button_write = new System.Windows.Forms.Button();
            this.button_apply = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_beta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_waveform)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox_trackList
            // 
            this.listBox_trackList.Dock = System.Windows.Forms.DockStyle.Left;
            this.listBox_trackList.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_trackList.FormattingEnabled = true;
            this.listBox_trackList.ItemHeight = 24;
            this.listBox_trackList.Location = new System.Drawing.Point(0, 0);
            this.listBox_trackList.Name = "listBox_trackList";
            this.listBox_trackList.Size = new System.Drawing.Size(297, 529);
            this.listBox_trackList.TabIndex = 0;
            this.listBox_trackList.SelectedIndexChanged += new System.EventHandler(this.listBox_trackList_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(328, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Offset";
            // 
            // label_offset
            // 
            this.label_offset.AutoSize = true;
            this.label_offset.Location = new System.Drawing.Point(328, 92);
            this.label_offset.Name = "label_offset";
            this.label_offset.Size = new System.Drawing.Size(35, 13);
            this.label_offset.TabIndex = 2;
            this.label_offset.Text = "label2";
            // 
            // label_size
            // 
            this.label_size.AutoSize = true;
            this.label_size.Location = new System.Drawing.Point(304, 139);
            this.label_size.Name = "label_size";
            this.label_size.Size = new System.Drawing.Size(35, 13);
            this.label_size.TabIndex = 4;
            this.label_size.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(343, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Size";
            // 
            // button_import
            // 
            this.button_import.Location = new System.Drawing.Point(331, 159);
            this.button_import.Name = "button_import";
            this.button_import.Size = new System.Drawing.Size(75, 23);
            this.button_import.TabIndex = 5;
            this.button_import.Text = "Import";
            this.button_import.UseVisualStyleBackColor = true;
            this.button_import.Click += new System.EventHandler(this.button_import_Click);
            // 
            // button_export
            // 
            this.button_export.Location = new System.Drawing.Point(331, 188);
            this.button_export.Name = "button_export";
            this.button_export.Size = new System.Drawing.Size(75, 23);
            this.button_export.TabIndex = 6;
            this.button_export.Text = "Export";
            this.button_export.UseVisualStyleBackColor = true;
            this.button_export.Click += new System.EventHandler(this.button_export_Click);
            // 
            // label_trackNumber
            // 
            this.label_trackNumber.AutoSize = true;
            this.label_trackNumber.Location = new System.Drawing.Point(328, 39);
            this.label_trackNumber.Name = "label_trackNumber";
            this.label_trackNumber.Size = new System.Drawing.Size(35, 13);
            this.label_trackNumber.TabIndex = 8;
            this.label_trackNumber.Text = "label2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(328, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Track Number";
            // 
            // listBox_given
            // 
            this.listBox_given.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_given.FormattingEnabled = true;
            this.listBox_given.ItemHeight = 24;
            this.listBox_given.Location = new System.Drawing.Point(424, 0);
            this.listBox_given.Name = "listBox_given";
            this.listBox_given.Size = new System.Drawing.Size(600, 508);
            this.listBox_given.TabIndex = 9;
            this.listBox_given.SelectedIndexChanged += new System.EventHandler(this.listBox_given_SelectedIndexChanged);
            // 
            // button_transfer
            // 
            this.button_transfer.Location = new System.Drawing.Point(331, 217);
            this.button_transfer.Name = "button_transfer";
            this.button_transfer.Size = new System.Drawing.Size(75, 23);
            this.button_transfer.TabIndex = 10;
            this.button_transfer.Text = "Transfer";
            this.button_transfer.UseVisualStyleBackColor = true;
            this.button_transfer.Click += new System.EventHandler(this.button_transfer_Click);
            // 
            // numericUpDown_beta
            // 
            this.numericUpDown_beta.Hexadecimal = true;
            this.numericUpDown_beta.Location = new System.Drawing.Point(308, 249);
            this.numericUpDown_beta.Maximum = new decimal(new int[] {
            16777215,
            0,
            0,
            0});
            this.numericUpDown_beta.Name = "numericUpDown_beta";
            this.numericUpDown_beta.Size = new System.Drawing.Size(110, 20);
            this.numericUpDown_beta.TabIndex = 11;
            // 
            // button_beta
            // 
            this.button_beta.Location = new System.Drawing.Point(328, 277);
            this.button_beta.Name = "button_beta";
            this.button_beta.Size = new System.Drawing.Size(75, 23);
            this.button_beta.TabIndex = 12;
            this.button_beta.Text = "Beta";
            this.button_beta.UseVisualStyleBackColor = true;
            this.button_beta.Click += new System.EventHandler(this.button_beta_Click);
            // 
            // label_givenSize
            // 
            this.label_givenSize.AutoSize = true;
            this.label_givenSize.Location = new System.Drawing.Point(383, 139);
            this.label_givenSize.Name = "label_givenSize";
            this.label_givenSize.Size = new System.Drawing.Size(35, 13);
            this.label_givenSize.TabIndex = 13;
            this.label_givenSize.Text = "label2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(307, 316);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "Waveforms loaded:";
            // 
            // listBox_waveforms
            // 
            this.listBox_waveforms.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_waveforms.FormattingEnabled = true;
            this.listBox_waveforms.ItemHeight = 24;
            this.listBox_waveforms.Location = new System.Drawing.Point(310, 344);
            this.listBox_waveforms.Name = "listBox_waveforms";
            this.listBox_waveforms.Size = new System.Drawing.Size(108, 76);
            this.listBox_waveforms.TabIndex = 15;
            this.listBox_waveforms.SelectedIndexChanged += new System.EventHandler(this.listBox_waveforms_SelectedIndexChanged);
            // 
            // numericUpDown_waveform
            // 
            this.numericUpDown_waveform.Hexadecimal = true;
            this.numericUpDown_waveform.Location = new System.Drawing.Point(310, 434);
            this.numericUpDown_waveform.Maximum = new decimal(new int[] {
            65836,
            0,
            0,
            0});
            this.numericUpDown_waveform.Name = "numericUpDown_waveform";
            this.numericUpDown_waveform.Size = new System.Drawing.Size(108, 20);
            this.numericUpDown_waveform.TabIndex = 16;
            // 
            // button_write
            // 
            this.button_write.Location = new System.Drawing.Point(326, 494);
            this.button_write.Name = "button_write";
            this.button_write.Size = new System.Drawing.Size(75, 23);
            this.button_write.TabIndex = 17;
            this.button_write.Text = "Write";
            this.button_write.UseVisualStyleBackColor = true;
            this.button_write.Click += new System.EventHandler(this.button_write_Click);
            // 
            // button_apply
            // 
            this.button_apply.Location = new System.Drawing.Point(326, 460);
            this.button_apply.Name = "button_apply";
            this.button_apply.Size = new System.Drawing.Size(75, 23);
            this.button_apply.TabIndex = 18;
            this.button_apply.Text = "Apply";
            this.button_apply.UseVisualStyleBackColor = true;
            this.button_apply.Click += new System.EventHandler(this.button_apply_Click);
            // 
            // MusicImporter
            // 
            this.AcceptButton = this.button_apply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 529);
            this.Controls.Add(this.button_apply);
            this.Controls.Add(this.button_write);
            this.Controls.Add(this.numericUpDown_waveform);
            this.Controls.Add(this.listBox_waveforms);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_givenSize);
            this.Controls.Add(this.button_beta);
            this.Controls.Add(this.numericUpDown_beta);
            this.Controls.Add(this.button_transfer);
            this.Controls.Add(this.listBox_given);
            this.Controls.Add(this.label_trackNumber);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button_export);
            this.Controls.Add(this.button_import);
            this.Controls.Add(this.label_size);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label_offset);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox_trackList);
            this.Name = "MusicImporter";
            this.Text = "MusicImporter";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_beta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_waveform)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_trackList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_offset;
        private System.Windows.Forms.Label label_size;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_import;
        private System.Windows.Forms.Button button_export;
        private System.Windows.Forms.Label label_trackNumber;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox listBox_given;
        private System.Windows.Forms.Button button_transfer;
        private System.Windows.Forms.NumericUpDown numericUpDown_beta;
        private System.Windows.Forms.Button button_beta;
        private System.Windows.Forms.Label label_givenSize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBox_waveforms;
        private System.Windows.Forms.NumericUpDown numericUpDown_waveform;
        private System.Windows.Forms.Button button_write;
        private System.Windows.Forms.Button button_apply;
    }
}