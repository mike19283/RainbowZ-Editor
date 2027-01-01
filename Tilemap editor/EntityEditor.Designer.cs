
namespace Tilemap_editor
{
    partial class EntityEditor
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
            this.toolTip_hover = new System.Windows.Forms.ToolTip(this.components);
            this.tabControl_type = new System.Windows.Forms.TabControl();
            this.tabPage_all = new System.Windows.Forms.TabPage();
            this.button_3e = new System.Windows.Forms.Button();
            this.pictureBox_entity = new System.Windows.Forms.PictureBox();
            this.label_address = new System.Windows.Forms.Label();
            this.listBox_history = new System.Windows.Forms.ListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button_search = new System.Windows.Forms.Button();
            this.numericUpDown_pointer = new System.Windows.Forms.NumericUpDown();
            this.button_apply = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDown_value3 = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDown_value2 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown_value1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown_key = new System.Windows.Forms.NumericUpDown();
            this.listBox_initCodes = new System.Windows.Forms.ListBox();
            this.tabPage_animalToken = new System.Windows.Forms.TabPage();
            this.button_writeToken = new System.Windows.Forms.Button();
            this.listBox_dest = new System.Windows.Forms.ListBox();
            this.button_token3eSelect = new System.Windows.Forms.Button();
            this.label_tokenDest = new System.Windows.Forms.Label();
            this.numericUpDown_tokenDest = new System.Windows.Forms.NumericUpDown();
            this.tabControl_type.SuspendLayout();
            this.tabPage_all.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_entity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pointer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_value3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_value2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_value1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_key)).BeginInit();
            this.tabPage_animalToken.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_tokenDest)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl_type
            // 
            this.tabControl_type.Controls.Add(this.tabPage_all);
            this.tabControl_type.Controls.Add(this.tabPage_animalToken);
            this.tabControl_type.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_type.Location = new System.Drawing.Point(0, 0);
            this.tabControl_type.Name = "tabControl_type";
            this.tabControl_type.SelectedIndex = 0;
            this.tabControl_type.Size = new System.Drawing.Size(674, 643);
            this.tabControl_type.TabIndex = 18;
            this.tabControl_type.SelectedIndexChanged += new System.EventHandler(this.tabControl_type_SelectedIndexChanged);
            this.tabControl_type.Click += new System.EventHandler(this.tabControl_type_Click);
            // 
            // tabPage_all
            // 
            this.tabPage_all.Controls.Add(this.button_3e);
            this.tabPage_all.Controls.Add(this.pictureBox_entity);
            this.tabPage_all.Controls.Add(this.label_address);
            this.tabPage_all.Controls.Add(this.listBox_history);
            this.tabPage_all.Controls.Add(this.label6);
            this.tabPage_all.Controls.Add(this.button_search);
            this.tabPage_all.Controls.Add(this.numericUpDown_pointer);
            this.tabPage_all.Controls.Add(this.button_apply);
            this.tabPage_all.Controls.Add(this.label5);
            this.tabPage_all.Controls.Add(this.label4);
            this.tabPage_all.Controls.Add(this.numericUpDown_value3);
            this.tabPage_all.Controls.Add(this.label3);
            this.tabPage_all.Controls.Add(this.numericUpDown_value2);
            this.tabPage_all.Controls.Add(this.label2);
            this.tabPage_all.Controls.Add(this.numericUpDown_value1);
            this.tabPage_all.Controls.Add(this.label1);
            this.tabPage_all.Controls.Add(this.numericUpDown_key);
            this.tabPage_all.Controls.Add(this.listBox_initCodes);
            this.tabPage_all.Location = new System.Drawing.Point(4, 24);
            this.tabPage_all.Name = "tabPage_all";
            this.tabPage_all.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_all.Size = new System.Drawing.Size(666, 615);
            this.tabPage_all.TabIndex = 0;
            this.tabPage_all.Text = "All";
            this.tabPage_all.UseVisualStyleBackColor = true;
            // 
            // button_3e
            // 
            this.button_3e.Location = new System.Drawing.Point(633, 351);
            this.button_3e.Name = "button_3e";
            this.button_3e.Size = new System.Drawing.Size(32, 23);
            this.button_3e.TabIndex = 35;
            this.button_3e.Text = "3E";
            this.button_3e.UseVisualStyleBackColor = true;
            this.button_3e.Click += new System.EventHandler(this.button_3e_Click);
            // 
            // pictureBox_entity
            // 
            this.pictureBox_entity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox_entity.Location = new System.Drawing.Point(164, 19);
            this.pictureBox_entity.Name = "pictureBox_entity";
            this.pictureBox_entity.Size = new System.Drawing.Size(256, 224);
            this.pictureBox_entity.TabIndex = 34;
            this.pictureBox_entity.TabStop = false;
            // 
            // label_address
            // 
            this.label_address.AutoSize = true;
            this.label_address.Location = new System.Drawing.Point(524, 37);
            this.label_address.Name = "label_address";
            this.label_address.Size = new System.Drawing.Size(63, 15);
            this.label_address.TabIndex = 33;
            this.label_address.Text = "Address:";
            // 
            // listBox_history
            // 
            this.listBox_history.FormattingEnabled = true;
            this.listBox_history.ItemHeight = 15;
            this.listBox_history.Location = new System.Drawing.Point(513, 136);
            this.listBox_history.Name = "listBox_history";
            this.listBox_history.Size = new System.Drawing.Size(139, 139);
            this.listBox_history.TabIndex = 32;
            this.listBox_history.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBox_history_MouseDoubleClick);
            this.listBox_history.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_history_MouseDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(551, 118);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 15);
            this.label6.TabIndex = 31;
            this.label6.Text = "History";
            // 
            // button_search
            // 
            this.button_search.Location = new System.Drawing.Point(528, 87);
            this.button_search.Name = "button_search";
            this.button_search.Size = new System.Drawing.Size(87, 27);
            this.button_search.TabIndex = 30;
            this.button_search.Text = "Search";
            this.button_search.UseVisualStyleBackColor = true;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // numericUpDown_pointer
            // 
            this.numericUpDown_pointer.Hexadecimal = true;
            this.numericUpDown_pointer.Location = new System.Drawing.Point(513, 57);
            this.numericUpDown_pointer.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_pointer.Name = "numericUpDown_pointer";
            this.numericUpDown_pointer.Size = new System.Drawing.Size(140, 21);
            this.numericUpDown_pointer.TabIndex = 29;
            this.numericUpDown_pointer.Value = new decimal(new int[] {
            46099,
            0,
            0,
            0});
            // 
            // button_apply
            // 
            this.button_apply.Location = new System.Drawing.Point(528, 490);
            this.button_apply.Name = "button_apply";
            this.button_apply.Size = new System.Drawing.Size(87, 27);
            this.button_apply.TabIndex = 28;
            this.button_apply.Text = "Write";
            this.button_apply.UseVisualStyleBackColor = true;
            this.button_apply.Click += new System.EventHandler(this.button_apply_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(548, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 15);
            this.label5.TabIndex = 27;
            this.label5.Text = "Pointer";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(555, 433);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 15);
            this.label4.TabIndex = 26;
            this.label4.Text = "Value";
            // 
            // numericUpDown_value3
            // 
            this.numericUpDown_value3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDown_value3.Hexadecimal = true;
            this.numericUpDown_value3.Location = new System.Drawing.Point(513, 452);
            this.numericUpDown_value3.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_value3.Name = "numericUpDown_value3";
            this.numericUpDown_value3.Size = new System.Drawing.Size(140, 21);
            this.numericUpDown_value3.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(555, 385);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 15);
            this.label3.TabIndex = 24;
            this.label3.Text = "Value";
            // 
            // numericUpDown_value2
            // 
            this.numericUpDown_value2.Hexadecimal = true;
            this.numericUpDown_value2.Location = new System.Drawing.Point(513, 404);
            this.numericUpDown_value2.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_value2.Name = "numericUpDown_value2";
            this.numericUpDown_value2.Size = new System.Drawing.Size(140, 21);
            this.numericUpDown_value2.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(555, 332);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 15);
            this.label2.TabIndex = 22;
            this.label2.Text = "Value";
            // 
            // numericUpDown_value1
            // 
            this.numericUpDown_value1.Hexadecimal = true;
            this.numericUpDown_value1.Location = new System.Drawing.Point(513, 353);
            this.numericUpDown_value1.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_value1.Name = "numericUpDown_value1";
            this.numericUpDown_value1.Size = new System.Drawing.Size(114, 21);
            this.numericUpDown_value1.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(555, 283);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 15);
            this.label1.TabIndex = 20;
            this.label1.Text = "Key";
            // 
            // numericUpDown_key
            // 
            this.numericUpDown_key.Hexadecimal = true;
            this.numericUpDown_key.Location = new System.Drawing.Point(513, 302);
            this.numericUpDown_key.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_key.Name = "numericUpDown_key";
            this.numericUpDown_key.Size = new System.Drawing.Size(140, 21);
            this.numericUpDown_key.TabIndex = 19;
            this.numericUpDown_key.ValueChanged += new System.EventHandler(this.numericUpDown_key_ValueChanged);
            // 
            // listBox_initCodes
            // 
            this.listBox_initCodes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.listBox_initCodes.Font = new System.Drawing.Font("Courier New", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_initCodes.FormattingEnabled = true;
            this.listBox_initCodes.ItemHeight = 21;
            this.listBox_initCodes.Location = new System.Drawing.Point(3, 254);
            this.listBox_initCodes.Name = "listBox_initCodes";
            this.listBox_initCodes.Size = new System.Drawing.Size(492, 277);
            this.listBox_initCodes.TabIndex = 18;
            this.listBox_initCodes.SelectedIndexChanged += new System.EventHandler(this.listBox_initCodes_SelectedIndexChanged);
            this.listBox_initCodes.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBox_initCodes_MouseDoubleClick);
            this.listBox_initCodes.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_initCodes_MouseDown);
            // 
            // tabPage_animalToken
            // 
            this.tabPage_animalToken.Controls.Add(this.button_writeToken);
            this.tabPage_animalToken.Controls.Add(this.listBox_dest);
            this.tabPage_animalToken.Controls.Add(this.button_token3eSelect);
            this.tabPage_animalToken.Controls.Add(this.label_tokenDest);
            this.tabPage_animalToken.Controls.Add(this.numericUpDown_tokenDest);
            this.tabPage_animalToken.Location = new System.Drawing.Point(4, 24);
            this.tabPage_animalToken.Name = "tabPage_animalToken";
            this.tabPage_animalToken.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_animalToken.Size = new System.Drawing.Size(666, 615);
            this.tabPage_animalToken.TabIndex = 1;
            this.tabPage_animalToken.Text = "Animal Token";
            this.tabPage_animalToken.UseVisualStyleBackColor = true;
            // 
            // button_writeToken
            // 
            this.button_writeToken.Location = new System.Drawing.Point(317, 63);
            this.button_writeToken.Name = "button_writeToken";
            this.button_writeToken.Size = new System.Drawing.Size(75, 23);
            this.button_writeToken.TabIndex = 40;
            this.button_writeToken.Text = "Write";
            this.button_writeToken.UseVisualStyleBackColor = true;
            this.button_writeToken.Click += new System.EventHandler(this.button_writeToken_Click);
            // 
            // listBox_dest
            // 
            this.listBox_dest.Font = new System.Drawing.Font("Courier New", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_dest.FormattingEnabled = true;
            this.listBox_dest.ItemHeight = 21;
            this.listBox_dest.Items.AddRange(new object[] {
            "Rambi",
            "Expresso",
            "Winky",
            "Enguarde"});
            this.listBox_dest.Location = new System.Drawing.Point(8, 6);
            this.listBox_dest.Name = "listBox_dest";
            this.listBox_dest.Size = new System.Drawing.Size(263, 88);
            this.listBox_dest.TabIndex = 39;
            this.listBox_dest.SelectedIndexChanged += new System.EventHandler(this.listBox_dest_SelectedIndexChanged);
            // 
            // button_token3eSelect
            // 
            this.button_token3eSelect.Location = new System.Drawing.Point(409, 34);
            this.button_token3eSelect.Name = "button_token3eSelect";
            this.button_token3eSelect.Size = new System.Drawing.Size(32, 23);
            this.button_token3eSelect.TabIndex = 38;
            this.button_token3eSelect.Text = "3E";
            this.button_token3eSelect.UseVisualStyleBackColor = true;
            this.button_token3eSelect.Click += new System.EventHandler(this.button_token3eSelect_Click);
            // 
            // label_tokenDest
            // 
            this.label_tokenDest.AutoSize = true;
            this.label_tokenDest.Location = new System.Drawing.Point(286, 18);
            this.label_tokenDest.Name = "label_tokenDest";
            this.label_tokenDest.Size = new System.Drawing.Size(42, 15);
            this.label_tokenDest.TabIndex = 37;
            this.label_tokenDest.Text = "Value";
            // 
            // numericUpDown_tokenDest
            // 
            this.numericUpDown_tokenDest.Hexadecimal = true;
            this.numericUpDown_tokenDest.Location = new System.Drawing.Point(289, 36);
            this.numericUpDown_tokenDest.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numericUpDown_tokenDest.Name = "numericUpDown_tokenDest";
            this.numericUpDown_tokenDest.Size = new System.Drawing.Size(114, 21);
            this.numericUpDown_tokenDest.TabIndex = 36;
            // 
            // EntityEditor
            // 
            this.AcceptButton = this.button_apply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 643);
            this.Controls.Add(this.tabControl_type);
            this.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Location = new System.Drawing.Point(686, 50);
            this.MaximizeBox = false;
            this.Name = "EntityEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EntityEditor";
            this.tabControl_type.ResumeLayout(false);
            this.tabPage_all.ResumeLayout(false);
            this.tabPage_all.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_entity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_pointer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_value3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_value2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_value1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_key)).EndInit();
            this.tabPage_animalToken.ResumeLayout(false);
            this.tabPage_animalToken.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_tokenDest)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip_hover;
        private System.Windows.Forms.TabControl tabControl_type;
        private System.Windows.Forms.TabPage tabPage_all;
        private System.Windows.Forms.Button button_3e;
        private System.Windows.Forms.PictureBox pictureBox_entity;
        private System.Windows.Forms.Label label_address;
        private System.Windows.Forms.ListBox listBox_history;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_search;
        private System.Windows.Forms.NumericUpDown numericUpDown_pointer;
        private System.Windows.Forms.Button button_apply;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDown_value3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown_value2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown_value1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown_key;
        private System.Windows.Forms.ListBox listBox_initCodes;
        private System.Windows.Forms.TabPage tabPage_animalToken;
        private System.Windows.Forms.Button button_writeToken;
        private System.Windows.Forms.ListBox listBox_dest;
        private System.Windows.Forms.Button button_token3eSelect;
        private System.Windows.Forms.Label label_tokenDest;
        private System.Windows.Forms.NumericUpDown numericUpDown_tokenDest;
    }
}