namespace Tilemap_editor
{
    partial class CrocPointEdit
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
            this.label1 = new System.Windows.Forms.Label();
            this.listBox_crocPointsOG = new System.Windows.Forms.ListBox();
            this.numericUpDown_x = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_y = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label_address = new System.Windows.Forms.Label();
            this.button_apply = new System.Windows.Forms.Button();
            this.listBox_crocPointsNew = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox_loop = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton_r = new System.Windows.Forms.RadioButton();
            this.radioButton_l = new System.Windows.Forms.RadioButton();
            this.radioButton_d = new System.Windows.Forms.RadioButton();
            this.radioButton_u = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown_activation = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDown_loopTo = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDown_activation2 = new System.Windows.Forms.NumericUpDown();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton_r2 = new System.Windows.Forms.RadioButton();
            this.radioButton_l2 = new System.Windows.Forms.RadioButton();
            this.radioButton_d2 = new System.Windows.Forms.RadioButton();
            this.radioButton_u2 = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_x)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_y)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_activation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_loopTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_activation2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(62, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Old";
            // 
            // listBox_crocPointsOG
            // 
            this.listBox_crocPointsOG.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_crocPointsOG.FormattingEnabled = true;
            this.listBox_crocPointsOG.ItemHeight = 24;
            this.listBox_crocPointsOG.Location = new System.Drawing.Point(0, 36);
            this.listBox_crocPointsOG.Name = "listBox_crocPointsOG";
            this.listBox_crocPointsOG.Size = new System.Drawing.Size(162, 316);
            this.listBox_crocPointsOG.TabIndex = 1;
            // 
            // numericUpDown_x
            // 
            this.numericUpDown_x.Hexadecimal = true;
            this.numericUpDown_x.Location = new System.Drawing.Point(183, 52);
            this.numericUpDown_x.Maximum = new decimal(new int[] {
            65635,
            0,
            0,
            0});
            this.numericUpDown_x.Name = "numericUpDown_x";
            this.numericUpDown_x.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown_x.TabIndex = 2;
            // 
            // numericUpDown_y
            // 
            this.numericUpDown_y.Hexadecimal = true;
            this.numericUpDown_y.Location = new System.Drawing.Point(183, 94);
            this.numericUpDown_y.Maximum = new decimal(new int[] {
            65635,
            0,
            0,
            0});
            this.numericUpDown_y.Name = "numericUpDown_y";
            this.numericUpDown_y.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown_y.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(235, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "X";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(235, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Y";
            // 
            // label_address
            // 
            this.label_address.AutoSize = true;
            this.label_address.Location = new System.Drawing.Point(183, 19);
            this.label_address.Name = "label_address";
            this.label_address.Size = new System.Drawing.Size(35, 13);
            this.label_address.TabIndex = 6;
            this.label_address.Text = "label4";
            // 
            // button_apply
            // 
            this.button_apply.Location = new System.Drawing.Point(205, 322);
            this.button_apply.Name = "button_apply";
            this.button_apply.Size = new System.Drawing.Size(75, 23);
            this.button_apply.TabIndex = 7;
            this.button_apply.Text = "Apply";
            this.button_apply.UseVisualStyleBackColor = true;
            this.button_apply.Click += new System.EventHandler(this.button_apply_Click);
            // 
            // listBox_crocPointsNew
            // 
            this.listBox_crocPointsNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_crocPointsNew.FormattingEnabled = true;
            this.listBox_crocPointsNew.ItemHeight = 24;
            this.listBox_crocPointsNew.Location = new System.Drawing.Point(323, 36);
            this.listBox_crocPointsNew.Name = "listBox_crocPointsNew";
            this.listBox_crocPointsNew.Size = new System.Drawing.Size(162, 316);
            this.listBox_crocPointsNew.TabIndex = 9;
            this.listBox_crocPointsNew.SelectedIndexChanged += new System.EventHandler(this.listBox_crocPointsNew_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(385, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 24);
            this.label4.TabIndex = 8;
            this.label4.Text = "New";
            // 
            // checkBox_loop
            // 
            this.checkBox_loop.AutoSize = true;
            this.checkBox_loop.Location = new System.Drawing.Point(168, 296);
            this.checkBox_loop.Name = "checkBox_loop";
            this.checkBox_loop.Size = new System.Drawing.Size(50, 17);
            this.checkBox_loop.TabIndex = 10;
            this.checkBox_loop.Text = "Loop";
            this.checkBox_loop.UseVisualStyleBackColor = true;
            this.checkBox_loop.CheckedChanged += new System.EventHandler(this.checkBox_loop_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton_r);
            this.groupBox1.Controls.Add(this.radioButton_l);
            this.groupBox1.Controls.Add(this.radioButton_d);
            this.groupBox1.Controls.Add(this.radioButton_u);
            this.groupBox1.Location = new System.Drawing.Point(168, 120);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(149, 45);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Activate";
            // 
            // radioButton_r
            // 
            this.radioButton_r.AutoSize = true;
            this.radioButton_r.Location = new System.Drawing.Point(116, 22);
            this.radioButton_r.Name = "radioButton_r";
            this.radioButton_r.Size = new System.Drawing.Size(33, 17);
            this.radioButton_r.TabIndex = 3;
            this.radioButton_r.TabStop = true;
            this.radioButton_r.Text = "R";
            this.radioButton_r.UseVisualStyleBackColor = true;
            // 
            // radioButton_l
            // 
            this.radioButton_l.AutoSize = true;
            this.radioButton_l.Location = new System.Drawing.Point(81, 22);
            this.radioButton_l.Name = "radioButton_l";
            this.radioButton_l.Size = new System.Drawing.Size(31, 17);
            this.radioButton_l.TabIndex = 2;
            this.radioButton_l.TabStop = true;
            this.radioButton_l.Text = "L";
            this.radioButton_l.UseVisualStyleBackColor = true;
            // 
            // radioButton_d
            // 
            this.radioButton_d.AutoSize = true;
            this.radioButton_d.Location = new System.Drawing.Point(42, 22);
            this.radioButton_d.Name = "radioButton_d";
            this.radioButton_d.Size = new System.Drawing.Size(33, 17);
            this.radioButton_d.TabIndex = 1;
            this.radioButton_d.TabStop = true;
            this.radioButton_d.Text = "D";
            this.radioButton_d.UseVisualStyleBackColor = true;
            // 
            // radioButton_u
            // 
            this.radioButton_u.AutoSize = true;
            this.radioButton_u.Location = new System.Drawing.Point(7, 22);
            this.radioButton_u.Name = "radioButton_u";
            this.radioButton_u.Size = new System.Drawing.Size(33, 17);
            this.radioButton_u.TabIndex = 0;
            this.radioButton_u.TabStop = true;
            this.radioButton_u.Text = "U";
            this.radioButton_u.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(207, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Activation";
            // 
            // numericUpDown_activation
            // 
            this.numericUpDown_activation.Hexadecimal = true;
            this.numericUpDown_activation.Location = new System.Drawing.Point(183, 183);
            this.numericUpDown_activation.Maximum = new decimal(new int[] {
            65635,
            0,
            0,
            0});
            this.numericUpDown_activation.Name = "numericUpDown_activation";
            this.numericUpDown_activation.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown_activation.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(235, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Loop to";
            // 
            // numericUpDown_loopTo
            // 
            this.numericUpDown_loopTo.Hexadecimal = true;
            this.numericUpDown_loopTo.Location = new System.Drawing.Point(238, 296);
            this.numericUpDown_loopTo.Maximum = new decimal(new int[] {
            65635,
            0,
            0,
            0});
            this.numericUpDown_loopTo.Name = "numericUpDown_loopTo";
            this.numericUpDown_loopTo.Size = new System.Drawing.Size(65, 20);
            this.numericUpDown_loopTo.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(207, 257);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 13);
            this.label7.TabIndex = 18;
            this.label7.Text = "Activation2";
            // 
            // numericUpDown_activation2
            // 
            this.numericUpDown_activation2.Hexadecimal = true;
            this.numericUpDown_activation2.Location = new System.Drawing.Point(183, 272);
            this.numericUpDown_activation2.Maximum = new decimal(new int[] {
            65635,
            0,
            0,
            0});
            this.numericUpDown_activation2.Name = "numericUpDown_activation2";
            this.numericUpDown_activation2.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown_activation2.TabIndex = 17;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButton_r2);
            this.groupBox2.Controls.Add(this.radioButton_l2);
            this.groupBox2.Controls.Add(this.radioButton_d2);
            this.groupBox2.Controls.Add(this.radioButton_u2);
            this.groupBox2.Location = new System.Drawing.Point(168, 209);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(149, 45);
            this.groupBox2.TabIndex = 16;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Activate";
            // 
            // radioButton1
            // 
            this.radioButton_r2.AutoSize = true;
            this.radioButton_r2.Location = new System.Drawing.Point(116, 22);
            this.radioButton_r2.Name = "radioButton1";
            this.radioButton_r2.Size = new System.Drawing.Size(33, 17);
            this.radioButton_r2.TabIndex = 3;
            this.radioButton_r2.TabStop = true;
            this.radioButton_r2.Text = "R";
            this.radioButton_r2.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton_l2.AutoSize = true;
            this.radioButton_l2.Location = new System.Drawing.Point(81, 22);
            this.radioButton_l2.Name = "radioButton2";
            this.radioButton_l2.Size = new System.Drawing.Size(31, 17);
            this.radioButton_l2.TabIndex = 2;
            this.radioButton_l2.TabStop = true;
            this.radioButton_l2.Text = "L";
            this.radioButton_l2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            this.radioButton_d2.AutoSize = true;
            this.radioButton_d2.Location = new System.Drawing.Point(42, 22);
            this.radioButton_d2.Name = "radioButton3";
            this.radioButton_d2.Size = new System.Drawing.Size(33, 17);
            this.radioButton_d2.TabIndex = 1;
            this.radioButton_d2.TabStop = true;
            this.radioButton_d2.Text = "D";
            this.radioButton_d2.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            this.radioButton_u2.AutoSize = true;
            this.radioButton_u2.Location = new System.Drawing.Point(7, 22);
            this.radioButton_u2.Name = "radioButton4";
            this.radioButton_u2.Size = new System.Drawing.Size(33, 17);
            this.radioButton_u2.TabIndex = 0;
            this.radioButton_u2.TabStop = true;
            this.radioButton_u2.Text = "U";
            this.radioButton_u2.UseVisualStyleBackColor = true;
            // 
            // CrocPointEdit
            // 
            this.AcceptButton = this.button_apply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(496, 358);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.numericUpDown_activation2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.numericUpDown_loopTo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.numericUpDown_activation);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.checkBox_loop);
            this.Controls.Add(this.listBox_crocPointsNew);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button_apply);
            this.Controls.Add(this.label_address);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDown_y);
            this.Controls.Add(this.numericUpDown_x);
            this.Controls.Add(this.listBox_crocPointsOG);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "CrocPointEdit";
            this.Text = "CrocPointEdit";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_x)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_y)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_activation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_loopTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_activation2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBox_crocPointsOG;
        private System.Windows.Forms.NumericUpDown numericUpDown_x;
        private System.Windows.Forms.NumericUpDown numericUpDown_y;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label_address;
        private System.Windows.Forms.Button button_apply;
        private System.Windows.Forms.ListBox listBox_crocPointsNew;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox_loop;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton_r;
        private System.Windows.Forms.RadioButton radioButton_l;
        private System.Windows.Forms.RadioButton radioButton_d;
        private System.Windows.Forms.RadioButton radioButton_u;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDown_activation;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDown_loopTo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDown_activation2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButton_r2;
        private System.Windows.Forms.RadioButton radioButton_l2;
        private System.Windows.Forms.RadioButton radioButton_d2;
        private System.Windows.Forms.RadioButton radioButton_u2;
    }
}