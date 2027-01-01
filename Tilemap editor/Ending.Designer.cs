namespace Tilemap_editor
{
    partial class Ending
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
            this.listBox_world = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button_set = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox_world
            // 
            this.listBox_world.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_world.FormattingEnabled = true;
            this.listBox_world.ItemHeight = 24;
            this.listBox_world.Items.AddRange(new object[] {
            "World 1",
            "World 2",
            "World 3",
            "World 4",
            "World 5",
            "World 6",
            "K Rool"});
            this.listBox_world.Location = new System.Drawing.Point(-3, 1);
            this.listBox_world.Name = "listBox_world";
            this.listBox_world.Size = new System.Drawing.Size(140, 172);
            this.listBox_world.TabIndex = 0;
            this.listBox_world.SelectedIndexChanged += new System.EventHandler(this.listBox_world_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(180, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Finish before credits:";
            // 
            // button_set
            // 
            this.button_set.Location = new System.Drawing.Point(194, 110);
            this.button_set.Name = "button_set";
            this.button_set.Size = new System.Drawing.Size(75, 23);
            this.button_set.TabIndex = 4;
            this.button_set.Text = "Set";
            this.button_set.UseVisualStyleBackColor = true;
            this.button_set.Click += new System.EventHandler(this.button_set_Click);
            // 
            // Ending
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(328, 172);
            this.Controls.Add(this.button_set);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox_world);
            this.Name = "Ending";
            this.Text = "Ending";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_world;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_set;
    }
}