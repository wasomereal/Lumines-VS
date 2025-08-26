using Godot;
using System;

public partial class hud : CanvasLayer {
	[Export] Gravity grav { get; set; }
	public override void _Ready() {
		base._Ready();
		Button button = GetNode<Button>("Button");
		button.Pressed += ButtonPressed;
	}

	public void ButtonPressed() {
		grav.GravityTick();
	}
}
