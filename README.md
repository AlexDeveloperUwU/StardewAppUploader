# Stardew Uploader for Stardew.app

This project provides a robust, real-time synchronization tool for automatically uploading Stardew Valley save files to the [stardew.app](https://stardew.app) completion tracker website.

It uses a **.NET 8 Background Service** with `FileSystemWatcher` to monitor changes to your save files and **SignalR** to push the updated XML content directly to your browser without needing manual intervention or browser extensions.

## Features

*   **Zero Configuration:** Designed to be portable and run immediately after download.
*   **Real-Time Sync:** Automatically pushes save files as soon as the game writes them (e.g., when sleeping).
*   **Discreet:** Operates silently in the background, only using browser console logs for feedback.

## Requirements

*   [.NET 8 SDK](https://dotnet.microsoft.com/download) (Only required if running from source code).
*   Stardew Valley installed.
*   A modern web browser (Chrome, Firefox, Edge).

## Downloads

The application is fully portable and does not require installation.

*   **Windows (x64):** [Link to Windows Release]
*   **Linux (x64):** [Link to Linux Release]
    *   *(Note: This program has only been tested on Windows. It may not function correctly on Linux systems.)*

---

## Setup and Usage

For normal use, **you should not need to touch any code.**

### Step 1: Run the Watcher Service

1.  Download the release for your operating system.
2.  Execute the binary file (`StardewUploader.exe` on Windows).
3.  The service will start listening on `http://localhost:5000`. The console will display confirmation that the watcher is active.

### Step 2: Connect the Browser (Client-Side)

1.  Open [stardew.app](https://stardew.app) in your web browser.
2.  Open the Developer Tools (**F12**) and navigate to the **Console** tab.
3.  Paste the following JavaScript code and press Enter. This command fetches the client script (`Uploader.js`) from your local server and executes it.

    ```javascript
    const s = document.createElement('script');
    s.src = 'http://localhost:5000/client.js?v=' + Date.now();
    document.body.appendChild(s);
    ```

4.  The console will confirm the SignalR connection.

## Usage Workflow

1.  Ensure the watcher service is running.
2.  The browser console confirms connection.
3.  Play Stardew Valley.
4.  When you save your game (e.g., go to sleep), the local service detects the change.
5.  The new save data is immediately pushed to the browser.
6.  The injected JavaScript automatically submits the data, and `stardew.app` updates your progress.

---

## Contribution Notes (csharpier)

If you plan to contribute, to be able to have consistent code formatting across the project, please use the `csharpier` tool.

### Setup

1.  Install `csharpier` globally or locally:
    ```bash
    dotnet tool install -g csharpier
    # OR
    dotnet tool install csharpier
    ```

### Formatting

To automatically format all C# files in the project directory:

```bash
dotnet csharpier .
```
This ensures all braces, indentation, and spacing match the project standard.
