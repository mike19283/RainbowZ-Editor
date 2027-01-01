namespace Tilemap_editor
{
    partial class ExitSelect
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
            this.listBox_3e = new System.Windows.Forms.ListBox();
            this.button_select = new System.Windows.Forms.Button();
            this.button_3eLoad = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.numericUpDown_3e = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_3e)).BeginInit();
            this.SuspendLayout();
            // 
            // listBox_3e
            // 
            this.listBox_3e.FormattingEnabled = true;
            this.listBox_3e.Location = new System.Drawing.Point(12, 12);
            this.listBox_3e.Name = "listBox_3e";
            this.listBox_3e.Size = new System.Drawing.Size(231, 251);
            this.listBox_3e.TabIndex = 0;
            this.listBox_3e.SelectedIndexChanged += new System.EventHandler(this.listBox_3e_SelectedIndexChanged);
            // 
            // button_select
            // 
            this.button_select.Location = new System.Drawing.Point(271, 159);
            this.button_select.Name = "button_select";
            this.button_select.Size = new System.Drawing.Size(75, 23);
            this.button_select.TabIndex = 1;
            this.button_select.Text = "Select";
            this.button_select.UseVisualStyleBackColor = true;
            this.button_select.Click += new System.EventHandler(this.button_select_Click);
            // 
            // button_3eLoad
            // 
            this.button_3eLoad.Location = new System.Drawing.Point(271, 85);
            this.button_3eLoad.Name = "button_3eLoad";
            this.button_3eLoad.Size = new System.Drawing.Size(75, 23);
            this.button_3eLoad.TabIndex = 45;
            this.button_3eLoad.Text = "Load";
            this.button_3eLoad.UseVisualStyleBackColor = true;
            this.button_3eLoad.Click += new System.EventHandler(this.button_3eLoad_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(268, 18);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(60, 13);
            this.label13.TabIndex = 44;
            this.label13.Text = "Level code";
            // 
            // numericUpDown_3e
            // 
            this.numericUpDown_3e.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_3e.Hexadecimal = true;
            this.numericUpDown_3e.Location = new System.Drawing.Point(271, 34);
            this.numericUpDown_3e.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_3e.Name = "numericUpDown_3e";
            this.numericUpDown_3e.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_3e.TabIndex = 43;
            // 
            // ExitSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 270);
            this.Controls.Add(this.button_3eLoad);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.numericUpDown_3e);
            this.Controls.Add(this.button_select);
            this.Controls.Add(this.listBox_3e);
            this.Name = "ExitSelect";
            this.Text = "ExitSelect";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_3e)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_3e;
        private System.Windows.Forms.Button button_select;
        private System.Windows.Forms.Button button_3eLoad;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numericUpDown_3e;
    }
}