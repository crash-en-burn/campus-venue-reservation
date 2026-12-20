const tabButtons = document.querySelectorAll(".tab-button");
const tabPanels = document.querySelectorAll(".tab-panel");

tabButtons.forEach((button) => {
    button.addEventListener("click", () => {
        const targetId = button.dataset.tab;

        tabButtons.forEach((item) => item.classList.toggle("active", item === button));
        tabPanels.forEach((panel) => panel.classList.toggle("active", panel.id === targetId));
    });
});

document.getElementById("year").textContent = new Date().getFullYear();

// Shared by the entity scripts added in later stages.
// The project uses a visible message area instead of alert() popups.
function showMessage(text, type = "error") {
    const messageArea = document.getElementById("message-area");
    messageArea.textContent = text;
    messageArea.className = `message-area ${type}`;
    messageArea.hidden = false;
}

function clearMessage() {
    const messageArea = document.getElementById("message-area");
    messageArea.textContent = "";
    messageArea.hidden = true;
}

// Centralizes JSON parsing and API error messages so every entity script behaves the same way.
async function apiRequest(url, options = {}) {
    const headers = { ...(options.headers || {}) };
    if (options.body) {
        headers["Content-Type"] = "application/json";
    }

    let response;
    try {
        response = await fetch(url, { ...options, headers });
    } catch {
        throw new Error("Could not reach the server. Make sure the application is running and try again.");
    }

    if (response.status === 204) {
        return null;
    }

    const text = await response.text();
    let payload = null;
    if (text) {
        try {
            payload = JSON.parse(text);
        } catch {
            payload = text;
        }
    }

    if (!response.ok) {
        throw new Error(readErrorMessage(payload, response.status));
    }

    return payload;
}

function readErrorMessage(payload, status) {
    if (payload && typeof payload === "object") {
        if (payload.message) {
            return payload.message;
        }

        if (payload.errors) {
            const validationMessages = Object.values(payload.errors).flat();
            if (validationMessages.length > 0) {
                return validationMessages.join(" ");
            }
        }

        if (payload.detail) {
            return payload.detail;
        }

        if (payload.title) {
            return payload.title;
        }
    }

    if (typeof payload === "string" && payload.trim()) {
        return payload;
    }

    return `Request failed with status ${status}.`;
}

// Prevents a quick typist from firing one database request per keystroke.
function debounce(callback, delay = 300) {
    let timerId;
    return (...args) => {
        clearTimeout(timerId);
        timerId = setTimeout(() => callback(...args), delay);
    };
}

window.addEventListener("unhandledrejection", (event) => {
    showMessage(event.reason?.message || "An unexpected error occurred.");
    event.preventDefault();
});

window.showMessage = showMessage;
window.clearMessage = clearMessage;
window.apiRequest = apiRequest;
window.debounce = debounce;
