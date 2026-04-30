using Playnite.SDK;
using Playnite.SDK.Events;
using Playnite.SDK.Plugins;
using PlayniteWebsocket.Core.Events;
using PlayniteWebsocket.Plugin.Websocket;
using System;
using System.Windows.Controls;
using PlayniteWebsocket.Core.Events.Game;

namespace PlayniteWebsocket.Plugin
{
    public class PlayniteWebsocketPlugin : GenericPlugin
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private PlayniteWebsocketServer _ws;
        private PlayniteWebsocketSettingsViewModel settings { get; set; }

        public override Guid Id { get; } = Guid.Parse("555b6ced-f4d2-4dab-8627-7e46d6921972");

        public PlayniteWebsocketPlugin(IPlayniteAPI api) : base(api)
        {
            settings = new PlayniteWebsocketSettingsViewModel(this);
            Properties = new GenericPluginProperties
            {
                HasSettings = true
            };
            _ws = new PlayniteWebsocketServer(settings.Settings.Port, api);
        }

        private void StartWebsocket()
        {
            try
            {
                _ws?.Start();
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to start WebSocket server");
            }
        }

        private void StopWebsocket()
        {
            try
            {
                _ws?.Stop();
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Failed to stop WebSocket server");
            }
        }

        public void RestartWebsocket()
        {
            _ws?.Stop();
            _ws = new PlayniteWebsocketServer(settings.Settings.Port, PlayniteApi);
            StartWebsocket();
        }

        public override void OnGameSelected(OnGameSelectedEventArgs args)
        {
            _ws.BroadcastEvent(
                PlayniteWebsocketEventTypes.GameStarted,
                new GameSelectedData
                {
                    GameId = args.NewValue[0].GameId,
                    GameName = args.NewValue[0].Name,
                });
        }

        public override void OnGameInstalled(OnGameInstalledEventArgs args)
        {
            _ws.BroadcastEvent(
                PlayniteWebsocketEventTypes.GameInstalled,
                new GameStartedData
                {
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name,
                });
        }

        public override void OnGameStarted(OnGameStartedEventArgs args)
        {
            _ws.BroadcastEvent(
                PlayniteWebsocketEventTypes.GameStarted,
                new GameStartedData
                {
                    Id = args.Game.Id,
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name,
                });
        }

        public override void OnGameStarting(OnGameStartingEventArgs args)
        {
            _ws.BroadcastEvent(
                PlayniteWebsocketEventTypes.GameStarting,
                new GameStartedData
                {
                    Id = args.Game.Id,
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name,
                });
        }

        public override void OnGameStopped(OnGameStoppedEventArgs args)
        {
            _ws.BroadcastEvent(
                PlayniteWebsocketEventTypes.GameStopped,
                new GameStoppedData
                {
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name,
                });
        }

        public override void OnGameUninstalled(OnGameUninstalledEventArgs args)
        {
            _ws.BroadcastEvent(
                PlayniteWebsocketEventTypes.GameUninstalled,
                new GameUninstalledData
                {
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name,
                });
        }

        public override void OnApplicationStarted(OnApplicationStartedEventArgs args)
        {
            StartWebsocket();
        }

        public override void OnApplicationStopped(OnApplicationStoppedEventArgs args)
        {
            StopWebsocket();
        }

        public override void OnLibraryUpdated(OnLibraryUpdatedEventArgs args)
        {
            // Add code to be executed when library is updated.
        }

        public override ISettings GetSettings(bool firstRunSettings)
        {
            return settings;
        }

        public override UserControl GetSettingsView(bool firstRunSettings)
        {
            return new PlayniteWebsocketSettingsView();
        }
    }
}