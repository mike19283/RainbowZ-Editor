namespace Tilemap_editor
{
    partial class OverworldEdit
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
            this.pictureBox_mapPreview = new System.Windows.Forms.PictureBox();
            this.button_loadImage = new System.Windows.Forms.Button();
            this.comboBox_overworld = new System.Windows.Forms.ComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.button_write = new System.Windows.Forms.Button();
            this.button_reloadROM = new System.Windows.Forms.Button();
            this.tabControl_editMode = new System.Windows.Forms.TabControl();
            this.tabPage_levels = new System.Windows.Forms.TabPage();
            this.listBox_3e = new System.Windows.Forms.ListBox();
            this.button_autoDirection = new System.Windows.Forms.Button();
            this.button_apply = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown_3e = new System.Windows.Forms.NumericUpDown();
            this.tabPage_paths = new System.Windows.Forms.TabPage();
            this.button_remove = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDown_z = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDown_y = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDown_x = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown_eRight = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.numericUpDown_eLeft = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.numericUpDown_eDown = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.numericUpDown_eUp = new System.Windows.Forms.NumericUpDown();
            this.button_addPath = new System.Windows.Forms.Button();
            this.button_pathApply = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown_pathsEnd = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDown_pathsStart = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDown_pathsClear = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.numericUpDown_right = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.numericUpDown_left = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.numericUpDown_down = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.numericUpDown_up = new System.Windows.Forms.NumericUpDown();
            this.button_pathsClear = new System.Windows.Forms.Button();
            this.listBox_paths = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_mapPreview)).BeginInit();
            this.tabControl_editMode.SuspendLayout();
            this.tabPage_levels.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_3e)).BeginInit();
            this.tabPage_paths.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_z)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_x)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pathsEnd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pathsStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pathsClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_right)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_left)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_down)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_up)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox_mapPreview
            // 
            this.pictureBox_mapPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_mapPreview.Location = new System.Drawing.Point(16, 40);
            this.pictureBox_mapPreview.Name = "pictureBox_mapPreview";
            this.pictureBox_mapPreview.Size = new System.Drawing.Size(256, 224);
            this.pictureBox_mapPreview.TabIndex = 0;
            this.pictureBox_mapPreview.TabStop = false;
            this.pictureBox_mapPreview.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox_mapPreview_MouseDown);
            this.pictureBox_mapPreview.MouseLeave += new System.EventHandler(this.pictureBox_mapPreview_MouseLeave);
            this.pictureBox_mapPreview.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox_mapPreview_MouseMove);
            this.pictureBox_mapPreview.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox_mapPreview_MouseUp);
            // 
            // button_loadImage
            // 
            this.button_loadImage.Location = new System.Drawing.Point(321, 326);
            this.button_loadImage.Name = "button_loadImage";
            this.button_loadImage.Size = new System.Drawing.Size(75, 23);
            this.button_loadImage.TabIndex = 11;
            this.button_loadImage.Text = "Load Image";
            this.button_loadImage.UseVisualStyleBackColor = true;
            this.button_loadImage.Click += new System.EventHandler(this.button_loadImage_Click);
            // 
            // comboBox_overworld
            // 
            this.comboBox_overworld.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_overworld.FormattingEnabled = true;
            this.comboBox_overworld.Items.AddRange(new object[] {
            "Main Overworld",
            "W1.1",
            "W1.2",
            "W2.1",
            "W2.2",
            "W4.1",
            "W4.2",
            "W5.1",
            "W5.2",
            "W6.1",
            "W6.2",
            "W3.1",
            "W3.2"});
            this.comboBox_overworld.Location = new System.Drawing.Point(18, 326);
            this.comboBox_overworld.Name = "comboBox_overworld";
            this.comboBox_overworld.Size = new System.Drawing.Size(284, 21);
            this.comboBox_overworld.TabIndex = 12;
            // 
            // button_write
            // 
            this.button_write.Location = new System.Drawing.Point(411, 324);
            this.button_write.Name = "button_write";
            this.button_write.Size = new System.Drawing.Size(75, 23);
            this.button_write.TabIndex = 43;
            this.button_write.Text = "Write";
            this.button_write.UseVisualStyleBackColor = true;
            this.button_write.Click += new System.EventHandler(this.button_write_Click);
            // 
            // button_reloadROM
            // 
            this.button_reloadROM.Location = new System.Drawing.Point(12, 12);
            this.button_reloadROM.Name = "button_reloadROM";
            this.button_reloadROM.Size = new System.Drawing.Size(75, 23);
            this.button_reloadROM.TabIndex = 59;
            this.button_reloadROM.Text = "Reload ROM";
            this.button_reloadROM.UseVisualStyleBackColor = true;
            this.button_reloadROM.Click += new System.EventHandler(this.button_reloadROM_Click);
            // 
            // tabControl_editMode
            // 
            this.tabControl_editMode.Controls.Add(this.tabPage_levels);
            this.tabControl_editMode.Controls.Add(this.tabPage_paths);
            this.tabControl_editMode.Location = new System.Drawing.Point(274, 12);
            this.tabControl_editMode.Name = "tabControl_editMode";
            this.tabControl_editMode.SelectedIndex = 0;
            this.tabControl_editMode.Size = new System.Drawing.Size(900, 300);
            this.tabControl_editMode.TabIndex = 61;
            this.tabControl_editMode.SelectedIndexChanged += new System.EventHandler(this.tabControl_editMode_SelectedIndexChanged);
            // 
            // tabPage_levels
            // 
            this.tabPage_levels.Controls.Add(this.listBox_3e);
            this.tabPage_levels.Controls.Add(this.button_autoDirection);
            this.tabPage_levels.Controls.Add(this.button_apply);
            this.tabPage_levels.Controls.Add(this.label1);
            this.tabPage_levels.Controls.Add(this.numericUpDown_3e);
            this.tabPage_levels.Location = new System.Drawing.Point(4, 22);
            this.tabPage_levels.Name = "tabPage_levels";
            this.tabPage_levels.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_levels.Size = new System.Drawing.Size(892, 274);
            this.tabPage_levels.TabIndex = 0;
            this.tabPage_levels.Text = "Levels";
            this.tabPage_levels.UseVisualStyleBackColor = true;
            // 
            // listBox_3e
            // 
            this.listBox_3e.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_3e.FormattingEnabled = true;
            this.listBox_3e.ItemHeight = 24;
            this.listBox_3e.Location = new System.Drawing.Point(7, 7);
            this.listBox_3e.Name = "listBox_3e";
            this.listBox_3e.Size = new System.Drawing.Size(239, 196);
            this.listBox_3e.TabIndex = 77;
            this.listBox_3e.SelectedIndexChanged += new System.EventHandler(this.listBox_3e_SelectedIndexChanged);
            // 
            // button_autoDirection
            // 
            this.button_autoDirection.Location = new System.Drawing.Point(263, 201);
            this.button_autoDirection.Name = "button_autoDirection";
            this.button_autoDirection.Size = new System.Drawing.Size(83, 23);
            this.button_autoDirection.TabIndex = 76;
            this.button_autoDirection.Text = "Auto Direction";
            this.button_autoDirection.UseVisualStyleBackColor = true;
            this.button_autoDirection.Click += new System.EventHandler(this.button_autoDirection_Click);
            // 
            // button_apply
            // 
            this.button_apply.Location = new System.Drawing.Point(361, 202);
            this.button_apply.Name = "button_apply";
            this.button_apply.Size = new System.Drawing.Size(75, 23);
            this.button_apply.TabIndex = 69;
            this.button_apply.Text = "Apply";
            this.button_apply.UseVisualStyleBackColor = true;
            this.button_apply.Click += new System.EventHandler(this.button_apply_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(268, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 60;
            this.label1.Text = "Level code";
            // 
            // numericUpDown_3e
            // 
            this.numericUpDown_3e.Enabled = false;
            this.numericUpDown_3e.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_3e.Hexadecimal = true;
            this.numericUpDown_3e.Location = new System.Drawing.Point(271, 16);
            this.numericUpDown_3e.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_3e.Name = "numericUpDown_3e";
            this.numericUpDown_3e.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_3e.TabIndex = 59;
            // 
            // tabPage_paths
            // 
            this.tabPage_paths.Controls.Add(this.button_remove);
            this.tabPage_paths.Controls.Add(this.label17);
            this.tabPage_paths.Controls.Add(this.label16);
            this.tabPage_paths.Controls.Add(this.label8);
            this.tabPage_paths.Controls.Add(this.numericUpDown_z);
            this.tabPage_paths.Controls.Add(this.label7);
            this.tabPage_paths.Controls.Add(this.numericUpDown_y);
            this.tabPage_paths.Controls.Add(this.label6);
            this.tabPage_paths.Controls.Add(this.numericUpDown_x);
            this.tabPage_paths.Controls.Add(this.label5);
            this.tabPage_paths.Controls.Add(this.numericUpDown_eRight);
            this.tabPage_paths.Controls.Add(this.label13);
            this.tabPage_paths.Controls.Add(this.numericUpDown_eLeft);
            this.tabPage_paths.Controls.Add(this.label14);
            this.tabPage_paths.Controls.Add(this.numericUpDown_eDown);
            this.tabPage_paths.Controls.Add(this.label15);
            this.tabPage_paths.Controls.Add(this.numericUpDown_eUp);
            this.tabPage_paths.Controls.Add(this.button_addPath);
            this.tabPage_paths.Controls.Add(this.button_pathApply);
            this.tabPage_paths.Controls.Add(this.label2);
            this.tabPage_paths.Controls.Add(this.numericUpDown_pathsEnd);
            this.tabPage_paths.Controls.Add(this.label3);
            this.tabPage_paths.Controls.Add(this.numericUpDown_pathsStart);
            this.tabPage_paths.Controls.Add(this.label4);
            this.tabPage_paths.Controls.Add(this.numericUpDown_pathsClear);
            this.tabPage_paths.Controls.Add(this.label12);
            this.tabPage_paths.Controls.Add(this.numericUpDown_right);
            this.tabPage_paths.Controls.Add(this.label9);
            this.tabPage_paths.Controls.Add(this.numericUpDown_left);
            this.tabPage_paths.Controls.Add(this.label10);
            this.tabPage_paths.Controls.Add(this.numericUpDown_down);
            this.tabPage_paths.Controls.Add(this.label11);
            this.tabPage_paths.Controls.Add(this.numericUpDown_up);
            this.tabPage_paths.Controls.Add(this.button_pathsClear);
            this.tabPage_paths.Controls.Add(this.listBox_paths);
            this.tabPage_paths.Location = new System.Drawing.Point(4, 22);
            this.tabPage_paths.Name = "tabPage_paths";
            this.tabPage_paths.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_paths.Size = new System.Drawing.Size(892, 274);
            this.tabPage_paths.TabIndex = 1;
            this.tabPage_paths.Text = "Paths";
            this.tabPage_paths.UseVisualStyleBackColor = true;
            // 
            // button_remove
            // 
            this.button_remove.Location = new System.Drawing.Point(296, 234);
            this.button_remove.Name = "button_remove";
            this.button_remove.Size = new System.Drawing.Size(75, 23);
            this.button_remove.TabIndex = 101;
            this.button_remove.Text = "Remove";
            this.button_remove.UseVisualStyleBackColor = true;
            this.button_remove.Click += new System.EventHandler(this.button_remove_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(736, 19);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(45, 24);
            this.label17.TabIndex = 100;
            this.label17.Text = "End";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(555, 16);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(46, 24);
            this.label16.TabIndex = 99;
            this.label16.Text = "Start";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(584, 181);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(14, 13);
            this.label8.TabIndex = 98;
            this.label8.Text = "Z";
            // 
            // numericUpDown_z
            // 
            this.numericUpDown_z.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_z.Hexadecimal = true;
            this.numericUpDown_z.Location = new System.Drawing.Point(559, 194);
            this.numericUpDown_z.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_z.Name = "numericUpDown_z";
            this.numericUpDown_z.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_z.TabIndex = 97;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(584, 131);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(14, 13);
            this.label7.TabIndex = 96;
            this.label7.Text = "Y";
            // 
            // numericUpDown_y
            // 
            this.numericUpDown_y.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_y.Hexadecimal = true;
            this.numericUpDown_y.Location = new System.Drawing.Point(559, 147);
            this.numericUpDown_y.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_y.Name = "numericUpDown_y";
            this.numericUpDown_y.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_y.TabIndex = 95;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(584, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 13);
            this.label6.TabIndex = 94;
            this.label6.Text = "X";
            // 
            // numericUpDown_x
            // 
            this.numericUpDown_x.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_x.Hexadecimal = true;
            this.numericUpDown_x.Location = new System.Drawing.Point(559, 93);
            this.numericUpDown_x.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_x.Name = "numericUpDown_x";
            this.numericUpDown_x.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_x.TabIndex = 93;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(817, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 92;
            this.label5.Text = "Right";
            // 
            // numericUpDown_eRight
            // 
            this.numericUpDown_eRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_eRight.Hexadecimal = true;
            this.numericUpDown_eRight.Location = new System.Drawing.Point(796, 194);
            this.numericUpDown_eRight.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_eRight.Name = "numericUpDown_eRight";
            this.numericUpDown_eRight.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_eRight.TabIndex = 91;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(817, 131);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(25, 13);
            this.label13.TabIndex = 90;
            this.label13.Text = "Left";
            // 
            // numericUpDown_eLeft
            // 
            this.numericUpDown_eLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_eLeft.Hexadecimal = true;
            this.numericUpDown_eLeft.Location = new System.Drawing.Point(796, 147);
            this.numericUpDown_eLeft.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_eLeft.Name = "numericUpDown_eLeft";
            this.numericUpDown_eLeft.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_eLeft.TabIndex = 89;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(811, 75);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(35, 13);
            this.label14.TabIndex = 88;
            this.label14.Text = "Down";
            // 
            // numericUpDown_eDown
            // 
            this.numericUpDown_eDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_eDown.Hexadecimal = true;
            this.numericUpDown_eDown.Location = new System.Drawing.Point(796, 93);
            this.numericUpDown_eDown.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_eDown.Name = "numericUpDown_eDown";
            this.numericUpDown_eDown.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_eDown.TabIndex = 87;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(821, 27);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(21, 13);
            this.label15.TabIndex = 86;
            this.label15.Text = "Up";
            // 
            // numericUpDown_eUp
            // 
            this.numericUpDown_eUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_eUp.Hexadecimal = true;
            this.numericUpDown_eUp.Location = new System.Drawing.Point(796, 43);
            this.numericUpDown_eUp.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_eUp.Name = "numericUpDown_eUp";
            this.numericUpDown_eUp.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_eUp.TabIndex = 85;
            // 
            // button_addPath
            // 
            this.button_addPath.Location = new System.Drawing.Point(82, 234);
            this.button_addPath.Name = "button_addPath";
            this.button_addPath.Size = new System.Drawing.Size(75, 23);
            this.button_addPath.TabIndex = 84;
            this.button_addPath.Text = "Add";
            this.button_addPath.UseVisualStyleBackColor = true;
            this.button_addPath.Click += new System.EventHandler(this.button_addPath_Click);
            // 
            // button_pathApply
            // 
            this.button_pathApply.Location = new System.Drawing.Point(796, 245);
            this.button_pathApply.Name = "button_pathApply";
            this.button_pathApply.Size = new System.Drawing.Size(75, 23);
            this.button_pathApply.TabIndex = 83;
            this.button_pathApply.Text = "Apply";
            this.button_pathApply.UseVisualStyleBackColor = true;
            this.button_pathApply.Click += new System.EventHandler(this.button_pathApply_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(489, 155);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 82;
            this.label2.Text = "End";
            // 
            // numericUpDown_pathsEnd
            // 
            this.numericUpDown_pathsEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_pathsEnd.Hexadecimal = true;
            this.numericUpDown_pathsEnd.Location = new System.Drawing.Point(469, 170);
            this.numericUpDown_pathsEnd.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_pathsEnd.Name = "numericUpDown_pathsEnd";
            this.numericUpDown_pathsEnd.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_pathsEnd.TabIndex = 81;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(489, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 13);
            this.label3.TabIndex = 80;
            this.label3.Text = "Start";
            // 
            // numericUpDown_pathsStart
            // 
            this.numericUpDown_pathsStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_pathsStart.Hexadecimal = true;
            this.numericUpDown_pathsStart.Location = new System.Drawing.Point(469, 123);
            this.numericUpDown_pathsStart.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_pathsStart.Name = "numericUpDown_pathsStart";
            this.numericUpDown_pathsStart.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_pathsStart.TabIndex = 79;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(489, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 78;
            this.label4.Text = "Clear";
            // 
            // numericUpDown_pathsClear
            // 
            this.numericUpDown_pathsClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_pathsClear.Hexadecimal = true;
            this.numericUpDown_pathsClear.Location = new System.Drawing.Point(469, 69);
            this.numericUpDown_pathsClear.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_pathsClear.Name = "numericUpDown_pathsClear";
            this.numericUpDown_pathsClear.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_pathsClear.TabIndex = 77;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(667, 178);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(32, 13);
            this.label12.TabIndex = 76;
            this.label12.Text = "Right";
            // 
            // numericUpDown_right
            // 
            this.numericUpDown_right.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_right.Hexadecimal = true;
            this.numericUpDown_right.Location = new System.Drawing.Point(646, 194);
            this.numericUpDown_right.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_right.Name = "numericUpDown_right";
            this.numericUpDown_right.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_right.TabIndex = 75;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(667, 131);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(25, 13);
            this.label9.TabIndex = 74;
            this.label9.Text = "Left";
            // 
            // numericUpDown_left
            // 
            this.numericUpDown_left.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_left.Hexadecimal = true;
            this.numericUpDown_left.Location = new System.Drawing.Point(646, 147);
            this.numericUpDown_left.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_left.Name = "numericUpDown_left";
            this.numericUpDown_left.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_left.TabIndex = 73;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(661, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(35, 13);
            this.label10.TabIndex = 72;
            this.label10.Text = "Down";
            // 
            // numericUpDown_down
            // 
            this.numericUpDown_down.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_down.Hexadecimal = true;
            this.numericUpDown_down.Location = new System.Drawing.Point(646, 93);
            this.numericUpDown_down.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_down.Name = "numericUpDown_down";
            this.numericUpDown_down.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_down.TabIndex = 71;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(671, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(21, 13);
            this.label11.TabIndex = 70;
            this.label11.Text = "Up";
            // 
            // numericUpDown_up
            // 
            this.numericUpDown_up.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDown_up.Hexadecimal = true;
            this.numericUpDown_up.Location = new System.Drawing.Point(646, 43);
            this.numericUpDown_up.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_up.Name = "numericUpDown_up";
            this.numericUpDown_up.Size = new System.Drawing.Size(75, 29);
            this.numericUpDown_up.TabIndex = 69;
            // 
            // button_pathsClear
            // 
            this.button_pathsClear.Location = new System.Drawing.Point(469, 3);
            this.button_pathsClear.Name = "button_pathsClear";
            this.button_pathsClear.Size = new System.Drawing.Size(75, 23);
            this.button_pathsClear.TabIndex = 1;
            this.button_pathsClear.Text = "Clear All";
            this.button_pathsClear.UseVisualStyleBackColor = true;
            this.button_pathsClear.Click += new System.EventHandler(this.button_pathsClear_Click);
            // 
            // listBox_paths
            // 
            this.listBox_paths.FormattingEnabled = true;
            this.listBox_paths.Location = new System.Drawing.Point(3, 6);
            this.listBox_paths.Name = "listBox_paths";
            this.listBox_paths.Size = new System.Drawing.Size(446, 212);
            this.listBox_paths.TabIndex = 0;
            this.listBox_paths.SelectedIndexChanged += new System.EventHandler(this.listBox_paths_SelectedIndexChanged);
            // 
            // OverworldEdit
            // 
            this.AcceptButton = this.button_pathApply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 361);
            this.Controls.Add(this.tabControl_editMode);
            this.Controls.Add(this.button_reloadROM);
            this.Controls.Add(this.button_write);
            this.Controls.Add(this.comboBox_overworld);
            this.Controls.Add(this.button_loadImage);
            this.Controls.Add(this.pictureBox_mapPreview);
            this.Name = "OverworldEdit";
            this.Text = "OverworldEdit";
            this.Load += new System.EventHandler(this.OverworldEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_mapPreview)).EndInit();
            this.tabControl_editMode.ResumeLayout(false);
            this.tabPage_levels.ResumeLayout(false);
            this.tabPage_levels.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_3e)).EndInit();
            this.tabPage_paths.ResumeLayout(false);
            this.tabPage_paths.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_z)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_x)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_eUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pathsEnd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pathsStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pathsClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_right)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_left)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_down)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_up)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox_mapPreview;
        private System.Windows.Forms.Button button_loadImage;
        private System.Windows.Forms.ComboBox comboBox_overworld;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button button_write;
        private System.Windows.Forms.Button button_reloadROM;
        private System.Windows.Forms.TabControl tabControl_editMode;
        private System.Windows.Forms.TabPage tabPage_levels;
        private System.Windows.Forms.Button button_apply;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown_3e;
        private System.Windows.Forms.TabPage tabPage_paths;
        private System.Windows.Forms.Button button_autoDirection;
        private System.Windows.Forms.ListBox listBox_3e;
        private System.Windows.Forms.ListBox listBox_paths;
        private System.Windows.Forms.Button button_pathsClear;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown_pathsEnd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown_pathsStart;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDown_pathsClear;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numericUpDown_right;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numericUpDown_left;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown numericUpDown_down;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numericUpDown_up;
        private System.Windows.Forms.Button button_addPath;
        private System.Windows.Forms.Button button_pathApply;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDown_eRight;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numericUpDown_eLeft;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown numericUpDown_eDown;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown numericUpDown_eUp;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDown_z;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDown_y;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDown_x;
        private System.Windows.Forms.Button button_remove;
    }
}