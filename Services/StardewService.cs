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
            // Load the Stardew Valley saves directory from the user's AppData folder
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _savePath = Path.Combine(appData, "StardewValley", "Saves");
        }

        // Monitor the saves directory for changes
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!Directory.Exists(_savePath))
            {
                Console.WriteLine($"Directory not found: {_savePath}");
                return Task.CompletedTask;
            }

            var watcher = new FileSystemWatcher(_savePath)
            {
                NotifyFilter = NotifyFilters.LastWrite,
                IncludeSubdirectories = true,
                EnableRaisingEvents = true,
            };

            watcher.Changed += OnChanged;

            Console.WriteLine($"Watching for saves at: {_savePath}");
            return Task.CompletedTask;
        }

        // Handle file change events
        private async void OnChanged(object sender, FileSystemEventArgs e)
        {
            if ((DateTime.Now - _lastEventTime).TotalSeconds < 2)
                return;
            _lastEventTime = DateTime.Now;

            if (e.Name.EndsWith("_old") || e.Name.EndsWith(".tmp"))
                return;

            var parentDir = Directory.GetParent(e.FullPath);

            if (parentDir == null || parentDir.FullName == _savePath)
                return;

            Console.WriteLine($"Change detected in: {parentDir.Name}");

            await Task.Delay(1500);

            try
            {
                var targetFile = Path.Combine(parentDir.FullName, parentDir.Name);

                if (File.Exists(targetFile))
                {
                    using var fs = new FileStream(
                        targetFile,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite
                    );
                    using var sr = new StreamReader(fs);
                    var xmlData = await sr.ReadToEndAsync();

                    // Send the updated save data to all connected clients
                    if (!string.IsNullOrWhiteSpace(xmlData))
                    {
                        await _hubContext.Clients.All.SendAsync(
                            "ReceiveSave",
                            parentDir.Name,
                            xmlData
                        );
                        Console.WriteLine($"Sent: {parentDir.Name} ({xmlData.Length} bytes)");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
