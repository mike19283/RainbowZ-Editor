namespace Tilemap_editor
{
    partial class RelatedLevelPicker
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
            this.listBox_relatedLevel = new System.Windows.Forms.ListBox();
            this.button_select = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox_relatedLevel
            // 
            this.listBox_relatedLevel.Dock = System.Windows.Forms.DockStyle.Left;
            this.listBox_relatedLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_relatedLevel.FormattingEnabled = true;
            this.listBox_relatedLevel.ItemHeight = 20;
            this.listBox_relatedLevel.Location = new System.Drawing.Point(0, 0);
            this.listBox_relatedLevel.Name = "listBox_relatedLevel";
            this.listBox_relatedLevel.Size = new System.Drawing.Size(380, 264);
            this.listBox_relatedLevel.TabIndex = 0;
            this.listBox_relatedLevel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_relatedLevel_MouseDown);
            // 
            // button_select
            // 
            this.button_select.Location = new System.Drawing.Point(402, 120);
            this.button_select.Name = "button_select";
            this.button_select.Size = new System.Drawing.Size(75, 23);
            this.button_select.TabIndex = 1;
            this.button_select.Text = "Select";
            this.button_select.UseVisualStyleBackColor = true;
            this.button_select.Click += new System.EventHandler(this.button_select_Click);
            // 
            // RelatedLevelPicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(502, 264);
            this.Controls.Add(this.button_select);
            this.Controls.Add(this.listBox_relatedLevel);
            this.Name = "RelatedLevelPicker";
            this.Text = "RelatedLevelPicker";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_relatedLevel;
        private System.Windows.Forms.Button button_select;
    }
}