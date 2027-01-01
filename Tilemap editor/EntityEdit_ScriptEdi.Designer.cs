namespace Tilemap_editor
{
    partial class EntityEdit_ScriptEdi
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
            this.listBox_setList = new System.Windows.Forms.ListBox();
            this.button_select = new System.Windows.Forms.Button();
            this.listBox_set = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // listBox_setList
            // 
            this.listBox_setList.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_setList.FormattingEnabled = true;
            this.listBox_setList.ItemHeight = 24;
            this.listBox_setList.Location = new System.Drawing.Point(12, 2);
            this.listBox_setList.Name = "listBox_setList";
            this.listBox_setList.Size = new System.Drawing.Size(191, 148);
            this.listBox_setList.TabIndex = 0;
            this.listBox_setList.SelectedIndexChanged += new System.EventHandler(this.listBox_setList_SelectedIndexChanged);
            this.listBox_setList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBox_setList_MouseDoubleClick);
            this.listBox_setList.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_setList_MouseDown);
            // 
            // button_select
            // 
            this.button_select.Location = new System.Drawing.Point(209, 63);
            this.button_select.Name = "button_select";
            this.button_select.Size = new System.Drawing.Size(75, 23);
            this.button_select.TabIndex = 1;
            this.button_select.Text = "Select";
            this.button_select.UseVisualStyleBackColor = true;
            this.button_select.Click += new System.EventHandler(this.button_select_Click);
            // 
            // listBox_set
            // 
            this.listBox_set.Enabled = false;
            this.listBox_set.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_set.FormattingEnabled = true;
            this.listBox_set.ItemHeight = 24;
            this.listBox_set.Location = new System.Drawing.Point(290, 2);
            this.listBox_set.Name = "listBox_set";
            this.listBox_set.Size = new System.Drawing.Size(407, 148);
            this.listBox_set.TabIndex = 2;
            // 
            // EntityEdit_ScriptEdi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(698, 157);
            this.Controls.Add(this.listBox_set);
            this.Controls.Add(this.button_select);
            this.Controls.Add(this.listBox_setList);
            this.Name = "EntityEdit_ScriptEdi";
            this.Text = "EntityEdit_ScriptEdi";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_setList;
        private System.Windows.Forms.Button button_select;
        private System.Windows.Forms.ListBox listBox_set;
    }
}