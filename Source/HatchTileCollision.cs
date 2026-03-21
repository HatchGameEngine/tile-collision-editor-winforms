using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HatchTileCollisionEditor {
    public class HatchTileCollision {

        public int EmptyTile = 0;

        public int TileSize = 16;
        public List<TileCol> Tiles;

        public class TileCol {
            public int[] Collision;
            public bool[] HasCollision;
            public int Angle;
            public bool IsCeiling;
            public byte Behavior;
            public TileCol(int tileSize) {
                this.Angle = 0;
                this.IsCeiling = false;
                this.Collision = new int[tileSize];
                this.HasCollision = new bool[tileSize];
            }
        }

        public HatchTileCollision(int tileSize, int collisionCount) {
            TileSize = tileSize;
            Tiles = new List<TileCol>();
            for (int i = 0; i < collisionCount; i++) {
                TileCol tileCol = new TileCol(tileSize);
                Tiles.Add(tileCol);
            }
        }

        public void ReadTile(BinaryReader reader, TileCol tileCol) {
            tileCol.IsCeiling = reader.ReadByte() != 0;
            tileCol.Angle = reader.ReadByte();
            bool hasCollision = reader.ReadByte() != 0;

            tileCol.Collision = new int[TileSize];
            tileCol.HasCollision = new bool[TileSize];

            for (int i = 0; i < TileSize; i++) {
                tileCol.Collision[i] = reader.ReadByte();
                tileCol.HasCollision[i] = hasCollision;
                if (tileCol.Collision[i] < 0) {
                    tileCol.Collision[i] = 0;
                    tileCol.HasCollision[i] = false;
                }
                if (tileCol.Collision[i] > TileSize - 1) {
                    tileCol.Collision[i] = TileSize - 1;
                    tileCol.HasCollision[i] = false;
                }

                tileCol.Collision[i] = TileSize - tileCol.Collision[i];
            }
        }
        public void WriteTile(BinaryWriter writer, TileCol tile) {
            writer.Write((byte)(tile.IsCeiling ? 1 : 0)); // is ceil
            writer.Write((byte)(tile.Angle)); // angle

            bool hasCol = false;
            for (int i = 0; i < TileSize; i++) {
                if (tile.HasCollision[i]) {
                    hasCol = true;
                    break;
                }
            }

            writer.Write((byte)(hasCol ? 1 : 1)); // hasCollision

            for (int i = 0; i < TileSize; i++) {
                if (tile.HasCollision[i])
                    writer.Write((byte)(TileSize - tile.Collision[i]));
                else
                    writer.Write((byte)(TileSize));
            }
        }

        public void Read(BinaryReader reader) {
            reader.ReadUInt32(); // magic
            uint tileCount = reader.ReadUInt32();
            TileSize = reader.ReadInt32();
            reader.ReadInt32(); // padding

            Tiles = new List<TileCol>();

            Console.WriteLine("tileCount: " + tileCount);

            for (int t = 0; t < tileCount; t++) {
                TileCol tileCol = new TileCol(TileSize);
                ReadTile(reader, tileCol);
                if (t != 0) // Dont add dummy
                    Tiles.Add(tileCol);
            }
        }
        public void Write(BinaryWriter writer) {
            writer.Write(new byte[] { 0x54, 0x43, 0x4F, 0x4C }); // Magic TCOL
            writer.Write(Tiles.Count + 1);

            writer.Write(TileSize);
            writer.Write((int)0); // Padding

            /*
            using (MemoryStream outstream = new MemoryStream()) {
                using (ZOutputStream compressionStream = new ZOutputStream(outstream, zlibConst.Z_BEST_COMPRESSION)) {
                    
                }
            }
            //*/




            // Write dummy
            writer.Write((byte)0); // is ceil
            writer.Write((byte)0); // angle
            writer.Write((byte)0); // hasCollision
            for (int i = 0; i < TileSize; i++) {
                writer.Write((byte)0);
            }

            foreach (TileCol tile in Tiles) {
                WriteTile(writer, tile);
            }
        }
    }
}
