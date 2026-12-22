using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace HatchTileCollisionEditor {
    public interface IDrawArea {
        void DisposeTextures();

        Rectangle GetScreen();
        double GetZoomX();
        double GetZoomY();
    }
}
