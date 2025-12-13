using Microsoft.AspNetCore.SignalR;
using StardewUploader.Hubs;

namespace StardewUploader.Services
{
    public class StardewService : BackgroundService
    {
        private readonly IHubContext<StardewHub> _hubContext;
        private readonly string _savePath;
        private DateTime _lastEventTime = DateTime.MinValue;

        public StardewService(IHubContext<StardewHub> hubContext)
        {
            _hubContext = hubContext;
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _savePath = Path.Combine(appData, "StardewValley", "Saves");
        }

        public async Task PushLatestSaveToClient(string connectionId)
        {
            try
            {
                if (!Directory.Exists(_savePath)) return;

                var directoryInfo = new DirectoryInfo(_savePath);

                var latestSaveDir = directoryInfo.GetDirectories()
                                                 .OrderByDescending(d => d.LastWriteTime)
                                                 .FirstOrDefault();

                if (latestSaveDir != null)
                {
                    var targetFile = Path.Combine(latestSaveDir.FullName, latestSaveDir.Name);

                    Console.WriteLine($"[Service] Initial sync: Sending '{latestSaveDir.Name}' to {connectionId}");
                    await ReadAndSendFile(targetFile, connectionId);
                }
                else
                {
                    Console.WriteLine("[Service] No save files found to sync initially.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Service] Error during initial sync: {ex.Message}");
            }
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!Directory.Exists(_savePath))
            {
                Console.WriteLine($"[Service] Directory not found: {_savePath}");
                return Task.CompletedTask;
            }

            var watcher = new FileSystemWatcher(_savePath)
            {
                NotifyFilter = NotifyFilters.LastWrite,
                IncludeSubdirectories = true,
                EnableRaisingEvents = true,
            };

            watcher.Changed += OnChanged;

            Console.WriteLine($"[Service] Watching for saves at: {_savePath}");
            return Task.CompletedTask;
        }
        private async void OnChanged(object sender, FileSystemEventArgs e)
        {
            if ((DateTime.Now - _lastEventTime).TotalSeconds < 2)
                return;
            _lastEventTime = DateTime.Now;

            if (string.IsNullOrEmpty(e.Name) || e.Name.EndsWith("_old") || e.Name.EndsWith(".tmp"))
                return;

            var parentDir = Directory.GetParent(e.FullPath);

            if (parentDir == null || parentDir.FullName == _savePath)
                return;

            Console.WriteLine($"[Service] Change detected in: {parentDir.Name}");

            await Task.Delay(1500);

            var targetFile = Path.Combine(parentDir.FullName, parentDir.Name);

            await ReadAndSendFile(targetFile, null);
        }

        private async Task ReadAndSendFile(string filePath, string? targetConnectionId)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    using var fs = new FileStream(
                        filePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite
                    );
                    using var sr = new StreamReader(fs);
                    var xmlData = await sr.ReadToEndAsync();
                    var fileName = Path.GetFileName(filePath);

                    if (!string.IsNullOrWhiteSpace(xmlData))
                    {
                        if (string.IsNullOrEmpty(targetConnectionId))
                        {
                            await _hubContext.Clients.All.SendAsync("ReceiveSave", fileName, xmlData);
                            Console.WriteLine($"[Service] Broadcast sent: {fileName} ({xmlData.Length} bytes)");
                        }
                        else
                        {
                            await _hubContext.Clients.Client(targetConnectionId).SendAsync("ReceiveSave", fileName, xmlData);
                            Console.WriteLine($"[Service] Direct sent: {fileName} ({xmlData.Length} bytes)");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Service] Error processing file: {ex.Message}");
            }
        }
    }
}