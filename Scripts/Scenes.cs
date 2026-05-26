using Godot;
using System.Collections.Generic;

public static class Scenes
{
    public enum SceneType
    {
        MainUi,
        SettingUi
    }

    private static readonly Dictionary<SceneType, PackedScene> Cache = new()
    {
        { SceneType.MainUi, GD.Load<PackedScene>("res://MainUI.tscn") },
        { SceneType.SettingUi, GD.Load<PackedScene>("res://Scenes/SettingUI.tscn") }
    };

    public static T Create<T>(SceneType type) where T : Node {
        return Cache[type].Instantiate<T>();
    }
}