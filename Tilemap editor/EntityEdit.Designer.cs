
namespace Tilemap_editor
{
    partial class EntityEdit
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
            this.listBox_entities = new System.Windows.Forms.ListBox();
            this.numericUpDown_entityType = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_entityPointer = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_entityY = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_entityX = new System.Windows.Forms.NumericUpDown();
            this.button_apply = new System.Windows.Forms.Button();
            this.button_selectEntity = new System.Windows.Forms.Button();
            this.button_editor = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.listBox_common = new System.Windows.Forms.ListBox();
            this.button_addLevelToCommon = new System.Windows.Forms.Button();
            this.button_maxX = new System.Windows.Forms.Button();
            this.button_getAddress = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.button_delete = new System.Windows.Forms.Button();
            this.button_add = new System.Windows.Forms.Button();
            this.button_openPalette = new System.Windows.Forms.Button();
            this.button_search = new System.Windows.Forms.Button();
            this.button_typeSelect = new System.Windows.Forms.Button();
            this.label_extrasAvailable = new System.Windows.Forms.Label();
            this.label_address = new System.Windows.Forms.Label();
            this.button_scriptEdit = new System.Windows.Forms.Button();
            this.button_shiftUp = new System.Windows.Forms.Button();
            this.button_shiftDown = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label_extraAdressStart = new System.Windows.Forms.Label();
            this.button_addScript = new System.Windows.Forms.Button();
            this.button_clearSets = new System.Windows.Forms.Button();
            this.button_center = new System.Windows.Forms.Button();
            this.checkBox_playerSpawn = new System.Windows.Forms.CheckBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.miscToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkpointMineCartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.forRainbowMarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitEntityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mirrorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drawSpawnBoxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xFlipGnawtyWheelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.objectMapPointerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.misc2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bonusExitLeftToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.animalsSwapDefaultRunToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortFromIndexToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.vScrollBar_size = new System.Windows.Forms.VScrollBar();
            this.label_size = new System.Windows.Forms.Label();
            this.copyEntitiesOverToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityPointer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityX)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox_entities
            // 
            this.listBox_entities.Dock = System.Windows.Forms.DockStyle.Left;
            this.listBox_entities.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_entities.FormattingEnabled = true;
            this.listBox_entities.ItemHeight = 24;
            this.listBox_entities.Location = new System.Drawing.Point(0, 24);
            this.listBox_entities.Name = "listBox_entities";
            this.listBox_entities.Size = new System.Drawing.Size(330, 537);
            this.listBox_entities.TabIndex = 0;
            this.listBox_entities.SelectedIndexChanged += new System.EventHandler(this.listBox_entities_SelectedIndexChanged);
            this.listBox_entities.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBox_entities_MouseDoubleClick);
            this.listBox_entities.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_entities_MouseDown);
            // 
            // numericUpDown_entityType
            // 
            this.numericUpDown_entityType.Hexadecimal = true;
            this.numericUpDown_entityType.Location = new System.Drawing.Point(414, 68);
            this.numericUpDown_entityType.Maximum = new decimal(new int[] {
            65836,
            0,
            0,
            0});
            this.numericUpDown_entityType.Name = "numericUpDown_entityType";
            this.numericUpDown_entityType.Size = new System.Drawing.Size(93, 20);
            this.numericUpDown_entityType.TabIndex = 1;
            this.numericUpDown_entityType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericUpDown_entityPointer_KeyDown);
            // 
            // numericUpDown_entityPointer
            // 
            this.numericUpDown_entityPointer.Hexadecimal = true;
            this.numericUpDown_entityPointer.Location = new System.Drawing.Point(414, 201);
            this.numericUpDown_entityPointer.Maximum = new decimal(new int[] {
            65836,
            0,
            0,
            0});
            this.numericUpDown_entityPointer.Name = "numericUpDown_entityPointer";
            this.numericUpDown_entityPointer.Size = new System.Drawing.Size(93, 20);
            this.numericUpDown_entityPointer.TabIndex = 2;
            this.numericUpDown_entityPointer.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericUpDown_entityPointer_KeyDown);
            // 
            // numericUpDown_entityY
            // 
            this.numericUpDown_entityY.Hexadecimal = true;
            this.numericUpDown_entityY.Location = new System.Drawing.Point(414, 157);
            this.numericUpDown_entityY.Maximum = new decimal(new int[] {
            65836,
            0,
            0,
            0});
            this.numericUpDown_entityY.Name = "numericUpDown_entityY";
            this.numericUpDown_entityY.Size = new System.Drawing.Size(93, 20);
            this.numericUpDown_entityY.TabIndex = 3;
            this.numericUpDown_entityY.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericUpDown_entityPointer_KeyDown);
            // 
            // numericUpDown_entityX
            // 
            this.numericUpDown_entityX.Hexadecimal = true;
            this.numericUpDown_entityX.Location = new System.Drawing.Point(414, 110);
            this.numericUpDown_entityX.Maximum = new decimal(new int[] {
            65836,
            0,
            0,
            0});
            this.numericUpDown_entityX.Name = "numericUpDown_entityX";
            this.numericUpDown_entityX.Size = new System.Drawing.Size(93, 20);
            this.numericUpDown_entityX.TabIndex = 4;
            this.numericUpDown_entityX.KeyDown += new System.Windows.Forms.KeyEventHandler(this.numericUpDown_entityPointer_KeyDown);
            // 
            // button_apply
            // 
            this.button_apply.Location = new System.Drawing.Point(439, 243);
            this.button_apply.Name = "button_apply";
            this.button_apply.Size = new System.Drawing.Size(75, 23);
            this.button_apply.TabIndex = 5;
            this.button_apply.Text = "Apply";
            this.button_apply.UseVisualStyleBackColor = true;
            this.button_apply.Click += new System.EventHandler(this.button_apply_Click);
            // 
            // button_selectEntity
            // 
            this.button_selectEntity.Location = new System.Drawing.Point(377, 198);
            this.button_selectEntity.Name = "button_selectEntity";
            this.button_selectEntity.Size = new System.Drawing.Size(23, 23);
            this.button_selectEntity.TabIndex = 6;
            this.toolTip1.SetToolTip(this.button_selectEntity, "Open Entity Picker");
            this.button_selectEntity.UseVisualStyleBackColor = true;
            this.button_selectEntity.Click += new System.EventHandler(this.button_selectEntity_Click);
            // 
            // button_editor
            // 
            this.button_editor.Location = new System.Drawing.Point(386, 272);
            this.button_editor.Name = "button_editor";
            this.button_editor.Size = new System.Drawing.Size(128, 38);
            this.button_editor.TabIndex = 7;
            this.button_editor.Text = "Open in entity editor";
            this.toolTip1.SetToolTip(this.button_editor, "Open current pointer in the entity editor");
            this.button_editor.UseVisualStyleBackColor = true;
            this.button_editor.Click += new System.EventHandler(this.button_editor_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(436, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Pointer";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(435, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(451, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Y";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(448, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "X";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(405, 448);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Common Entities";
            // 
            // listBox_common
            // 
            this.listBox_common.FormattingEnabled = true;
            this.listBox_common.Location = new System.Drawing.Point(387, 464);
            this.listBox_common.Name = "listBox_common";
            this.listBox_common.Size = new System.Drawing.Size(120, 95);
            this.listBox_common.TabIndex = 17;
            this.toolTip1.SetToolTip(this.listBox_common, "Hold a list of used entities.\r\nLeft-clicking puts that pointer in the pointer box" +
        ".\r\nRight-clicking removes the selected item from the list");
            this.listBox_common.SelectedIndexChanged += new System.EventHandler(this.listBox_common_SelectedIndexChanged);
            this.listBox_common.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBox_common_MouseDown);
            // 
            // button_addLevelToCommon
            // 
            this.button_addLevelToCommon.Location = new System.Drawing.Point(389, 334);
            this.button_addLevelToCommon.Name = "button_addLevelToCommon";
            this.button_addLevelToCommon.Size = new System.Drawing.Size(128, 23);
            this.button_addLevelToCommon.TabIndex = 18;
            this.button_addLevelToCommon.Text = "Add level to common";
            this.toolTip1.SetToolTip(this.button_addLevelToCommon, "Adds every entity in level to common");
            this.button_addLevelToCommon.UseVisualStyleBackColor = true;
            this.button_addLevelToCommon.Click += new System.EventHandler(this.button_addLevelToCommon_Click);
            // 
            // button_maxX
            // 
            this.button_maxX.Location = new System.Drawing.Point(379, 110);
            this.button_maxX.Name = "button_maxX";
            this.button_maxX.Size = new System.Drawing.Size(21, 23);
            this.button_maxX.TabIndex = 19;
            this.button_maxX.Text = "M";
            this.toolTip1.SetToolTip(this.button_maxX, "(M)ove to the end of the level (only in x position)");
            this.button_maxX.UseVisualStyleBackColor = true;
            this.button_maxX.Click += new System.EventHandler(this.button_maxX_Click);
            // 
            // button_getAddress
            // 
            this.button_getAddress.Location = new System.Drawing.Point(340, 65);
            this.button_getAddress.Name = "button_getAddress";
            this.button_getAddress.Size = new System.Drawing.Size(36, 23);
            this.button_getAddress.TabIndex = 20;
            this.button_getAddress.Text = "Get This Address";
            this.toolTip1.SetToolTip(this.button_getAddress, "Get hex offset of entity");
            this.button_getAddress.UseVisualStyleBackColor = true;
            this.button_getAddress.Click += new System.EventHandler(this.button_getAddress_Click);
            // 
            // button_delete
            // 
            this.button_delete.Location = new System.Drawing.Point(387, 375);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(21, 23);
            this.button_delete.TabIndex = 21;
            this.button_delete.Text = "D";
            this.toolTip1.SetToolTip(this.button_delete, "Delete Entity");
            this.button_delete.UseVisualStyleBackColor = true;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(411, 375);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(21, 23);
            this.button_add.TabIndex = 22;
            this.button_add.Text = "A";
            this.toolTip1.SetToolTip(this.button_add, "Add Entity");
            this.button_add.UseVisualStyleBackColor = true;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // button_openPalette
            // 
            this.button_openPalette.Location = new System.Drawing.Point(379, 157);
            this.button_openPalette.Name = "button_openPalette";
            this.button_openPalette.Size = new System.Drawing.Size(21, 23);
            this.button_openPalette.TabIndex = 24;
            this.button_openPalette.Text = "P";
            this.toolTip1.SetToolTip(this.button_openPalette, "Open (P)alette");
            this.button_openPalette.UseVisualStyleBackColor = true;
            this.button_openPalette.Click += new System.EventHandler(this.button_openPalette_Click);
            // 
            // button_search
            // 
            this.button_search.Location = new System.Drawing.Point(339, 28);
            this.button_search.Name = "button_search";
            this.button_search.Size = new System.Drawing.Size(21, 23);
            this.button_search.TabIndex = 29;
            this.button_search.Text = "S";
            this.toolTip1.SetToolTip(this.button_search, "(S)earch in ROM");
            this.button_search.UseVisualStyleBackColor = true;
            this.button_search.Click += new System.EventHandler(this.button_search_Click);
            // 
            // button_typeSelect
            // 
            this.button_typeSelect.Location = new System.Drawing.Point(382, 65);
            this.button_typeSelect.Name = "button_typeSelect";
            this.button_typeSelect.Size = new System.Drawing.Size(23, 23);
            this.button_typeSelect.TabIndex = 36;
            this.toolTip1.SetToolTip(this.button_typeSelect, "Open Entity Picker");
            this.button_typeSelect.UseVisualStyleBackColor = true;
            this.button_typeSelect.Click += new System.EventHandler(this.button_typeSelect_Click);
            // 
            // label_extrasAvailable
            // 
            this.label_extrasAvailable.AutoSize = true;
            this.label_extrasAvailable.Location = new System.Drawing.Point(451, 360);
            this.label_extrasAvailable.Name = "label_extrasAvailable";
            this.label_extrasAvailable.Size = new System.Drawing.Size(53, 26);
            this.label_extrasAvailable.TabIndex = 23;
            this.label_extrasAvailable.Text = "Extras\r\nAvailable:\r\n";
            // 
            // label_address
            // 
            this.label_address.AutoSize = true;
            this.label_address.Location = new System.Drawing.Point(379, 33);
            this.label_address.Name = "label_address";
            this.label_address.Size = new System.Drawing.Size(10, 13);
            this.label_address.TabIndex = 25;
            this.label_address.Text = " ";
            // 
            // button_scriptEdit
            // 
            this.button_scriptEdit.Location = new System.Drawing.Point(389, 243);
            this.button_scriptEdit.Name = "button_scriptEdit";
            this.button_scriptEdit.Size = new System.Drawing.Size(42, 23);
            this.button_scriptEdit.TabIndex = 26;
            this.button_scriptEdit.Text = "Set";
            this.button_scriptEdit.UseVisualStyleBackColor = true;
            this.button_scriptEdit.Click += new System.EventHandler(this.button_scriptEdit_Click);
            // 
            // button_shiftUp
            // 
            this.button_shiftUp.Location = new System.Drawing.Point(337, 110);
            this.button_shiftUp.Name = "button_shiftUp";
            this.button_shiftUp.Size = new System.Drawing.Size(23, 23);
            this.button_shiftUp.TabIndex = 27;
            this.button_shiftUp.Text = "^";
            this.button_shiftUp.UseVisualStyleBackColor = true;
            this.button_shiftUp.Click += new System.EventHandler(this.button_shiftUp_Click);
            // 
            // button_shiftDown
            // 
            this.button_shiftDown.Location = new System.Drawing.Point(337, 154);
            this.button_shiftDown.Name = "button_shiftDown";
            this.button_shiftDown.Size = new System.Drawing.Size(23, 23);
            this.button_shiftDown.TabIndex = 28;
            this.button_shiftDown.Text = "V";
            this.button_shiftDown.UseVisualStyleBackColor = true;
            this.button_shiftDown.Click += new System.EventHandler(this.button_shiftDown_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(394, 411);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 26);
            this.label6.TabIndex = 30;
            this.label6.Text = "Extra Address\r\nStart";
            // 
            // label_extraAdressStart
            // 
            this.label_extraAdressStart.AutoSize = true;
            this.label_extraAdressStart.Location = new System.Drawing.Point(472, 414);
            this.label_extraAdressStart.Name = "label_extraAdressStart";
            this.label_extraAdressStart.Size = new System.Drawing.Size(46, 13);
            this.label_extraAdressStart.TabIndex = 31;
            this.label_extraAdressStart.Text = "BDFFFF";
            // 
            // button_addScript
            // 
            this.button_addScript.Location = new System.Drawing.Point(334, 175);
            this.button_addScript.Name = "button_addScript";
            this.button_addScript.Size = new System.Drawing.Size(42, 56);
            this.button_addScript.TabIndex = 32;
            this.button_addScript.Text = "Add\r\nSet";
            this.button_addScript.UseVisualStyleBackColor = true;
            this.button_addScript.Click += new System.EventHandler(this.button_addScript_Click);
            // 
            // button_clearSets
            // 
            this.button_clearSets.Location = new System.Drawing.Point(333, 238);
            this.button_clearSets.Name = "button_clearSets";
            this.button_clearSets.Size = new System.Drawing.Size(43, 81);
            this.button_clearSets.TabIndex = 33;
            this.button_clearSets.Text = "Clear\r\nSets";
            this.button_clearSets.UseVisualStyleBackColor = true;
            this.button_clearSets.Click += new System.EventHandler(this.button_clearSets_Click);
            // 
            // button_center
            // 
            this.button_center.Location = new System.Drawing.Point(328, 337);
            this.button_center.Name = "button_center";
            this.button_center.Size = new System.Drawing.Size(48, 23);
            this.button_center.TabIndex = 34;
            this.button_center.Text = "Center";
            this.button_center.UseVisualStyleBackColor = true;
            this.button_center.Click += new System.EventHandler(this.button_center_Click);
            // 
            // checkBox_playerSpawn
            // 
            this.checkBox_playerSpawn.AutoSize = true;
            this.checkBox_playerSpawn.Checked = true;
            this.checkBox_playerSpawn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_playerSpawn.Location = new System.Drawing.Point(463, 28);
            this.checkBox_playerSpawn.Name = "checkBox_playerSpawn";
            this.checkBox_playerSpawn.Size = new System.Drawing.Size(59, 30);
            this.checkBox_playerSpawn.TabIndex = 35;
            this.checkBox_playerSpawn.Text = "Player\r\nSpawn";
            this.checkBox_playerSpawn.UseVisualStyleBackColor = true;
            this.checkBox_playerSpawn.CheckedChanged += new System.EventHandler(this.checkBox_playerSpawn_CheckedChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miscToolStripMenuItem,
            this.misc2ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(519, 24);
            this.menuStrip1.TabIndex = 37;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // miscToolStripMenuItem
            // 
            this.miscToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.checkpointMineCartToolStripMenuItem,
            this.forRainbowMarioToolStripMenuItem,
            this.exitEntityToolStripMenuItem,
            this.mirrorToolStripMenuItem,
            this.drawSpawnBoxToolStripMenuItem,
            this.xFlipGnawtyWheelToolStripMenuItem,
            this.objectMapPointerToolStripMenuItem});
            this.miscToolStripMenuItem.Name = "miscToolStripMenuItem";
            this.miscToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.miscToolStripMenuItem.Text = "Misc";
            // 
            // checkpointMineCartToolStripMenuItem
            // 
            this.checkpointMineCartToolStripMenuItem.Name = "checkpointMineCartToolStripMenuItem";
            this.checkpointMineCartToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.checkpointMineCartToolStripMenuItem.Text = "Checkpoint Minecart Spawn";
            this.checkpointMineCartToolStripMenuItem.Click += new System.EventHandler(this.checkpointMineCartToolStripMenuItem_Click);
            // 
            // forRainbowMarioToolStripMenuItem
            // 
            this.forRainbowMarioToolStripMenuItem.Name = "forRainbowMarioToolStripMenuItem";
            this.forRainbowMarioToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.forRainbowMarioToolStripMenuItem.Text = "Mario";
            this.forRainbowMarioToolStripMenuItem.Click += new System.EventHandler(this.forRainbowMarioToolStripMenuItem_Click);
            // 
            // exitEntityToolStripMenuItem
            // 
            this.exitEntityToolStripMenuItem.Name = "exitEntityToolStripMenuItem";
            this.exitEntityToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.exitEntityToolStripMenuItem.Text = "Exit entity";
            this.exitEntityToolStripMenuItem.Click += new System.EventHandler(this.exitEntityToolStripMenuItem_Click);
            // 
            // mirrorToolStripMenuItem
            // 
            this.mirrorToolStripMenuItem.Name = "mirrorToolStripMenuItem";
            this.mirrorToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.mirrorToolStripMenuItem.Text = "Mirror All";
            this.mirrorToolStripMenuItem.Click += new System.EventHandler(this.mirrorToolStripMenuItem_Click);
            // 
            // drawSpawnBoxToolStripMenuItem
            // 
            this.drawSpawnBoxToolStripMenuItem.Name = "drawSpawnBoxToolStripMenuItem";
            this.drawSpawnBoxToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.drawSpawnBoxToolStripMenuItem.Text = "Draw Spawn Box";
            this.drawSpawnBoxToolStripMenuItem.Click += new System.EventHandler(this.drawSpawnBoxToolStripMenuItem_Click);
            // 
            // xFlipGnawtyWheelToolStripMenuItem
            // 
            this.xFlipGnawtyWheelToolStripMenuItem.Name = "xFlipGnawtyWheelToolStripMenuItem";
            this.xFlipGnawtyWheelToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.xFlipGnawtyWheelToolStripMenuItem.Text = "X Flip Gnawty Wheel";
            this.xFlipGnawtyWheelToolStripMenuItem.Click += new System.EventHandler(this.xFlipGnawtyWheelToolStripMenuItem_Click);
            // 
            // objectMapPointerToolStripMenuItem
            // 
            this.objectMapPointerToolStripMenuItem.Name = "objectMapPointerToolStripMenuItem";
            this.objectMapPointerToolStripMenuItem.Size = new System.Drawing.Size(223, 22);
            this.objectMapPointerToolStripMenuItem.Text = "Object Map Pointer";
            this.objectMapPointerToolStripMenuItem.Click += new System.EventHandler(this.objectMapPointerToolStripMenuItem_Click);
            // 
            // misc2ToolStripMenuItem
            // 
            this.misc2ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bonusExitLeftToolStripMenuItem,
            this.animalsSwapDefaultRunToolStripMenuItem,
            this.sortFromIndexToolStripMenuItem,
            this.copyEntitiesOverToolStripMenuItem});
            this.misc2ToolStripMenuItem.Name = "misc2ToolStripMenuItem";
            this.misc2ToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.misc2ToolStripMenuItem.Text = "Misc 2";
            // 
            // bonusExitLeftToolStripMenuItem
            // 
            this.bonusExitLeftToolStripMenuItem.Name = "bonusExitLeftToolStripMenuItem";
            this.bonusExitLeftToolStripMenuItem.Size = new System.Drawing.Size(208, 22);
            this.bonusExitLeftToolStripMenuItem.Text = "Bonus exit left";
            this.bonusExitLeftToolStripMenuItem.Visible = false;
            this.bonusExitLeftToolStripMenuItem.Click += new System.EventHandler(this.bonusExitLeftToolStripMenuItem_Click);
            // 
            // animalsSwapDefaultRunToolStripMenuItem
            // 
            this.animalsSwapDefaultRunToolStripMenuItem.Name = "animalsSwapDefaultRunToolStripMenuItem";
            this.animalsSwapDefaultRunToolStripMenuItem.Size = new System.Drawing.Size(208, 22);
            this.animalsSwapDefaultRunToolStripMenuItem.Text = "Animals swap default run";
            this.animalsSwapDefaultRunToolStripMenuItem.Click += new System.EventHandler(this.animalsSwapDefaultRunToolStripMenuItem_Click);
            // 
            // sortFromIndexToolStripMenuItem
            // 
            this.sortFromIndexToolStripMenuItem.Name = "sortFromIndexToolStripMenuItem";
            this.sortFromIndexToolStripMenuItem.Size = new System.Drawing.Size(208, 22);
            this.sortFromIndexToolStripMenuItem.Text = "Sort from index";
            this.sortFromIndexToolStripMenuItem.Click += new System.EventHandler(this.sortFromIndexToolStripMenuItem_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // vScrollBar_size
            // 
            this.vScrollBar_size.Location = new System.Drawing.Point(343, 414);
            this.vScrollBar_size.Maximum = 29;
            this.vScrollBar_size.Minimum = 8;
            this.vScrollBar_size.Name = "vScrollBar_size";
            this.vScrollBar_size.Size = new System.Drawing.Size(17, 145);
            this.vScrollBar_size.TabIndex = 38;
            this.vScrollBar_size.Value = 8;
            this.vScrollBar_size.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vScrollBar1_Scroll);
            // 
            // label_size
            // 
            this.label_size.AutoSize = true;
            this.label_size.Location = new System.Drawing.Point(337, 398);
            this.label_size.Name = "label_size";
            this.label_size.Size = new System.Drawing.Size(27, 13);
            this.label_size.TabIndex = 39;
            this.label_size.Text = "Size";
            // 
            // copyEntitiesOverToolStripMenuItem
            // 
            this.copyEntitiesOverToolStripMenuItem.Name = "copyEntitiesOverToolStripMenuItem";
            this.copyEntitiesOverToolStripMenuItem.Size = new System.Drawing.Size(208, 22);
            this.copyEntitiesOverToolStripMenuItem.Text = "Copy entities over";
            this.copyEntitiesOverToolStripMenuItem.Click += new System.EventHandler(this.copyEntitiesOverToolStripMenuItem_Click);
            // 
            // EntityEdit
            // 
            this.AcceptButton = this.button_apply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(519, 561);
            this.Controls.Add(this.label_size);
            this.Controls.Add(this.vScrollBar_size);
            this.Controls.Add(this.button_typeSelect);
            this.Controls.Add(this.checkBox_playerSpawn);
            this.Controls.Add(this.button_center);
            this.Controls.Add(this.button_clearSets);
            this.Controls.Add(this.button_addScript);
            this.Controls.Add(this.label_extraAdressStart);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button_search);
            this.Controls.Add(this.button_shiftDown);
            this.Controls.Add(this.button_shiftUp);
            this.Controls.Add(this.button_scriptEdit);
            this.Controls.Add(this.label_address);
            this.Controls.Add(this.button_openPalette);
            this.Controls.Add(this.label_extrasAvailable);
            this.Controls.Add(this.button_add);
            this.Controls.Add(this.button_delete);
            this.Controls.Add(this.button_getAddress);
            this.Controls.Add(this.button_maxX);
            this.Controls.Add(this.button_addLevelToCommon);
            this.Controls.Add(this.listBox_common);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_editor);
            this.Controls.Add(this.button_selectEntity);
            this.Controls.Add(this.button_apply);
            this.Controls.Add(this.numericUpDown_entityX);
            this.Controls.Add(this.numericUpDown_entityY);
            this.Controls.Add(this.numericUpDown_entityPointer);
            this.Controls.Add(this.numericUpDown_entityType);
            this.Controls.Add(this.listBox_entities);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Location = new System.Drawing.Point(781, 50);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "EntityEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "EntityEdit";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EntityEdit_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityPointer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_entityX)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_entities;
        private System.Windows.Forms.NumericUpDown numericUpDown_entityType;
        private System.Windows.Forms.NumericUpDown numericUpDown_entityPointer;
        private System.Windows.Forms.NumericUpDown numericUpDown_entityY;
        private System.Windows.Forms.NumericUpDown numericUpDown_entityX;
        private System.Windows.Forms.Button button_apply;
        private System.Windows.Forms.Button button_selectEntity;
        private System.Windows.Forms.Button button_editor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox listBox_common;
        private System.Windows.Forms.Button button_addLevelToCommon;
        private System.Windows.Forms.Button button_maxX;
        private System.Windows.Forms.Button button_getAddress;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.Label label_extrasAvailable;
        private System.Windows.Forms.Button button_openPalette;
        private System.Windows.Forms.Label label_address;
        private System.Windows.Forms.Button button_scriptEdit;
        private System.Windows.Forms.Button button_shiftUp;
        private System.Windows.Forms.Button button_shiftDown;
        private System.Windows.Forms.Button button_search;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label_extraAdressStart;
        private System.Windows.Forms.Button button_addScript;
        private System.Windows.Forms.Button button_clearSets;
        private System.Windows.Forms.Button button_center;
        private System.Windows.Forms.CheckBox checkBox_playerSpawn;
        private System.Windows.Forms.Button button_typeSelect;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miscToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkpointMineCartToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem forRainbowMarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitEntityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mirrorToolStripMenuItem;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem drawSpawnBoxToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xFlipGnawtyWheelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem misc2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bonusExitLeftToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem animalsSwapDefaultRunToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem objectMapPointerToolStripMenuItem;
        private System.Windows.Forms.VScrollBar vScrollBar_size;
        private System.Windows.Forms.Label label_size;
        private System.Windows.Forms.ToolStripMenuItem sortFromIndexToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyEntitiesOverToolStripMenuItem;
    }
}