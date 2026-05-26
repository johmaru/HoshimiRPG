using Godot;
using System;
using HoshimiRPG.Scripts.MainUIComponent;

public partial class MainRoot : Control
{
	public SceneManager SceneManager;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		SceneManager = new SceneManager(this);

		SceneManager.NavigateTo(Scenes.SceneType.MainUi);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
