using Godot;
using System;
using HoshimiRPG.Scripts.Core;

public partial class MainUi : Control
{
	public static readonly SettingsManager Settings = new();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Check if the settings file exists. If not, create a new one in the default path.
		
		Settings.LoadSettings();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private static MainUiError WindowSizeInit() {
		DisplayServer.WindowSetSize(new Vector2I(Settings.Video.ScreenWidth, Settings.Video.ScreenHeight));
		return MainUiError.None;
	}
}

public enum MainUiError {
	None,
	WindowSizeInitError
}