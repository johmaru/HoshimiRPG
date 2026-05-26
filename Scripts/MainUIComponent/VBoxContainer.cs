using Godot;
using System;
using HoshimiRPG.Scripts.MainUIComponent;

public partial class VBoxContainer : Godot.VBoxContainer
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void _on_exit_button_button_up() {
		GetTree().Quit();
	}

	private void _on_setting_button_button_up() {
		var root = GetTree().CurrentScene as MainRoot;
		root?.SceneManager.NavigateTo(Scenes.SceneType.SettingUi);
	}
	
}
