namespace HatchTileCollisionEditor {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newTilesetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoTileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.forSelectedTileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.forAllTilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeTileCountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadTilesheetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tilesListViewer1 = new HatchTileCollisionEditor.TilesListViewer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelTileID = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBoxViewTile = new System.Windows.Forms.CheckBox();
            this.panelTileCollision = new System.Windows.Forms.Panel();
            this.graphicsPanelTileCollision = new HatchTileCollisionEditor.DevicePanel();
            this.checkBoxViewCollision = new System.Windows.Forms.CheckBox();
            this.checkBoxViewAngle = new System.Windows.Forms.CheckBox();
            this.labelAngle = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panelTileCollision.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newTilesetToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newTilesetToolStripMenuItem
            // 
            this.newTilesetToolStripMenuItem.Name = "newTilesetToolStripMenuItem";
            this.newTilesetToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newTilesetToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.newTilesetToolStripMenuItem.Text = "New Tileset...";
            this.newTilesetToolStripMenuItem.Click += new System.EventHandler(this.newTilesetToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.saveAsToolStripMenuItem.Text = "Save As...";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.autoTileToolStripMenuItem,
            this.changeTileCountToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // autoTileToolStripMenuItem
            // 
            this.autoTileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.forSelectedTileToolStripMenuItem,
            this.forAllTilesToolStripMenuItem});
            this.autoTileToolStripMenuItem.Name = "autoTileToolStripMenuItem";
            this.autoTileToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.autoTileToolStripMenuItem.Text = "Set Collision Automatically";
            // 
            // forSelectedTileToolStripMenuItem
            // 
            this.forSelectedTileToolStripMenuItem.Name = "forSelectedTileToolStripMenuItem";
            this.forSelectedTileToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.forSelectedTileToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.forSelectedTileToolStripMenuItem.Size = new System.Drawing.Size(266, 22);
            this.forSelectedTileToolStripMenuItem.Text = "For Selected Tile";
            this.forSelectedTileToolStripMenuItem.Click += new System.EventHandler(this.forSelectedTileToolStripMenuItem_Click);
            // 
            // forAllTilesToolStripMenuItem
            // 
            this.forAllTilesToolStripMenuItem.Name = "forAllTilesToolStripMenuItem";
            this.forAllTilesToolStripMenuItem.ShortcutKeyDisplayString = "";
            this.forAllTilesToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.G)));
            this.forAllTilesToolStripMenuItem.Size = new System.Drawing.Size(266, 22);
            this.forAllTilesToolStripMenuItem.Text = "For All Tiles in Range...";
            this.forAllTilesToolStripMenuItem.Click += new System.EventHandler(this.forAllTilesToolStripMenuItem_Click);
            // 
            // changeTileCountToolStripMenuItem
            // 
            this.changeTileCountToolStripMenuItem.Name = "changeTileCountToolStripMenuItem";
            this.changeTileCountToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.changeTileCountToolStripMenuItem.Text = "Change Tile Count...";
            this.changeTileCountToolStripMenuItem.Click += new System.EventHandler(this.changeTileCountToolStripMenuItem_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadTilesheetToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // loadTilesheetToolStripMenuItem
            // 
            this.loadTilesheetToolStripMenuItem.Name = "loadTilesheetToolStripMenuItem";
            this.loadTilesheetToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.loadTilesheetToolStripMenuItem.Text = "Load Tilesheet...";
            this.loadTilesheetToolStripMenuItem.Click += new System.EventHandler(this.loadTilesheetToolStripMenuItem_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 24);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tilesListViewer1);
            this.splitContainer1.Panel1.Controls.Add(this.panel2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Size = new System.Drawing.Size(800, 426);
            this.splitContainer1.SplitterDistance = 266;
            this.splitContainer1.TabIndex = 1;
            // 
            // tilesListViewer1
            // 
            this.tilesListViewer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tilesListViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tilesListViewer1.FlipHorizontal = false;
            this.tilesListViewer1.FlipVertical = false;
            this.tilesListViewer1.Location = new System.Drawing.Point(0, 0);
            this.tilesListViewer1.Name = "tilesListViewer1";
            this.tilesListViewer1.Size = new System.Drawing.Size(264, 385);
            this.tilesListViewer1.TabIndex = 2;
            this.tilesListViewer1.TileScale = 2;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.labelTileID);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 385);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(264, 39);
            this.panel2.TabIndex = 0;
            // 
            // labelTileID
            // 
            this.labelTileID.AutoSize = true;
            this.labelTileID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTileID.Location = new System.Drawing.Point(12, 12);
            this.labelTileID.Name = "labelTileID";
            this.labelTileID.Size = new System.Drawing.Size(60, 13);
            this.labelTileID.TabIndex = 0;
            this.labelTileID.Text = "Tile ID: 0";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.checkBoxViewTile);
            this.groupBox1.Controls.Add(this.panelTileCollision);
            this.groupBox1.Controls.Add(this.checkBoxViewCollision);
            this.groupBox1.Controls.Add(this.checkBoxViewAngle);
            this.groupBox1.Controls.Add(this.labelAngle);
            this.groupBox1.Controls.Add(this.numericUpDown1);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(397, 294);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tile Collision";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(162, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Middle Click: Invert Collision Colors";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(7, 201);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(74, 17);
            this.checkBox1.TabIndex = 8;
            this.checkBox1.Text = "Is Ceiling?";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(161, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Right Click: Erase Collision";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(161, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Left Click: Paint Collision";
            // 
            // checkBoxViewTile
            // 
            this.checkBoxViewTile.AutoSize = true;
            this.checkBoxViewTile.Checked = true;
            this.checkBoxViewTile.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxViewTile.Location = new System.Drawing.Point(162, 65);
            this.checkBoxViewTile.Name = "checkBoxViewTile";
            this.checkBoxViewTile.Size = new System.Drawing.Size(69, 17);
            this.checkBoxViewTile.TabIndex = 5;
            this.checkBoxViewTile.Text = "View Tile";
            this.checkBoxViewTile.UseVisualStyleBackColor = true;
            this.checkBoxViewTile.CheckedChanged += new System.EventHandler(this.checkBoxViewTile_CheckedChanged);
            // 
            // panelTileCollision
            // 
            this.panelTileCollision.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTileCollision.Controls.Add(this.graphicsPanelTileCollision);
            this.panelTileCollision.Location = new System.Drawing.Point(6, 19);
            this.panelTileCollision.Name = "panelTileCollision";
            this.panelTileCollision.Size = new System.Drawing.Size(150, 150);
            this.panelTileCollision.TabIndex = 4;
            // 
            // graphicsPanelTileCollision
            // 
            this.graphicsPanelTileCollision.DeviceBackColor = System.Drawing.Color.Black;
            this.graphicsPanelTileCollision.Dock = System.Windows.Forms.DockStyle.Fill;
            this.graphicsPanelTileCollision.Location = new System.Drawing.Point(0, 0);
            this.graphicsPanelTileCollision.Name = "graphicsPanelTileCollision";
            this.graphicsPanelTileCollision.Size = new System.Drawing.Size(148, 148);
            this.graphicsPanelTileCollision.TabIndex = 0;
            this.graphicsPanelTileCollision.OnRender += new HatchTileCollisionEditor.RenderEventHandler(this.graphicPanel_OnRender);
            this.graphicsPanelTileCollision.DragEnter += new System.Windows.Forms.DragEventHandler(this.graphicPanel_DragEnter);
            this.graphicsPanelTileCollision.KeyDown += new System.Windows.Forms.KeyEventHandler(this.graphicPanel_KeyDown);
            this.graphicsPanelTileCollision.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.graphicPanel_MouseDoubleClick);
            this.graphicsPanelTileCollision.MouseDown += new System.Windows.Forms.MouseEventHandler(this.graphicPanel_MouseDown);
            this.graphicsPanelTileCollision.MouseMove += new System.Windows.Forms.MouseEventHandler(this.graphicPanel_MouseMove);
            this.graphicsPanelTileCollision.MouseUp += new System.Windows.Forms.MouseEventHandler(this.graphicPanel_MouseUp);
            this.graphicsPanelTileCollision.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.graphicPanel_MouseWheel);
            this.graphicsPanelTileCollision.Resize += new System.EventHandler(this.graphicPanel_Resize);
            // 
            // checkBoxViewCollision
            // 
            this.checkBoxViewCollision.AutoSize = true;
            this.checkBoxViewCollision.Checked = true;
            this.checkBoxViewCollision.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxViewCollision.Location = new System.Drawing.Point(162, 42);
            this.checkBoxViewCollision.Name = "checkBoxViewCollision";
            this.checkBoxViewCollision.Size = new System.Drawing.Size(90, 17);
            this.checkBoxViewCollision.TabIndex = 3;
            this.checkBoxViewCollision.Text = "View Collision";
            this.checkBoxViewCollision.UseVisualStyleBackColor = true;
            this.checkBoxViewCollision.CheckedChanged += new System.EventHandler(this.checkBoxViewCollision_CheckedChanged);
            // 
            // checkBoxViewAngle
            // 
            this.checkBoxViewAngle.AutoSize = true;
            this.checkBoxViewAngle.Location = new System.Drawing.Point(162, 19);
            this.checkBoxViewAngle.Name = "checkBoxViewAngle";
            this.checkBoxViewAngle.Size = new System.Drawing.Size(79, 17);
            this.checkBoxViewAngle.TabIndex = 1;
            this.checkBoxViewAngle.Text = "View Angle";
            this.checkBoxViewAngle.UseVisualStyleBackColor = true;
            this.checkBoxViewAngle.CheckedChanged += new System.EventHandler(this.checkBoxViewAngle_CheckedChanged);
            // 
            // labelAngle
            // 
            this.labelAngle.AutoSize = true;
            this.labelAngle.Location = new System.Drawing.Point(6, 177);
            this.labelAngle.Name = "labelAngle";
            this.labelAngle.Size = new System.Drawing.Size(37, 13);
            this.labelAngle.TabIndex = 2;
            this.labelAngle.Text = "Angle:";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(73, 175);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(83, 20);
            this.numericUpDown1.TabIndex = 1;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelTileCollision.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newTilesetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelTileID;
        private TilesListViewer tilesListViewer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private DevicePanel graphicsPanelTileCollision;
        private System.Windows.Forms.CheckBox checkBoxViewCollision;
        private System.Windows.Forms.CheckBox checkBoxViewAngle;
        private System.Windows.Forms.Label labelAngle;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Panel panelTileCollision;
        private System.Windows.Forms.CheckBox checkBoxViewTile;
        private System.Windows.Forms.ToolStripMenuItem autoTileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem forSelectedTileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem forAllTilesToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.ToolStripMenuItem changeTileCountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadTilesheetToolStripMenuItem;
        private System.Windows.Forms.Label label3;
    }
}

