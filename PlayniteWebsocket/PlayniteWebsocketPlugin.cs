using Fleck;
using Playnite.SDK;
using Playnite.SDK.Events;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;
using PlayniteWebsocket.Core.Events;
using PlayniteWebsocket.Plugin.Websocket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;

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
            _ws?.Stop(); // implement this
            _ws = new PlayniteWebsocketServer(settings.Settings.Port, PlayniteApi);
            StartWebsocket();
        }

        public override void OnGameInstalled(OnGameInstalledEventArgs args)
        {
            // Add code to be executed when game is finished installing.
        }

        public override void OnGameStarted(OnGameStartedEventArgs args)
        {
            _ws.Broadcast(new PlayniteWebsocketEvent<GameStartedData>
            {
                Type = PlayniteWebsocketEventTypes.GameStarted,
                Data = new GameStartedData
                {
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name
                },
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });
        }

        public override void OnGameStarting(OnGameStartingEventArgs args)
        {
            // Add code to be executed when game is preparing to be started.
        }

        public override void OnGameStopped(OnGameStoppedEventArgs args)
        {
            _ws.Broadcast(new PlayniteWebsocketEvent<GameStoppedData>
            {
                Type = PlayniteWebsocketEventTypes.GameStopped,
                Data = new GameStoppedData
                {
                    GameId = args.Game.GameId,
                    GameName = args.Game.Name
                },
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });
        }

        public override void OnGameUninstalled(OnGameUninstalledEventArgs args)
        {
            // Add code to be executed when game is uninstalled.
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