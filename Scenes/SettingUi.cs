using Godot;
using System;

public partial class SettingUi : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready() {
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta) {
	}

	private void _on_button_button_up() {
		var root = GetTree().CurrentScene as MainRoot;
		root?.SceneManager.NavigateTo(Scenes.SceneType.MainUi);
	}

	private void _on_width_text_edit_ready(NodePath path) {
		GetNode<LineEdit>(path).Text = MainUi.Settings.Video.ScreenWidth.ToString();
	}

	private void _on_width_text_edit_text_changed(NodePath path) {
		MainUi.Settings.SetScreenWidth(int.Parse(GetNode<LineEdit>(path).Text));
	}

	private void _on_height_text_edit_ready(NodePath path) {
		GetNode<LineEdit>(path).Text = MainUi.Settings.Video.ScreenHeight.ToString();
	}

	private void _on_height_text_edit_text_changed(NodePath path) {
		MainUi.Settings.SetScreenHeight(int.Parse(GetNode<LineEdit>(path).Text));
	}

	private void _on_button_2_button_up() {
		MainUi.Settings.SaveSettings();
	}
}
