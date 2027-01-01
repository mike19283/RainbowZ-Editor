namespace Tilemap_editor
{
    partial class TypeSelect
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
            this.components = new System.ComponentModel.Container();
            this.listBox_typeSelect = new System.Windows.Forms.ListBox();
            this.pictureBox_type = new System.Windows.Forms.PictureBox();
            this.button_confirm = new System.Windows.Forms.Button();
            this.checkBoxcheckVRAM = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton_camera = new System.Windows.Forms.RadioButton();
            this.radioButton_player = new System.Windows.Forms.RadioButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_type)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox_typeSelect
            // 
            this.listBox_typeSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_typeSelect.FormattingEnabled = true;
            this.listBox_typeSelect.ItemHeight = 24;
            this.listBox_typeSelect.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "a",
            "b",
            "c",
            "d",
            "e",
            "f",
            "10"});
            this.listBox_typeSelect.Location = new System.Drawing.Point(12, 12);
            this.listBox_typeSelect.Name = "listBox_typeSelect";
            this.listBox_typeSelect.Size = new System.Drawing.Size(120, 412);
            this.listBox_typeSelect.TabIndex = 0;
            this.listBox_typeSelect.SelectedIndexChanged += new System.EventHandler(this.listBox_typeSelect_SelectedIndexChanged);
            // 
            // pictureBox_type
            // 
            this.pictureBox_type.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_type.Location = new System.Drawing.Point(176, 40);
            this.pictureBox_type.Name = "pictureBox_type";
            this.pictureBox_type.Size = new System.Drawing.Size(512, 512);
            this.pictureBox_type.TabIndex = 1;
            this.pictureBox_type.TabStop = false;
            // 
            // button_confirm
            // 
            this.button_confirm.Location = new System.Drawing.Point(57, 450);
            this.button_confirm.Name = "button_confirm";
            this.button_confirm.Size = new System.Drawing.Size(75, 23);
            this.button_confirm.TabIndex = 2;
            this.button_confirm.Text = "Confirm";
            this.button_confirm.UseVisualStyleBackColor = true;
            this.button_confirm.Click += new System.EventHandler(this.button_confirm_Click);
            // 
            // checkBoxcheckVRAM
            // 
            this.checkBoxcheckVRAM.AutoSize = true;
            this.checkBoxcheckVRAM.Location = new System.Drawing.Point(193, 12);
            this.checkBoxcheckVRAM.Name = "checkBoxcheckVRAM";
            this.checkBoxcheckVRAM.Size = new System.Drawing.Size(134, 17);
            this.checkBoxcheckVRAM.TabIndex = 4;
            this.checkBoxcheckVRAM.Text = "Checks vram+reserves";
            this.checkBoxcheckVRAM.UseVisualStyleBackColor = true;
            this.checkBoxcheckVRAM.CheckedChanged += new System.EventHandler(this.checkBoxcheckVRAM_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton_player);
            this.groupBox1.Controls.Add(this.radioButton_camera);
            this.groupBox1.Location = new System.Drawing.Point(437, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(283, 31);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Position";
            // 
            // radioButton_camera
            // 
            this.radioButton_camera.AutoSize = true;
            this.radioButton_camera.Location = new System.Drawing.Point(18, 13);
            this.radioButton_camera.Name = "radioButton_camera";
            this.radioButton_camera.Size = new System.Drawing.Size(76, 17);
            this.radioButton_camera.TabIndex = 0;
            this.radioButton_camera.TabStop = true;
            this.radioButton_camera.Text = "By Camera";
            this.toolTip1.SetToolTip(this.radioButton_camera, "Exact");
            this.radioButton_camera.UseVisualStyleBackColor = true;
            this.radioButton_camera.CheckedChanged += new System.EventHandler(this.radioButton_camera_CheckedChanged);
            // 
            // radioButton_player
            // 
            this.radioButton_player.AutoSize = true;
            this.radioButton_player.Location = new System.Drawing.Point(172, 10);
            this.radioButton_player.Name = "radioButton_player";
            this.radioButton_player.Size = new System.Drawing.Size(69, 17);
            this.radioButton_player.TabIndex = 1;
            this.radioButton_player.TabStop = true;
            this.radioButton_player.Text = "By Player";
            this.toolTip1.SetToolTip(this.radioButton_player, "Approximate");
            this.radioButton_player.UseVisualStyleBackColor = true;
            this.radioButton_player.CheckedChanged += new System.EventHandler(this.radioButton_player_CheckedChanged);
            // 
            // TypeSelect
            // 
            this.AcceptButton = this.button_confirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 593);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.checkBoxcheckVRAM);
            this.Controls.Add(this.button_confirm);
            this.Controls.Add(this.pictureBox_type);
            this.Controls.Add(this.listBox_typeSelect);
            this.Name = "TypeSelect";
            this.Text = "TypeSelect";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_type)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_typeSelect;
        private System.Windows.Forms.PictureBox pictureBox_type;
        private System.Windows.Forms.Button button_confirm;
        private System.Windows.Forms.CheckBox checkBoxcheckVRAM;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton_player;
        private System.Windows.Forms.RadioButton radioButton_camera;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}