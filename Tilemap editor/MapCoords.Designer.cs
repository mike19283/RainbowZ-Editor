namespace Tilemap_editor
{
    partial class MapCoords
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
            this.numericUpDown_x = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown_y = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDown_z = new System.Windows.Forms.NumericUpDown();
            this.button_set = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDown_levelCode = new System.Windows.Forms.NumericUpDown();
            this.button_load = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_x)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_z)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_levelCode)).BeginInit();
            this.SuspendLayout();
            // 
            // numericUpDown_x
            // 
            this.numericUpDown_x.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_x.Hexadecimal = true;
            this.numericUpDown_x.Location = new System.Drawing.Point(25, 107);
            this.numericUpDown_x.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_x.Name = "numericUpDown_x";
            this.numericUpDown_x.Size = new System.Drawing.Size(120, 29);
            this.numericUpDown_x.TabIndex = 0;
            this.numericUpDown_x.Click += new System.EventHandler(this.numericUpDown_levelCode_Click2);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(78, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "X";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(228, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Y";
            // 
            // numericUpDown_y
            // 
            this.numericUpDown_y.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_y.Hexadecimal = true;
            this.numericUpDown_y.Location = new System.Drawing.Point(178, 107);
            this.numericUpDown_y.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_y.Name = "numericUpDown_y";
            this.numericUpDown_y.Size = new System.Drawing.Size(120, 29);
            this.numericUpDown_y.TabIndex = 2;
            this.numericUpDown_y.Click += new System.EventHandler(this.numericUpDown_levelCode_Click2);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(387, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Z";
            // 
            // numericUpDown_z
            // 
            this.numericUpDown_z.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_z.Hexadecimal = true;
            this.numericUpDown_z.Location = new System.Drawing.Point(336, 107);
            this.numericUpDown_z.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_z.Name = "numericUpDown_z";
            this.numericUpDown_z.Size = new System.Drawing.Size(120, 29);
            this.numericUpDown_z.TabIndex = 4;
            this.numericUpDown_z.Click += new System.EventHandler(this.numericUpDown_levelCode_Click2);
            // 
            // button_set
            // 
            this.button_set.Location = new System.Drawing.Point(508, 107);
            this.button_set.Name = "button_set";
            this.button_set.Size = new System.Drawing.Size(75, 23);
            this.button_set.TabIndex = 6;
            this.button_set.Text = "Set";
            this.button_set.UseVisualStyleBackColor = true;
            this.button_set.Click += new System.EventHandler(this.button_set_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(60, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Code";
            // 
            // numericUpDown_levelCode
            // 
            this.numericUpDown_levelCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_levelCode.Hexadecimal = true;
            this.numericUpDown_levelCode.Location = new System.Drawing.Point(25, 44);
            this.numericUpDown_levelCode.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_levelCode.Name = "numericUpDown_levelCode";
            this.numericUpDown_levelCode.Size = new System.Drawing.Size(120, 29);
            this.numericUpDown_levelCode.TabIndex = 7;
            this.numericUpDown_levelCode.Click += new System.EventHandler(this.numericUpDown_levelCode_Click);
            this.numericUpDown_levelCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericUpDown_levelCode_KeyDown);
            // 
            // button_load
            // 
            this.button_load.Location = new System.Drawing.Point(178, 44);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(75, 23);
            this.button_load.TabIndex = 9;
            this.button_load.Text = "Load";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(508, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MapCoords
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 194);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_load);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numericUpDown_levelCode);
            this.Controls.Add(this.button_set);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numericUpDown_z);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDown_y);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown_x);
            this.Name = "MapCoords";
            this.Text = "MapCoords";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_x)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_z)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_levelCode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numericUpDown_x;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown_y;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown_z;
        private System.Windows.Forms.Button button_set;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDown_levelCode;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.Button button1;
    }
}