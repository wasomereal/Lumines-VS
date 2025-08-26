using Godot;
using System;

public partial class Gravity : Node {
    [Export] BaseGrid grid { get; set; }
    public void GravityTick() {
        for (int w = 0; w < 12; w++) {
            for (int h = 0; h < 8; h++) {
                if (grid.GetContents(w, h).Occupied() != false && h - 1 >= 0) {
                    if (grid.GetContents(w, h - 1).Occupied() == false) {
                        grid.SetContents(w, h - 1, grid.GetContents(w, h));
                        grid.SetContents(w, h, new LuminesVS.game.tile.Tile(0,false));
                        
                    }
                }
            }
         }
    }
}