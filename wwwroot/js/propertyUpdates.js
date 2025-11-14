// SignalR connection for real-time property updates
"use strict";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/propertyHub", {
        skipNegotiation: false,
        transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling
    })
    .withAutomaticReconnect()
    .build();

// Start the connection
connection.start().then(function () {
    console.log("SignalR Connected");
}).catch(function (err) {
    console.error("SignalR Connection Error: ", err.toString());
});

// Handle property created event
connection.on("PropertyCreated", function (propertyCode) {
    showNotification("New Property Added", `Property ${propertyCode} has been added.`, "success");
    // Reload the page after a short delay to show the new property
    setTimeout(function() {
        if (window.location.pathname === "/" || window.location.pathname === "/Index") {
            window.location.reload();
        }
    }, 2000);
});

// Handle property updated event
connection.on("PropertyUpdated", function (propertyCode, action) {
    showNotification("Property Updated", `Property ${propertyCode} has been ${action}.`, "info");
    // Reload the page after a short delay to show the updated property
    setTimeout(function() {
        if (window.location.pathname === "/" || window.location.pathname === "/Index") {
            window.location.reload();
        }
    }, 2000);
});

// Handle property deleted event
connection.on("PropertyDeleted", function (propertyCode) {
    showNotification("Property Deleted", `Property ${propertyCode} has been deleted.`, "warning");
    // Reload the page after a short delay to remove the deleted property
    setTimeout(function() {
        if (window.location.pathname === "/" || window.location.pathname === "/Index") {
            window.location.reload();
        }
    }, 2000);
});

// Show notification toast
function showNotification(title, message, type) {
    // Create toast container if it doesn't exist
    let toastContainer = document.querySelector('.toast-container');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.className = 'toast-container';
        document.body.appendChild(toastContainer);
    }

    // Create toast element
    const toastId = 'toast-' + Date.now();
    const toastHtml = `
        <div id="${toastId}" class="toast align-items-center text-white bg-${type === 'success' ? 'success' : type === 'warning' ? 'warning' : 'info'} border-0" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body">
                    <strong>${title}</strong><br>
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
        </div>
    `;
    
    toastContainer.insertAdjacentHTML('beforeend', toastHtml);
    
    const toastElement = document.getElementById(toastId);
    const toast = new bootstrap.Toast(toastElement);
    toast.show();
    
    // Remove toast element after it's hidden
    toastElement.addEventListener('hidden.bs.toast', function() {
        toastElement.remove();
    });
}

