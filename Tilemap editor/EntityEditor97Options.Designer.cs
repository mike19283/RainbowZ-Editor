namespace Tilemap_editor
{
    partial class EntityEditor97Options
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
            this.checkBox_yFlip = new System.Windows.Forms.CheckBox();
            this.checkBox_xFlip = new System.Windows.Forms.CheckBox();
            this.checkBox_priority2 = new System.Windows.Forms.CheckBox();
            this.checkBox_priority1 = new System.Windows.Forms.CheckBox();
            this.button_setOAM = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // checkBox_yFlip
            // 
            this.checkBox_yFlip.AutoSize = true;
            this.checkBox_yFlip.Location = new System.Drawing.Point(22, 23);
            this.checkBox_yFlip.Name = "checkBox_yFlip";
            this.checkBox_yFlip.Size = new System.Drawing.Size(49, 17);
            this.checkBox_yFlip.TabIndex = 0;
            this.checkBox_yFlip.Text = "Y flip";
            this.checkBox_yFlip.UseVisualStyleBackColor = true;
            // 
            // checkBox_xFlip
            // 
            this.checkBox_xFlip.AutoSize = true;
            this.checkBox_xFlip.Location = new System.Drawing.Point(87, 23);
            this.checkBox_xFlip.Name = "checkBox_xFlip";
            this.checkBox_xFlip.Size = new System.Drawing.Size(49, 17);
            this.checkBox_xFlip.TabIndex = 1;
            this.checkBox_xFlip.Text = "X flip";
            this.checkBox_xFlip.UseVisualStyleBackColor = true;
            // 
            // checkBox_priority2
            // 
            this.checkBox_priority2.AutoSize = true;
            this.checkBox_priority2.Location = new System.Drawing.Point(142, 23);
            this.checkBox_priority2.Name = "checkBox_priority2";
            this.checkBox_priority2.Size = new System.Drawing.Size(66, 17);
            this.checkBox_priority2.TabIndex = 2;
            this.checkBox_priority2.Text = "Priority 2";
            this.checkBox_priority2.UseVisualStyleBackColor = true;
            // 
            // checkBox_priority1
            // 
            this.checkBox_priority1.AutoSize = true;
            this.checkBox_priority1.Location = new System.Drawing.Point(214, 23);
            this.checkBox_priority1.Name = "checkBox_priority1";
            this.checkBox_priority1.Size = new System.Drawing.Size(66, 17);
            this.checkBox_priority1.TabIndex = 3;
            this.checkBox_priority1.Text = "Priority 1";
            this.checkBox_priority1.UseVisualStyleBackColor = true;
            // 
            // button_setOAM
            // 
            this.button_setOAM.Location = new System.Drawing.Point(100, 46);
            this.button_setOAM.Name = "button_setOAM";
            this.button_setOAM.Size = new System.Drawing.Size(75, 23);
            this.button_setOAM.TabIndex = 4;
            this.button_setOAM.Text = "Set";
            this.button_setOAM.UseVisualStyleBackColor = true;
            this.button_setOAM.Click += new System.EventHandler(this.button_setOAM_Click);
            // 
            // EntityEditor97Options
            // 
            this.AcceptButton = this.button_setOAM;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 75);
            this.Controls.Add(this.button_setOAM);
            this.Controls.Add(this.checkBox_priority1);
            this.Controls.Add(this.checkBox_priority2);
            this.Controls.Add(this.checkBox_xFlip);
            this.Controls.Add(this.checkBox_yFlip);
            this.Name = "EntityEditor97Options";
            this.Text = "EntityEditor97Options";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBox_yFlip;
        private System.Windows.Forms.CheckBox checkBox_xFlip;
        private System.Windows.Forms.CheckBox checkBox_priority2;
        private System.Windows.Forms.CheckBox checkBox_priority1;
        private System.Windows.Forms.Button button_setOAM;
    }
}