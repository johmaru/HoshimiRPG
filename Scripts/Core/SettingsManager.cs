using Godot;

namespace HoshimiRPG.Scripts.Core;

public partial class SettingsManager : Node {
    
    private const string ConfigPath = "user://settings.cfg";

    public VideoSettings Video { get; private set; } = new();

    public SettingsManagerError LoadSettings() {
        var config = new ConfigFile();
        var err = config.Load(ConfigPath);

        if (err != Error.Ok) {
            SaveSettings();
            return SettingsManagerError.MaybeNotInitializeSaveData;
        }

        Video.ScreenWidth = config.GetValue("video", "ScreenWidth", 1280).AsInt32();
        Video.ScreenHeight = config.GetValue("video", "ScreenHeight", 720).AsInt32();
        return SettingsManagerError.None;
    }

    public SettingsManagerErrorDetails SaveSettings() {
        
        SettingsManagerErrorDetails ret = new();
        
        var config = new ConfigFile();
        
        config.SetValue("video", "ScreenWidth", Video.ScreenWidth);
        config.SetValue("video", "screenHeight", Video.ScreenHeight);

        var err = config.Save(ConfigPath);

        if (err != Error.Ok) {
            ret.ParentErr = err;
            ret.Error = SettingsManagerError.SaveError;
            return ret;
        }

        ret.ParentErr = Error.Ok;
        ret.Error = SettingsManagerError.None;
        return ret;
    }

    public void SetScreenWidth(int value) {
        Video.ScreenWidth = value;
        SaveSettings();
    }

    public void SetScreenHeight(int value) {
        Video.ScreenHeight = value;
        SaveSettings();
    }
}

public class VideoSettings {
    public int ScreenWidth { get; set; } = 1280;
    public int ScreenHeight { get; set; } = 720;
}

public enum SettingsManagerError {
    None,
    MaybeNotInitializeSaveData,
    LoadError,
    SaveError,
}

public struct SettingsManagerErrorDetails {
    public Error ParentErr;
    public SettingsManagerError Error;
}