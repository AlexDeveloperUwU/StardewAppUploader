(function () {
    if (window.__stardewSyncLoaded) return;
    window.__stardewSyncLoaded = true;

    console.log("[StardewUploader] Initializing...");

    const initSignalR = () => {
        const connection = new signalR.HubConnectionBuilder()
            .withUrl("http://localhost:5000/hub")
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.None)
            .build();

        connection.onreconnecting(() => console.warn("[StardewUploader] Reconnecting..."));
        connection.onreconnected(() => console.log("[StardewUploader] Connected."));
        connection.onclose(() => console.error("[StardewUploader] Disconnected."));

        connection.on("ReceiveSave", (fileName, xmlContent) => {
            console.log(`[StardewUploader] Received save file: ${fileName}. Processing upload...`);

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

                        console.log(`[StardewUploader] Successfully injected and submitted file: ${fileName}`);
                    } else {
                        console.error("[StardewUploader] Fatal Error: File input element not found on page.");
                    }
                } catch (e) {
                    console.error("[StardewUploader] Injection Failed:", e);
                }
            }, 50);
        });

        connection.start()
            .then(() => {
                console.log("[StardewUploader] SignalR connection established.");
                console.log("[StardewUploader] Requesting initial save sync...");
            })
            .catch(err => {
                console.error("[StardewUploader] Connection Failed:", err);
            });
    };

    if (typeof signalR === 'undefined') {
        const script = document.createElement('script');
        script.src = "https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/8.0.0/signalr.min.js";
        script.onload = initSignalR;
        script.onerror = () => console.error("[StardewUploader] Failed to load SignalR CDN.");
        document.head.appendChild(script);
    } else {
        initSignalR();
    }
})();