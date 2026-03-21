using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace HatchTileCollisionEditor {
    public partial class TilesListViewer : UserControl, IDrawArea {
        public static class Prompt {
            public static string ShowDialog(string text, string caption) {
                Form prompt = new Form() {
                    Width = 500,
                    Height = 150,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    Text = caption,
                    StartPosition = FormStartPosition.CenterScreen
                };
                Label textLabel = new Label() { Left = 50, Top = 20, Text = text };
                TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
                Button confirmation = new Button() { Text = "Ok", Left = 350, Width = 100, Top = 70, DialogResult = DialogResult.OK };
                confirmation.Click += (sender, e) => { prompt.Close(); };
                prompt.Controls.Add(textBox);
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(textLabel);
                prompt.AcceptButton = confirmation;

                return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
        }

        public TexturedImage Tilesheet = null;
        public HatchTileCollision TileCollisions = null;

        public Form1 mainForm = null;

        public int TileWidth = 16;
        public int TileHeight = 16;
        public int TileSeparationX = 0;
        public int TileSeparationY = 0;

        public int TileColumns = 1;
        public int TileRows = 1;
        
        int TileScaleInternal = 2;
        public int TileScale { get { return TileScaleInternal; } set { TileScaleInternal = value; AdjustControls(); } }

        public int BorderSize = 1;

        public int SelectedTile = -1;

        public int HighlightStart = -1;
        public int HighlightEnd = -1;

        public Action<int> TileDoubleClick;

        public Point mouseDownPos;

        public bool Switchable = false;
        public int[] Remapping = new int[0x400];
        public int[] Flips = new int[0x400];

        bool _flipHorizontal;
        bool _flipVertical;
        
        public bool FlipHorizontal { get { return _flipHorizontal; } set { _flipHorizontal = value; graphicPanel.Render(); } }
        public bool FlipVertical { get { return _flipVertical; } set { _flipVertical = value; graphicPanel.Render(); } }

        public TilesListViewer() {
            InitializeComponent();

            graphicPanel.Init(this);

            for (int i = 0; i < 0x400; i++)
                Remapping[i] = i;
            for (int i = 0; i < 0x400; i++)
                Flips[i] = 0;
        }

        public void SetTileSize(int tileWidth, int tileHeight) {
            TileWidth = tileWidth;
            TileHeight = tileHeight;

            AdjustControls();
        }

        public void UpdateTilesheet(TexturedImage texturedImage, int tileWidth, int tileHeight, int tileSepX, int tileSepY) {
            Tilesheet = texturedImage;
            tileSepX = 0;
            tileSepY = 0;

            TileColumns = texturedImage.Width / tileWidth;
            TileRows = texturedImage.Height / tileHeight;

            SetTileSize(tileWidth, tileHeight);
        }

        private void ResizeGraphicPanel(int width = 0, int height = 0) {
            graphicPanel.Width = width;
            graphicPanel.Height = height;
        }

        public void GetHighlightBounds(out int start, out int end) {
            start = Math.Min(HighlightStart, HighlightEnd);
            end = Math.Max(HighlightStart, HighlightEnd);
        }



        private void panel1_Resize(object sender, EventArgs e) {
            AdjustControls();
        }

        public void AdjustControls() {
            int panelWidth = (panel1.Width / TileScale);
            int panelHeight = (panel1.Height / TileScale);

            int panelTileWidth = TileWidth + BorderSize;
            int panelTileHeight = TileHeight + BorderSize;
            int panelTilesPerLine = (panelWidth - BorderSize) / panelTileWidth;
            if (panelTilesPerLine < 1) {
                panelTilesPerLine = 1;
            }

            if (TileCollisions == null)
                return;

            vScrollBar1.Maximum = (((TileCollisions.Tiles.Count + panelTilesPerLine - 1) / panelTilesPerLine) * panelTileHeight + BorderSize) * TileScale;
            vScrollBar1.LargeChange = Math.Min(panel1.Height, vScrollBar1.Maximum);
            if (vScrollBar1.LargeChange == vScrollBar1.Maximum)
                vScrollBar1.Enabled = false;
            else
                vScrollBar1.Enabled = true;
            vScrollBar1.SmallChange = panelTileHeight * TileScale;
            vScrollBar1.Value = Math.Min(vScrollBar1.Value, vScrollBar1.Maximum - vScrollBar1.LargeChange);

            graphicPanel.DrawWidth = panel1.Width;
            graphicPanel.DrawHeight = Math.Max(vScrollBar1.Maximum, panel1.Height);
            while (panel1.Width > graphicPanel.Width)
                graphicPanel.Width *= 2;
            while (panel1.Height > graphicPanel.Height)
                graphicPanel.Height *= 2;
            graphicPanel.Render();
        }
        public double GetZoomX() {
            return TileScale;
        }
        public double GetZoomY() {
            return TileScale;
        }
        public Rectangle GetScreen() {
            return new Rectangle(0, vScrollBar1.Value, graphicPanel.DrawWidth, graphicPanel.DrawHeight);
        }

        private int GetTileAt(int x, int y) {
            int panelWidth = (int)(panel1.Width / TileScale);
            int panelHeight = (int)(panel1.Height / TileScale);

            int panelTileWidth = TileWidth + BorderSize;
            int panelTileHeight = TileHeight + BorderSize;
            int panelTilesPerLine = (panelWidth - BorderSize) / panelTileWidth;
            if (panelTilesPerLine < 1) {
                panelTilesPerLine = 1;
            }

            int tile_number = ((y / panelTileHeight / TileScale) * panelTilesPerLine) + (x / panelTileWidth / TileScale);

            int selectedTile = -1;
            if (x / panelTileWidth / GetZoomX() < panelTilesPerLine) {
                selectedTile = tile_number;
            }
            if (selectedTile < 0) {
                selectedTile = 0;
            }
            if (selectedTile > TileCollisions.Tiles.Count - 1) {
                selectedTile = TileCollisions.Tiles.Count - 1;
            }

            return selectedTile;
        }
        private void ClickTile(int x, int y) {
            if (x < 0 || y < 0)
                return;

            int selectedTile = SelectedTile;

            SelectedTile = GetTileAt(x, y);
            HighlightEnd = HighlightStart = SelectedTile;

            if (selectedTile != SelectedTile) {
                TileIndexChanged?.Invoke(this, EventArgs.Empty);
            }

            graphicPanel.Render();
        }

        private void vScrollBar1_ValueChanged(object sender, EventArgs e) {
            graphicPanel.Render();
        }



        // Drawing functions
        private void DrawRectangle(int x, int y, int w, int h, Color color) {
            graphicPanel.DrawLine(x, y, x + w, y, color);
            graphicPanel.DrawLine(x, y + h - 1, x + w, y + h - 1, color);

            graphicPanel.DrawLine(x, y + 1, x, y + h - 1, color);
            graphicPanel.DrawLine(x + w - 1, y + 1, x + w - 1, y + h - 1, color);
        }
        private void DrawLineDown(int x, int y, int h, Color color) {
            graphicPanel.DrawLine(x, y, x, y + h, color);
        }
        private void DrawLineRight(int x, int y, int w, Color color) {
            graphicPanel.DrawLine(x, y, x + w, y, color);
        }
        private void DrawRightTriangle(int x, int y, int s, Color color) {
            for (int h = s; h > 0; h--) {
                DrawLineDown(x, y, h, color);
                x++;
            }
        }
        private void graphicPanel_OnRender(object sender, DeviceEventArgs e) {
            if (TileCollisions == null)
                return;

            int panelWidth = (int)(panel1.Width / GetZoomX());
            int panelHeight = (int)(panel1.Height / GetZoomY());

            int panelTileWidth = TileWidth + BorderSize;
            int panelTileHeight = TileHeight + BorderSize;
            int panelTilesPerLine = (panelWidth - BorderSize) / panelTileWidth;
            if (panelTilesPerLine < 1) {
                panelTilesPerLine = 1;
            }

            int panelTileLineTotal = ((TileCollisions.Tiles.Count + panelTilesPerLine - 1) / panelTilesPerLine);

            int scrollY = (int)(vScrollBar1.Value / GetZoomY());
            int scrollYend = (int)((vScrollBar1.Value + panel1.Height) / GetZoomY());
            
            int viewY = (scrollY / panelTileHeight) * panelTilesPerLine;
            int viewYend = (scrollYend / panelTileHeight + 1) * panelTilesPerLine;

            // Draw tiles
            for (int i = viewY; i < viewYend && i < TileCollisions.Tiles.Count; ++i) {
                int dst_x = (i % panelTilesPerLine) * panelTileWidth;
                int dst_y = (i / panelTilesPerLine) * panelTileHeight;

                {
                    int _x = dst_x + BorderSize;
                    int _y = dst_y + BorderSize;
                    Color ah = mainForm.blackBG ? Color.Black : Color.White;
                    graphicPanel.DrawRectangle(_x, _y, _x + TileCollisions.TileWidth, _y + TileCollisions.TileHeight, ah);
                }

                if (Tilesheet != null && mainForm.viewTile) {
                    int src_x = (i % TileColumns) * TileWidth;
                    int src_y = (i / TileColumns) * TileHeight;

                    graphicPanel.DrawBitmap(Tilesheet.GetTexture(graphicPanel._device, new Rectangle(src_x, src_y, TileWidth, TileHeight), _flipHorizontal, _flipVertical),
                        dst_x + BorderSize, dst_y + BorderSize, TileWidth, TileHeight, false, 255);
                }
                else {
                    /*
                    // Draw red X
                    graphicPanel.DrawLine(
                        dst_x + BorderSize,
                        dst_y + BorderSize,
                        dst_x + panelTileWidth - BorderSize,
                        dst_y + panelTileHeight - BorderSize,
                        System.Drawing.Color.Red);
                    graphicPanel.DrawLine(
                        dst_x + BorderSize,
                        dst_y + panelTileHeight - BorderSize,
                        dst_x + panelTileWidth - BorderSize,
                        dst_y + BorderSize,
                        System.Drawing.Color.Red);
                    //*/
                }

                if (mainForm.viewCollision) {
                    int _x = dst_x + BorderSize;
                    int _y = dst_y + BorderSize;

                    Color ah = mainForm.blackBG ? Color.White : Color.Black;
                    int width = TileCollisions.TileWidth;
                    int height = TileCollisions.TileHeight;
                    for (int c = 0; c < width; c++) {
                        if (TileCollisions.Tiles[i].HasCollision[c]) {
                            int col = TileCollisions.Tiles[i].Collision[c];
                            if (TileCollisions.Tiles[i].IsCeiling)
                                graphicPanel.DrawRectangle(_x + c, _y, _x + c + 1, _y + col, ah);
                            else
                                graphicPanel.DrawRectangle(_x + c, _y + height - col, _x + c + 1, _y + height, ah);
                        }
                    }
                }
            }

            // Draw borders vertically
            int lineEnd = Math.Min(scrollYend, panelTileLineTotal * panelTileHeight);
            for (int i = 0; i < panelTilesPerLine + 1; ++i) {
                graphicPanel.DrawLine(i * panelTileWidth, scrollY, i * panelTileWidth, lineEnd, System.Drawing.Color.Black);
            }
            // Draw borders horizontally
            for (int i = viewY / panelTilesPerLine; i < viewYend / panelTilesPerLine + 1; ++i) {
                graphicPanel.DrawLine(
                    0, i * panelTileHeight,
                    panelTilesPerLine * panelTileWidth, i * panelTileHeight,
                    System.Drawing.Color.Black);
            }

            // Draw selected tile
            if (SelectedTile != -1) {
                Color colorInner = Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF);
                Color colorOuter = Color.FromArgb(0xFF, 0x00, 0x00, 0x00);
                int cx, cy, x, y;
                cx = SelectedTile % panelTilesPerLine;
                cy = SelectedTile / panelTilesPerLine;
                x = cx * panelTileWidth;
                y = cy * panelTileHeight;
                DrawRightTriangle(
                    x, y, 5,
                    colorOuter);
                DrawRightTriangle(
                    x, y, 4,
                    colorInner);
            }
            
            // Draw selected tile highlight
            if (HighlightStart != -1) {
                Color colorInner = Color.FromArgb(0xC0, 0xFF, 0x00, 0x00);
                Color colorOuter = Color.FromArgb(0xC0, 0x00, 0x00, 0x00);
                int indexStart = Math.Min(HighlightStart, HighlightEnd);
                int indexEnd = Math.Max(HighlightStart, HighlightEnd);
                int w = TileWidth + BorderSize * 2;
                int h = TileHeight + BorderSize * 2;

                // 1: top-left
                // 2: top
                // 4: top-right
                // 8: left
                // 16: right
                // 32: bottom-left
                // 64: bottom
                // 128: bottom-right

                int cx, cy, x, y, bitFlag;
                for (var i = indexStart; i <= indexEnd; i++) {
                    bitFlag = 0;
                    cx = i % panelTilesPerLine;
                    cy = i / panelTilesPerLine;
                    x = cx * panelTileWidth;
                    y = cy * panelTileHeight;

                    // Top side
                    if (isWithinHighlight(cx, cy - 1))
                        bitFlag |= 0b00000010;
                    // Left side
                    if (isWithinHighlight(cx - 1, cy))
                        bitFlag |= 0b00001000;
                    // Right side
                    if (isWithinHighlight(cx + 1, cy))
                        bitFlag |= 0b00010000;
                    // Bottom side
                    if (isWithinHighlight(cx, cy + 1))
                        bitFlag |= 0b01000000;
                    // Draw top-left
                    if (isWithinHighlight(cx - 1, cy - 1))
                        bitFlag |= 0b00000001;
                    // Draw top-right
                    if (isWithinHighlight(cx + 1, cy - 1))
                        bitFlag |= 0b00000100;
                    // Draw bottom-left
                    if (isWithinHighlight(cx - 1, cy + 1))
                        bitFlag |= 0b00100000;
                    // Draw bottom-right
                    if (isWithinHighlight(cx + 1, cy + 1))
                        bitFlag |= 0b10000000;

                    // Top
                    if ((bitFlag & 0b00000010) == 0) {
                        DrawLineRight(x + 2, y - 1, w - 4, colorInner);
                        DrawLineRight(x + 2, y - 2, w - 4, colorOuter);
                    }
                    // Left
                    if ((bitFlag & 0b00001000) == 0) {
                        DrawLineDown(x - 1, y + 2, h - 4, colorInner);
                        DrawLineDown(x - 2, y + 2, h - 4, colorOuter);
                    }
                    // Right
                    if ((bitFlag & 0b00010000) == 0) {
                        DrawLineDown(x + panelTileWidth + 1, y + 2, h - 4, colorInner);
                        DrawLineDown(x + panelTileWidth + 2, y + 2, h - 4, colorOuter);
                    }
                    // Bottom
                    if ((bitFlag & 0b01000000) == 0) {
                        DrawLineRight(x + 2, y + panelTileHeight + 1, w - 4, colorInner);
                        DrawLineRight(x + 2, y + panelTileHeight + 2, w - 4, colorOuter);
                    }

                    // Draw top-left corner
                    if ((bitFlag & 0b00001011) == 0b0000) {
                        DrawLineRight(x - 1, y - 1, 3, colorInner);
                        DrawLineDown(x - 1, y, 2, colorInner);

                        DrawLineRight(x - 2, y - 2, 4, colorOuter);
                        DrawLineDown(x - 2, y - 1, 3, colorOuter);
                    }
                    // Draw top-left left connector
                    else if ((bitFlag & 0b00001011) == 0b1000) {
                        DrawLineRight(x, y - 1, 2, colorInner);
                        DrawLineRight(x, y - 2, 2, colorOuter);
                    }
                    // Draw top-left top connector
                    else if ((bitFlag & 0b00001011) == 0b10) {
                        // int x2 = x + panelTileWidth;
                        // int y2 = y + panelTileHeight;
                        // DrawLineDown(x2 + 1, y2 - 2, 3, colorInner);
                        // DrawLineDown(x2 + 2, y2 - 2, 3, colorOuter);
                    }

                    // Draw top-right
                    if ((bitFlag & 0b00010110) == 0) {
                        int x2 = x + panelTileWidth - 1;
                        DrawLineRight(x2, y - 1, 3, colorInner);
                        DrawLineDown(x2 + 2, y, 2, colorInner);

                        DrawLineRight(x2, y - 2, 4, colorOuter);
                        DrawLineDown(x2 + 3, y - 1, 3, colorOuter);
                    }
                    // Draw top-right right connector
                    else if ((bitFlag & 0b00010110) == 0b10000) {
                        int x2 = x + panelTileWidth - 1;
                        DrawLineRight(x2, y - 1, 1, colorInner);
                        DrawLineRight(x2, y - 2, 1, colorOuter);
                    }
                    // Draw top-right top connector
                    else if ((bitFlag & 0b00010110) == 0b10) {
                        int x2 = x + panelTileWidth;
                        // int y2 = y + panelTileHeight;
                        DrawLineDown(x2 + 1, y, 2, colorInner);
                        DrawLineDown(x2 + 2, y, 2, colorOuter);
                    }

                    // Draw bottom-left corner
                    if ((bitFlag & 0b01101000) == 0b0000) {
                        int y2 = y + panelTileHeight + 1;
                        DrawLineRight(x - 1, y2, 3, colorInner);
                        DrawLineDown(x - 1, y2 - 2, 2, colorInner);

                        DrawLineRight(x - 2, y2 + 1, 4, colorOuter);
                        DrawLineDown(x - 2, y2 - 2, 4, colorOuter);
                    }
                    // Draw bottom-left left connector
                    else if ((bitFlag & 0b01101000) == 0b1000) {
                        int y2 = y + panelTileHeight;
                        DrawLineRight(x, y2 + 1, 2, colorInner);
                        DrawLineRight(x, y2 + 2, 2, colorOuter);
                    }
                    // Draw bottom-left bottom connector
                    else if ((bitFlag & 0b01101000) == 0b01000000) {
                        int y2 = y + panelTileHeight - 1;
                        DrawLineDown(x - 1, y2 - 2, 2, colorInner);
                        DrawLineDown(x - 2, y2 - 2, 4, colorOuter);
                    }
                    
                    // Draw bottom-right
                    if ((bitFlag & 0b11010000) == 0) {
                        int x2 = x + panelTileWidth - 1;
                        int y2 = y + panelTileHeight;
                        DrawLineRight(x2, y2 + 1, 2, colorInner);
                        DrawLineRight(x2, y2 + 2, 3, colorOuter);

                        DrawLineDown(x2 + 2, y2 - 1, 3, colorInner);
                        DrawLineDown(x2 + 3, y2 - 1, 4, colorOuter);
                    }
                    // Draw bottom-right right connector
                    else if ((bitFlag & 0b11010000) == 0b10000) {
                        int x2 = x + panelTileWidth - 1;
                        int y2 = y + panelTileHeight;
                        DrawLineRight(x2, y2 + 1, 2, colorInner);
                        DrawLineRight(x2, y2 + 2, 2, colorOuter);
                    }
                    // Draw bottom-right bottom connector
                    else if ((bitFlag & 0b11010000) == 0b01000000) {
                        int x2 = x + panelTileWidth;
                        int y2 = y + panelTileHeight;
                        DrawLineDown(x2 + 1, y2 - 1, 1, colorInner);
                        DrawLineDown(x2 + 2, y2 - 1, 1, colorOuter);
                    }

                }
            }
            
        }
        private bool isWithinHighlight(int x, int y) {
            int panelWidth = (int)(panel1.Width / GetZoomX());
            int panelHeight = (int)(panel1.Height / GetZoomY());

            int panelTileWidth = TileWidth + BorderSize;
            int panelTileHeight = TileHeight + BorderSize;
            int panelTilesPerLine = (panelWidth - BorderSize) / panelTileWidth;
            if (panelTilesPerLine < 1) {
                panelTilesPerLine = 1;
            }

            int panelTileLineTotal = ((TileCollisions.Tiles.Count + panelTilesPerLine - 1) / panelTilesPerLine);

            if (x < 0)
                return false;
            if (x >= panelTilesPerLine)
                return false;
            if (y < 0)
                return false;
            if (y > panelTileLineTotal)
                return false;

            int index = x + y * panelTilesPerLine;
            if (index < 0)
                return false;
            if (index >= TileCollisions.Tiles.Count)
                return false;
            if (index < Math.Min(HighlightStart, HighlightEnd))
                return false;
            if (index > Math.Max(HighlightStart, HighlightEnd))
                return false;

            return true;
        }

        // Graphic Panel Input Events
        private void graphicPanel_MouseWheel(object sender, MouseEventArgs e) {
            vScrollBar1.Value = Math.Max(Math.Min(vScrollBar1.Value - (e.Delta * vScrollBar1.SmallChange / 120), vScrollBar1.Maximum - vScrollBar1.LargeChange), 0);
        }
        private void graphicPanel_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                ClickTile(e.X, e.Y);
                mouseDownPos = e.Location;
            }
            else if (e.Button == MouseButtons.Right) {
                ClickTile(e.X, e.Y);
                SelectedTile = -1;
                graphicPanel.Render();
            }
        }
        private void graphicPanel_MouseDoubleClick(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                ClickTile(e.X, e.Y);
                if (SelectedTile != -1 && TileDoubleClick != null) {
                    TileDoubleClick(SelectedTile);
                }
            }
        }
        private void graphicPanel_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                dynamic dx = e.X - mouseDownPos.X;
                dynamic dy = e.Y - mouseDownPos.Y;
                if (Math.Abs(dx) >= SystemInformation.DoubleClickSize.Width || Math.Abs(dy) >= SystemInformation.DoubleClickSize.Height) {
                    if (HighlightStart != -1) {
                        //DoDragDrop(val, DragDropEffects.Move);

                        HighlightEnd = GetTileAt(e.X, e.Y);
                        graphicPanel.Render();
                    }
                }
            }
        }
        private void graphicPanel_MouseUp(object sender, MouseEventArgs e) {
        }
        private void graphicPanel_DragEnter(object sender, DragEventArgs e) {
            e.Effect = DragDropEffects.Move;
        }
        private void graphicPanel_KeyDown(object sender, KeyEventArgs e) {
            if (e.Modifiers == Keys.Control) {
                // Copy
                if (e.KeyCode == Keys.C) {
                    if (HighlightStart != -1) {
                        int indexStart = Math.Min(HighlightStart, HighlightEnd);
                        int indexEnd = Math.Max(HighlightStart, HighlightEnd);
                        int indexCount = indexEnd - indexStart + 1;
                        using (MemoryStream stream = new MemoryStream()) {
                            using (BinaryWriter writer = new BinaryWriter(stream)) {
                                writer.Write(0xBEEFCAFE);
                                writer.Write((int)(TileCollisions.TileWidth));
                                writer.Write((int)(TileCollisions.TileHeight));
                                writer.Write(indexCount);
                                for (int i = indexStart; i <= indexEnd && i < TileCollisions.Tiles.Count; i++)
                                    TileCollisions.WriteTile(writer, TileCollisions.Tiles[i]);

                            }

                            DataObject data = new DataObject();
                            data.SetData(typeof(byte[]), stream.ToArray());
                            Clipboard.SetDataObject(data, true);
                        }
                    }
                }
                // Cut
                else if (e.KeyCode == Keys.X) {
                    if (HighlightStart != -1) {
                        int indexStart = Math.Min(HighlightStart, HighlightEnd);
                        int indexEnd = Math.Max(HighlightStart, HighlightEnd);
                        int indexCount = indexEnd - indexStart + 1;
                        using (MemoryStream stream = new MemoryStream()) {
                            using (BinaryWriter writer = new BinaryWriter(stream)) {
                                writer.Write(0xBEEFCAFE);
                                writer.Write((int)(TileCollisions.TileWidth));
                                writer.Write((int)(TileCollisions.TileHeight));
                                writer.Write(indexCount);
                                for (int i = indexStart; i <= indexEnd && i < TileCollisions.Tiles.Count; i++)
                                    TileCollisions.WriteTile(writer, TileCollisions.Tiles[i]);

                            }

                            DataObject data = new DataObject();
                            data.SetData(typeof(byte[]), stream.ToArray());
                            Clipboard.SetDataObject(data, true);
                        }

                        for (int i = indexStart; i <= indexEnd && i < TileCollisions.Tiles.Count; i++) {
                            TileCollisions.Tiles[i] = new HatchTileCollision.TileCol(TileCollisions.TileWidth);
                        }
                        graphicPanel.Render();
                    }
                }
                // Paste
                else if (e.KeyCode == Keys.V) {
                    if (HighlightStart != -1 && SelectedTile != -1) {
                        IDataObject data = Clipboard.GetDataObject();
                        using (MemoryStream stream = new MemoryStream((byte[])data.GetData(typeof(byte[])))) {
                            using (BinaryReader reader = new BinaryReader(stream)) {
                                if (reader.ReadUInt32() != 0xBEEFCAFE)
                                    return;

                                if (reader.ReadInt32() != TileCollisions.TileWidth)
                                    return;

                                if (reader.ReadInt32() != TileCollisions.TileHeight)
                                    return;

                                int indexStart = SelectedTile;
                                int indexCount = reader.ReadInt32();
                                for (int i = indexStart; i < indexStart + indexCount && i < TileCollisions.Tiles.Count; i++)
                                    TileCollisions.ReadTile(reader, TileCollisions.Tiles[i]);

                            }
                        }
                        graphicPanel.Render();
                    }
                }
            }
            /*
            if (Switchable && SelectedTile != -1) {
                if (e.KeyCode == Keys.Up) {
                    Flips[SelectedTile] ^= 0x2;
                    using (BinaryWriter writer = new BinaryWriter(File.Open(filename, FileMode.Create))) {
                        for (int i = 0; i < 0x400; i++)
                            writer.Write(Remapping[i]);
                        for (int i = 0; i < 0x400; i++)
                            writer.Write(Flips[i]);

                    }
                    SelectedTile = -1;
                    graphicPanel.Render();
                }
                if (e.KeyCode == Keys.Right) {
                    Flips[SelectedTile] ^= 0x1;
                    using (BinaryWriter writer = new BinaryWriter(File.Open(filename, FileMode.Create))) {
                        for (int i = 0; i < 0x400; i++)
                            writer.Write(Remapping[i]);
                        for (int i = 0; i < 0x400; i++)
                            writer.Write(Flips[i]);

                    }
                    SelectedTile = -1;
                    graphicPanel.Render();
                }
            }
            //*/
        }
        private void graphicPanel_Resize(object sender, EventArgs e) {
            graphicPanel.ResetDevice();
        }


        public new void Dispose() {
            graphicPanel.Dispose();
            base.Dispose();
        }
        public void DisposeTextures() {

        }

        public event EventHandler TileIndexChanged;
    }
}

