using Playnite.SDK;
using Playnite.SDK.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlayniteWebsocket.Plugin
{
    public class PlayniteWebsocketSettings : ObservableObject
    {
        private int port = 6767;

        public int Port
        {
            get => port;
            set => SetValue(ref port, value);
        }
    }

    public class PlayniteWebsocketSettingsViewModel : ObservableObject, ISettings
    {
        private readonly PlayniteWebsocketPlugin plugin;
        private PlayniteWebsocketSettings editingClone { get; set; }

        private PlayniteWebsocketSettings settings;
        public PlayniteWebsocketSettings Settings
        {
            get => settings;
            set
            {
                settings = value;
                OnPropertyChanged();
            }
        }

        public PlayniteWebsocketSettingsViewModel(PlayniteWebsocketPlugin plugin)
        {
            // Injecting your plugin instance is required for Save/Load method because Playnite saves data to a location based on what plugin requested the operation.
            this.plugin = plugin;

            // Load saved settings.
            var savedSettings = plugin.LoadPluginSettings<PlayniteWebsocketSettings>();

            // LoadPluginSettings returns null if no saved data is available.
            if (savedSettings != null)
            {
                Settings = savedSettings;
            }
            else
            {
                Settings = new PlayniteWebsocketSettings();
            }
        }

        public void BeginEdit()
        {
            // Code executed when settings view is opened and user starts editing values.
            editingClone = Serialization.GetClone(Settings);
        }

        public void CancelEdit()
        {
            // Code executed when user decides to cancel any changes made since BeginEdit was called.
            // This method should revert any changes made to Option1 and Option2.
            Settings = editingClone;
        }

        public void EndEdit()
        {
            // Code executed when user decides to confirm changes made since BeginEdit was called.
            // This method should save settings made to Option1 and Option2.
            plugin.SavePluginSettings(Settings);
            plugin.RestartWebsocket();
        }

        public bool VerifySettings(out List<string> errors)
        {
            // Code execute when user decides to confirm changes made since BeginEdit was called.
            // Executed before EndEdit is called and EndEdit is not called if false is returned.
            // List of errors is presented to user if verification fails.
            errors = new List<string>();

            if (Settings.Port < 1024 || Settings.Port > 65535)
            {
                errors.Add("Port must be between 1024 and 65535.");
            }

            return true;
        }
    }
}