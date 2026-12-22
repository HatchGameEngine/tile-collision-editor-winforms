using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatchTileCollisionEditor {
    public class HatchTileCollision {

        public int EmptyTile = 0;

        public int TileWidth = 16;
        public int TileHeight = 16;
        public List<TileCol> Tiles;

        public class TileCol {
            public int[] Collision;
            public bool[] HasCollision;
            public int Angle;
            public bool IsCeiling;
            public TileCol(int tileWidth) {
                this.Angle = 0;
                this.IsCeiling = false;
                this.Collision = new int[tileWidth];
                this.HasCollision = new bool[tileWidth];
            }
        }

        public HatchTileCollision(int tileWidth, int tileHeight, int collisionCount) {
            TileWidth = tileWidth;
            TileHeight = tileHeight;
            Tiles = new List<TileCol>();
            for (int i = 0; i < collisionCount; i++) {
                TileCol tileCol = new TileCol(tileWidth);
                Tiles.Add(tileCol);
            }
        }

        public void ReadTile(BinaryReader reader, TileCol tileCol) {
            tileCol.IsCeiling = reader.ReadByte() != 0;
            tileCol.Angle = reader.ReadByte();
            bool hasCollision = reader.ReadByte() != 0;

            tileCol.Collision = new int[TileWidth];
            tileCol.HasCollision = new bool[TileWidth];

            for (int i = 0; i < TileWidth; i++) {
                tileCol.Collision[i] = reader.ReadByte();
                tileCol.HasCollision[i] = hasCollision;
                if (tileCol.Collision[i] < 0) {
                    tileCol.Collision[i] = 0;
                    tileCol.HasCollision[i] = false;
                }
                if (tileCol.Collision[i] > TileHeight - 1) {
                    tileCol.Collision[i] = TileHeight - 1;
                    tileCol.HasCollision[i] = false;
                }

                tileCol.Collision[i] = TileHeight - tileCol.Collision[i];
            }
        }
        public void WriteTile(BinaryWriter writer, TileCol tile) {
            writer.Write((byte)(tile.IsCeiling ? 1 : 0)); // is ceil
            writer.Write((byte)(tile.Angle)); // angle

            bool hasCol = false;
            for (int i = 0; i < TileWidth; i++) {
                if (tile.HasCollision[i]) {
                    hasCol = true;
                    break;
                }
            }

            writer.Write((byte)(hasCol ? 1 : 1)); // hasCollision

            for (int i = 0; i < TileWidth; i++) {
                if (tile.HasCollision[i])
                    writer.Write((byte)(TileHeight - tile.Collision[i]));
                else
                    writer.Write((byte)(TileHeight));
            }
        }

        public void Read(BinaryReader reader) {
            reader.ReadUInt32(); // magic
            uint tileCount = reader.ReadUInt32();
            int tileWidth = reader.ReadByte();
            int tileHeight = reader.ReadByte();
            if (tileHeight == 0) {
                tileHeight = tileWidth;
            }

            if (tileWidth < 8 || tileWidth > 128) {
                throw new ArgumentException($"Invalid tile width! Valid range is 8-128, was {tileWidth}");
            }
            if (tileHeight < 8 || tileHeight > 128) {
                throw new ArgumentException($"Invalid tile height! Valid range is 8-128, was {tileHeight}");
            }

            TileWidth = tileWidth;
            TileHeight = tileHeight;

            // padding
            reader.ReadByte();
            reader.ReadByte();
            reader.ReadUInt32();

            Tiles = new List<TileCol>();

            Console.WriteLine("tileCount: " + tileCount);

            for (int t = 0; t < tileCount; t++) {
                TileCol tileCol = new TileCol(TileWidth);
                ReadTile(reader, tileCol);
                if (t != 0) // Dont add dummy
                    Tiles.Add(tileCol);
            }
        }
        public void Write(BinaryWriter writer) {
            writer.Write(new byte[] { 0x54, 0x43, 0x4F, 0x4C }); // Magic TCOL
            writer.Write(Tiles.Count + 1);

            writer.Write((byte)TileWidth);
            writer.Write((byte)TileHeight);

            // Padding
            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write((int)0);

            // Write dummy
            writer.Write((byte)0); // is ceil
            writer.Write((byte)0); // angle
            writer.Write((byte)0); // hasCollision
            for (int i = 0; i < TileWidth; i++) {
                writer.Write((byte)0);
            }

            foreach (TileCol tile in Tiles) {
                WriteTile(writer, tile);
            }
        }
    }
}
