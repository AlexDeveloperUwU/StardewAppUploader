(function () {
    if (window.__stardewSyncLoaded) return;
    window.__stardewSyncLoaded = true;

    console.log("[StardewSync] Initializing...");

    const initSignalR = () => {
        const connection = new signalR.HubConnectionBuilder()
            .withUrl("http://localhost:5000/hub")
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.None)
            .build();

        connection.onreconnecting(() => console.warn("[StardewSync] Reconnecting..."));
        connection.onreconnected(() => console.log("[StardewSync] Connected."));
        connection.onclose(() => console.error("[StardewSync] Disconnected."));

        connection.on("ReceiveSave", (fileName, xmlContent) => {
            console.log(`[StardewSync] Received save file: ${fileName}. Processing upload...`);

            setTimeout(() => {
                try {
                    const blob = new Blob([xmlContent], { type: "" });
                    const file = new File([blob], fileName, { type: "" });

                    const input = document.querySelector('input[type="file"]');

                    if (input) {
                        const dataTransfer = new DataTransfer();
                        dataTransfer.items.add(file);
                        input.files = dataTransfer.files;

                        const event = new Event('change', { bubbles: true });
                        input.dispatchEvent(event);

                        console.log(`[StardewSync] Successfully injected and submitted file: ${fileName}`);
                    } else {
                        console.error("[StardewSync] Fatal Error: File input element not found on page.");
                    }
                } catch (e) {
                    console.error("[StardewSync] Injection Failed:", e);
                }
            }, 50);
        });

        connection.start()
            .then(() => console.log("[StardewSync] SignalR connection established."))
            .catch(err => {
                console.error("[StardewSync] Connection Failed:", err);
            });
    };

    if (typeof signalR === 'undefined') {
        const script = document.createElement('script');
        script.src = "https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/8.0.0/signalr.min.js";
        script.onload = initSignalR;
        script.onerror = () => console.error("[StardewSync] Failed to load SignalR CDN.");
        document.head.appendChild(script);
    } else {
        initSignalR();
    }
})();