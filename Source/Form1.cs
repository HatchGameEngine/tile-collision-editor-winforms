using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HatchTileCollisionEditor {
    public partial class Form1 : Form, IDrawArea {
        TexturedImage Tilesheet = null;
        int SelectedTileID = -1;

        HatchTileCollision hatchTileCollision;

        public bool blackBG = true;
        public bool viewCollision = true;
        public bool viewAngle = false;
        public bool viewTile = true;

        string CurrentFilename = "";

        public Form1() {
            InitializeComponent();

            graphicsPanelTileCollision.Init(this);
            tilesListViewer1.TileIndexChanged += new System.EventHandler(this.tilesListViewer1_TileIndexChanged);


            hatchTileCollision = new HatchTileCollision(16, 16, 0x400);

            tilesListViewer1.mainForm = this;
            tilesListViewer1.TileCollisions = hatchTileCollision;
            
            graphicsPanelTileCollision.DrawWidth = 150;
            graphicsPanelTileCollision.DrawHeight = 150;
            graphicsPanelTileCollision.Render();

            this.Text = "Hatch Collision Editor - " + CurrentFilename;

            tilesListViewer1.AdjustControls();
        }


        public void New() {
            int width = 16;
            int height = 16;

            if (ShowInputDialog(ref width, "Tile Width?", 8, 128) != DialogResult.OK)
                return;
            if (ShowInputDialog(ref height, "Tile Height?", 8, 128) != DialogResult.OK)
                return;

            this.Text = "Hatch Collision Editor - " + "<untitled>";

            hatchTileCollision = new HatchTileCollision(width, height, 0x400);
            tilesListViewer1.SetTileSize(width, height);
            UpdateTileColRef();
        }
        public void Open(string filename) {
            SelectedTileID = -1;
            CurrentFilename = filename;
            this.Text = "Hatch Collision Editor - " + CurrentFilename;

            try {
                using (FileStream stream = new FileStream(filename, FileMode.Open)) {
                    using (BinaryReader reader = new BinaryReader(stream, Encoding.Default, true)) {
                        hatchTileCollision.Read(reader);
                    }
                }
            }
            catch (ArgumentException err) {
                MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tilesListViewer1.SetTileSize(hatchTileCollision.TileWidth, hatchTileCollision.TileHeight);
            UpdateTileColRef();
        }
        public void Save(string filename) {
            CurrentFilename = filename;
            this.Text = "Hatch Collision Editor - " + CurrentFilename;
            using (FileStream stream = new FileStream(filename, FileMode.OpenOrCreate)) {
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.Default, true)) {
                    hatchTileCollision.Write(writer);
                }
            }
            tilesListViewer1.AdjustControls();
            UpdateTileColRef();
        }

        public void LoadTilesheet(string filename) {
            Tilesheet = new TexturedImage(filename);
            tilesListViewer1.UpdateTilesheet(Tilesheet.Clone(), hatchTileCollision.TileWidth, hatchTileCollision.TileHeight, 0, 0);
            graphicsPanelTileCollision.Render();
            tilesListViewer1.Refresh();
        }
        public void UpdateTileColRef() {
            tilesListViewer1.TileCollisions = hatchTileCollision;
            graphicsPanelTileCollision.Render();
            tilesListViewer1.Refresh();
        }

        public void NewSelectedTileID() {
            labelTileID.Text = "Tile ID: " + SelectedTileID;
            numericUpDown1.Value = hatchTileCollision.Tiles[SelectedTileID].Angle;
            checkBox1.Checked = hatchTileCollision.Tiles[SelectedTileID].IsCeiling;
        }

        private void tilesListViewer1_TileIndexChanged(object sender, EventArgs e) {
            SelectedTileID = tilesListViewer1.SelectedTile;

            NewSelectedTileID();

            graphicsPanelTileCollision.ResetDevice();
            graphicsPanelTileCollision.Render();
        }

        private void graphicPanel_MouseWheel(object sender, MouseEventArgs e) {
            
        }

        private void graphicPanel_Resize(object sender, EventArgs e) {
            graphicsPanelTileCollision.ResetDevice();
        }

        private void graphicPanel_OnRender(object sender, DeviceEventArgs e) {
            graphicsPanelTileCollision.DrawRectangle(0, 0, hatchTileCollision.TileWidth, hatchTileCollision.TileHeight, blackBG ? Color.Black : Color.White);

            if (SelectedTileID < 0)
                return;

            if (Tilesheet != null) {
                bool _flipHorizontal = false;
                bool _flipVertical = false;
                int src_x = (SelectedTileID % tilesListViewer1.TileColumns) * tilesListViewer1.TileWidth;
                int src_y = (SelectedTileID / tilesListViewer1.TileColumns) * tilesListViewer1.TileHeight;

                if (viewTile) {
                    graphicsPanelTileCollision.DrawBitmap(Tilesheet.GetTexture(graphicsPanelTileCollision._device,
                        new Rectangle(src_x, src_y, tilesListViewer1.TileWidth, tilesListViewer1.TileHeight), _flipHorizontal, _flipVertical),
                                0, 0, tilesListViewer1.TileWidth, tilesListViewer1.TileHeight, false, 255);
                }
            }

            if (viewCollision) {
                Color ah = blackBG ? Color.White : Color.Black;
                int size = hatchTileCollision.TileWidth;
                for (int i = 0; i < size; i++) {
                    if (hatchTileCollision.Tiles[SelectedTileID].HasCollision[i]) {
                        int col = hatchTileCollision.Tiles[SelectedTileID].Collision[i];
                        if (hatchTileCollision.Tiles[SelectedTileID].IsCeiling)
                            graphicsPanelTileCollision.DrawRectangle(i, 0, i + 1, col, ah);
                        else
                            graphicsPanelTileCollision.DrawRectangle(i, size - col, i + 1, size, ah);
                    }
                }
            }

            if (viewAngle) {
                Color ah = Color.Red;
                int width = hatchTileCollision.TileWidth;
                int height = hatchTileCollision.TileHeight;
                int angle = hatchTileCollision.Tiles[SelectedTileID].Angle;
                if (angle == 255)
                    angle = 0;
                double realAngle = angle * Math.PI / 128;
                graphicsPanelTileCollision.DrawArrow(width / 2, height / 2, (int)(width / 2 + Math.Sin(realAngle) * width / 2), (int)(height / 2 - Math.Cos(realAngle) * height / 2), ah);
            }
        }

        private void graphicPanel_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                int x = (int)(e.X / GetZoomX());
                int y = (int)(e.Y / GetZoomY());
                if (x < 0 || x >= hatchTileCollision.TileWidth || y < 0 || y >= hatchTileCollision.TileHeight)
                    return;

                if (SelectedTileID > -1) {
                    int size = hatchTileCollision.TileHeight;
                    if (hatchTileCollision.Tiles[SelectedTileID].IsCeiling)
                        hatchTileCollision.Tiles[SelectedTileID].Collision[x] = y + 1;
                    else
                        hatchTileCollision.Tiles[SelectedTileID].Collision[x] = size - y;
                    hatchTileCollision.Tiles[SelectedTileID].HasCollision[x] = true;
                    graphicsPanelTileCollision.Render();
                    tilesListViewer1.Refresh();
                }
            }
            else if (e.Button == MouseButtons.Right) {
                int x = (int)(e.X / GetZoomX());
                int y = (int)(e.Y / GetZoomY());
                if (x < 0 || x >= hatchTileCollision.TileWidth || y < 0 || y >= hatchTileCollision.TileHeight)
                    return;

                if (SelectedTileID > -1) {
                    hatchTileCollision.Tiles[SelectedTileID].Collision[x] = 0;
                    hatchTileCollision.Tiles[SelectedTileID].HasCollision[x] = false;
                    graphicsPanelTileCollision.Render();
                    tilesListViewer1.Refresh();
                }
            }
            else if (e.Button == MouseButtons.Middle) {
                blackBG = !blackBG;
                graphicsPanelTileCollision.Render();
                tilesListViewer1.Refresh();
            }
        }

        private void graphicPanel_MouseDoubleClick(object sender, MouseEventArgs e) {
            
        }

        private void graphicPanel_MouseUp(object sender, MouseEventArgs e) {
        }

        private void graphicPanel_DragEnter(object sender, DragEventArgs e) {
            e.Effect = DragDropEffects.Move;
        }

        private void graphicPanel_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right) {
                graphicPanel_MouseDown(sender, e);
            }
        }

        private void graphicPanel_KeyDown(object sender, KeyEventArgs e) {
            
        }

        public void DisposeTextures() {
            Tilesheet?.DisposeTextures();
        }
        public Rectangle GetScreen() {
            return new Rectangle(0, 0, graphicsPanelTileCollision.Width, graphicsPanelTileCollision.Height);
        }

        public double GetZoomX() {
            return graphicsPanelTileCollision.Width / hatchTileCollision.TileWidth;
        }

        public double GetZoomY() {
            return graphicsPanelTileCollision.Height / hatchTileCollision.TileHeight;
        }

        private void checkBoxViewAngle_CheckedChanged(object sender, EventArgs e) {
            viewAngle = !viewAngle;
            graphicsPanelTileCollision.Render();
            tilesListViewer1.Refresh();
        }

        private void checkBoxViewCollision_CheckedChanged(object sender, EventArgs e) {
            viewCollision = checkBoxViewCollision.Checked;
            graphicsPanelTileCollision.Render();
            tilesListViewer1.Refresh();
        }

        private void checkBoxViewTile_CheckedChanged(object sender, EventArgs e) {
            viewTile = checkBoxViewTile.Checked;
            graphicsPanelTileCollision.Render();
            tilesListViewer1.Refresh();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e) {
            if (SelectedTileID > -1) {
                hatchTileCollision.Tiles[SelectedTileID].Angle = (int)numericUpDown1.Value;
                graphicsPanelTileCollision.Render();
                tilesListViewer1.Refresh();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e) {
            if (SelectedTileID > -1) {
                hatchTileCollision.Tiles[SelectedTileID].IsCeiling = checkBox1.Checked;
                graphicsPanelTileCollision.Render();
                tilesListViewer1.Refresh();
            }
        }

        private void newTilesetToolStripMenuItem_Click(object sender, EventArgs e) {
            New();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e) {
            using (OpenFileDialog openFileDialog = new OpenFileDialog()) {
                openFileDialog.InitialDirectory = Environment.CurrentDirectory;

                openFileDialog.Filter = "Hatch Tile Collision Files (*.bin)|*.bin";
                openFileDialog.FilterIndex = 0;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK) {
                    Open(openFileDialog.FileName);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e) {
            if (CurrentFilename == "") {
                saveAsToolStripMenuItem_Click(sender, e);
            }
            else {
                Save(CurrentFilename);
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog()) {
                saveFileDialog.InitialDirectory = Environment.CurrentDirectory;
                if (CurrentFilename != "")
                    saveFileDialog.InitialDirectory = Path.GetDirectoryName(CurrentFilename);

                saveFileDialog.Filter = "TileCol (*.bin)|*.bin";
                saveFileDialog.FilterIndex = 2;
                saveFileDialog.RestoreDirectory = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                    Save(saveFileDialog.FileName);
                }
            }
        }

        private void changeTileCountToolStripMenuItem_Click(object sender, EventArgs e) {
            int newCount = hatchTileCollision.Tiles.Count;
            ShowInputDialog(ref newCount, "Tile Count", 1, 0x10000);

            if (newCount < hatchTileCollision.Tiles.Count) {
                hatchTileCollision.Tiles.RemoveRange(newCount, hatchTileCollision.Tiles.Count - newCount);
            }
            else {
                int toAdd = newCount - hatchTileCollision.Tiles.Count;
                for (int i = 0; i < toAdd; i++) {
                    HatchTileCollision.TileCol tileCol = new HatchTileCollision.TileCol(hatchTileCollision.TileWidth);
                    hatchTileCollision.Tiles.Add(tileCol);
                }
            }

            if (SelectedTileID > newCount - 1)
                SelectedTileID = newCount - 1;
            NewSelectedTileID();
            tilesListViewer1.SelectedTile = SelectedTileID;

            tilesListViewer1.AdjustControls();
            UpdateTileColRef();
        }

        private static DialogResult ShowInputDialog(ref int input, string title, int min, int max) {
            System.Drawing.Size size = new System.Drawing.Size(200, 70);
            Form inputBox = new Form();

            inputBox.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            inputBox.ClientSize = size;
            inputBox.Text = title;

            inputBox.StartPosition = FormStartPosition.CenterParent;

            System.Windows.Forms.NumericUpDown textBox = new NumericUpDown();
            textBox.Size = new System.Drawing.Size(size.Width - 10, 23);
            textBox.Location = new System.Drawing.Point(5, 5);
            textBox.Minimum = min;
            textBox.Maximum = max;
            textBox.Value = input;
            inputBox.Controls.Add(textBox);

            Button okButton = new Button();
            okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            okButton.Name = "okButton";
            okButton.Size = new System.Drawing.Size(75, 23);
            okButton.Text = "&OK";
            okButton.Location = new System.Drawing.Point(size.Width - 80 - 80, 39);
            inputBox.Controls.Add(okButton);

            Button cancelButton = new Button();
            cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new System.Drawing.Size(75, 23);
            cancelButton.Text = "&Cancel";
            cancelButton.Location = new System.Drawing.Point(size.Width - 80, 39);
            inputBox.Controls.Add(cancelButton);

            inputBox.AcceptButton = okButton;
            inputBox.CancelButton = cancelButton;

            DialogResult result = inputBox.ShowDialog();
            input = (int)textBox.Value;
            return result;
        }

        private void loadTilesheetToolStripMenuItem_Click(object sender, EventArgs e) {
            using (OpenFileDialog openFileDialog = new OpenFileDialog()) {
                openFileDialog.InitialDirectory = Environment.CurrentDirectory;

                openFileDialog.Filter = "PNG File (*.png)|*.png|GIF File (*.gif)|*.gif";
                openFileDialog.FilterIndex = 0;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK) {
                    LoadTilesheet(openFileDialog.FileName);
                }
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) {

        }

        private void label3_Click(object sender, EventArgs e) {

        }

        public void DoAutoTile(int i) {
            if (i < 0 || i >= hatchTileCollision.Tiles.Count || Tilesheet == null) {
                return;
            }

            int tileWidth = tilesListViewer1.TileWidth;
            int tileHeight = tilesListViewer1.TileHeight;
            int columnCount = tilesListViewer1.TileColumns;

            int tileImageX = (i % columnCount) * tileWidth;
            int tileImageY = (i / columnCount) * tileHeight;
            bool isCeiling = false;
            int angle = 0xFF;

            Bitmap bitttt = Tilesheet.GetBitmap(new Rectangle(0, 0, Tilesheet.Width, Tilesheet.Height), false, false);

            var data = bitttt.LockBits(new Rectangle(Point.Empty, Tilesheet.bitmap.Size), ImageLockMode.ReadWrite, Tilesheet.bitmap.PixelFormat);
            var pixelSize = data.PixelFormat == PixelFormat.Format32bppArgb ? 4 : 3;
            var bytes = new byte[data.Height * data.Stride];
            Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
            bitttt.UnlockBits(data);

            // Determine whether is ceiling or not.
            int topCount = 0;
            int bottomCount = 0;
            for (int p = tileImageX; p < tileImageX + tileWidth; p++) {
                int px;

                px = (p + (tileImageY) * Tilesheet.Width) * pixelSize;
                px = bytes[px + 3];
                if (px > 0)
                    topCount++;

                px = (p + (tileImageY + tileHeight - 1) * Tilesheet.Width) * pixelSize;
                px = bytes[px + 3];
                if (px > 0)
                    bottomCount++;
            }
            if (topCount > bottomCount)
                isCeiling = true;

            hatchTileCollision.Tiles[i].IsCeiling = isCeiling;
            hatchTileCollision.Tiles[i].Angle = angle;

            int firstValue = -1;
            int lastValue = -1;
            int lastDis = 0;

            // Get space lengths.
            if (isCeiling) {
                // If ceiling, start checking from bottom and vice-versa
                int fx = 0;
                for (int p = tileImageX; p < tileImageX + tileWidth; p++) {
                    int value = 0;
                    for (int c = 0, pY = (p + (tileImageY + tileHeight - 1) * Tilesheet.Width) * pixelSize; c < tileHeight; c++, pY -= (Tilesheet.Width) * pixelSize) {
                        if (bytes[pY + 3] == 0) {
                            value++;
                        }
                        else {
                            bytes[pY + 0] = 0;
                            bytes[pY + 1] = 0;
                            bytes[pY + 2] = 0;
                            bytes[pY + 3] = 0xFF;
                            // break;
                        }
                    }

                    value = tileHeight - value;
                    hatchTileCollision.Tiles[i].HasCollision[fx] = value > 0 ? true : false;
                    hatchTileCollision.Tiles[i].Collision[fx++] = value;

                    if (firstValue == -1 && value > 0 && value < tileHeight)
                        firstValue = tileHeight - value;
                    if (value > 0) {
                        lastValue = tileHeight - value;
                        lastDis--;
                    }
                }
            }
            else {
                int fx = 0;
                for (int p = tileImageX; p < tileImageX + tileWidth; p++) {
                    int value = 0;
                    for (int c = 0, pY = (p + (tileImageY) * Tilesheet.Width) * pixelSize; c < tileHeight; c++, pY += (Tilesheet.Width) * pixelSize) {
                        if (bytes[pY + 3] == 0) {
                            value++;
                        }
                        else {
                            bytes[pY + 0] = 0;
                            bytes[pY + 1] = 0;
                            bytes[pY + 2] = 0;
                            bytes[pY + 3] = 0xFF;
                            // break;
                        }
                    }

                    value = tileHeight - value;
                    hatchTileCollision.Tiles[i].HasCollision[fx] = value > 0 ? true : false;
                    hatchTileCollision.Tiles[i].Collision[fx++] = value;

                    if (firstValue == -1 && value > 0 && value < tileHeight)
                        firstValue = tileHeight - value;
                    if (value > 0) {
                        lastValue = tileHeight - value;
                        lastDis++;
                    }
                }
            }

            if (firstValue > -1 && lastValue > -1) {
                double calcAngle = Math.Atan2(-(firstValue - lastValue), lastDis) * 128.0 / Math.PI;
                calcAngle = Math.Round(calcAngle / 4) * 4;
                calcAngle = (calcAngle + 256) % 256;
                angle = (int)calcAngle;

                if (angle == 0x20)
                    angle -= 2;
                if (angle == 0xE0)
                    angle += 2;

                Console.WriteLine("Tile " + i + ": F " + firstValue + " L " + lastValue + " > " + angle.ToString("X2"));
                hatchTileCollision.Tiles[i].Angle = angle;
            }
        }

        private void forSelectedTileToolStripMenuItem_Click(object sender, EventArgs e) { 
            if (Tilesheet == null) {
                return;
            }
            
            if (tilesListViewer1.HighlightStart != -1 && tilesListViewer1.HighlightEnd != -1) {
                int start, end;
                tilesListViewer1.GetHighlightBounds(out start, out end);
                for (int i = start; i <= end; i++) {
                    DoAutoTile(i);
                }
            }
            else
                DoAutoTile(SelectedTileID);

            NewSelectedTileID();
            tilesListViewer1.AdjustControls();
            graphicsPanelTileCollision.ResetDevice();
            graphicsPanelTileCollision.Render();
        }

        private void forAllTilesToolStripMenuItem_Click(object sender, EventArgs e) {
            int start = 0;
            int end = hatchTileCollision.Tiles.Count - 1;

            if (ShowInputDialog(ref start, "Start Tile?", start, end) != DialogResult.OK)
                return;
            if (ShowInputDialog(ref end, "End Tile?", start, end) != DialogResult.OK)
                return;

            for (int i = start; i <= end; i++) {
                DoAutoTile(i);
            }

            NewSelectedTileID();
            tilesListViewer1.AdjustControls();
            graphicsPanelTileCollision.ResetDevice();
            graphicsPanelTileCollision.Render();
        }
    }
}
