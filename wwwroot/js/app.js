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

window.showMessage = showMessage;
window.clearMessage = clearMessage;
