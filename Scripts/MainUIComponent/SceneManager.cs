using System;
using Godot;

namespace HoshimiRPG.Scripts.MainUIComponent;

public class SceneManager(Node parent) {
    private Node _currentUi;

    public void NavigateTo(Scenes.SceneType type)
    {
        _currentUi?.QueueFree();

        _currentUi = type switch
        {
            Scenes.SceneType.MainUi => Scenes.Create<MainUi>(type),
            Scenes.SceneType.SettingUi => Scenes.Create<SettingUi>(type),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        parent.AddChild(_currentUi);
    }
}