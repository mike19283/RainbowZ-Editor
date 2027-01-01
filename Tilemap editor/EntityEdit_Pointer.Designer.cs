namespace Tilemap_editor
{
    partial class EntityEdit_Pointer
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
            this.numericUpDown_pointer = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.button_write = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pointer)).BeginInit();
            this.SuspendLayout();
            // 
            // numericUpDown_pointer
            // 
            this.numericUpDown_pointer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_pointer.Hexadecimal = true;
            this.numericUpDown_pointer.Location = new System.Drawing.Point(12, 54);
            this.numericUpDown_pointer.Name = "numericUpDown_pointer";
            this.numericUpDown_pointer.Size = new System.Drawing.Size(120, 29);
            this.numericUpDown_pointer.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Object Map Pointer";
            // 
            // button_write
            // 
            this.button_write.Location = new System.Drawing.Point(187, 54);
            this.button_write.Name = "button_write";
            this.button_write.Size = new System.Drawing.Size(75, 29);
            this.button_write.TabIndex = 2;
            this.button_write.Text = "Write";
            this.button_write.UseVisualStyleBackColor = true;
            this.button_write.Click += new System.EventHandler(this.button_write_Click);
            // 
            // EntityEdit_Pointer
            // 
            this.AcceptButton = this.button_write;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(294, 116);
            this.Controls.Add(this.button_write);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown_pointer);
            this.Name = "EntityEdit_Pointer";
            this.Text = "EntityEdit_Pointer";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pointer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numericUpDown_pointer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_write;
    }
}