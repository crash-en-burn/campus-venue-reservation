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

    const response = await fetch(url, { ...options, headers });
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
        const message = payload && typeof payload === "object" ? payload.message : payload;
        throw new Error(message || `Request failed with status ${response.status}.`);
    }

    return payload;
}

window.showMessage = showMessage;
window.clearMessage = clearMessage;
window.apiRequest = apiRequest;
