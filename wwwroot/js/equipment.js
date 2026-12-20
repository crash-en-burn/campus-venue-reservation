(() => {
    const form = document.getElementById("equipment-form");
    const idInput = document.getElementById("equipment-id");
    const bookingSelect = document.getElementById("equipment-booking");
    const nameInput = document.getElementById("equipment-name");
    const quantityInput = document.getElementById("equipment-quantity");
    const statusSelect = document.getElementById("equipment-status");
    const submitButton = document.getElementById("equipment-submit");
    const clearButton = document.getElementById("equipment-clear");
    const formTitle = document.getElementById("equipment-form-title");
    const tableBody = document.getElementById("equipment-table-body");
    const countBadge = document.getElementById("equipment-count");
    const searchInput = document.getElementById("equipment-search");

    let bookings = [];

    async function loadLookups() {
        try {
            bookings = await apiRequest("/api/bookings");
            fillBookingSelect();
        } catch (error) {
            showMessage(error.message);
        }
    }

    async function loadRequests() {
        tableBody.replaceChildren(createEmptyRow("Loading equipment requests...", 7));

        try {
            const search = searchInput.value.trim();
            const query = search ? `?search=${encodeURIComponent(search)}` : "";
            const requests = await apiRequest(`/api/equipment-requests${query}`);
            renderRequests(requests);
        } catch (error) {
            tableBody.replaceChildren(createEmptyRow("Could not load equipment requests.", 7));
            showMessage(error.message);
        }
    }

    function renderRequests(requests) {
        tableBody.replaceChildren();
        countBadge.textContent = requests.length.toString();

        if (requests.length === 0) {
            const message = searchInput.value.trim()
                ? "No equipment requests match your search."
                : "No equipment requests yet. Add one using the form.";
            tableBody.appendChild(createEmptyRow(message, 7));
            return;
        }

        requests.forEach((request) => {
            const row = document.createElement("tr");
            row.tabIndex = 0;
            row.title = "Click to edit this equipment request";
            row.addEventListener("click", () => startEdit(request));
            row.addEventListener("keydown", (event) => {
                if (event.key === "Enter" && event.target === row) {
                    startEdit(request);
                }
            });

            appendCell(row, request.eventTitle);
            appendCell(row, request.venueName);
            appendCell(row, request.eventDate);
            appendCell(row, request.equipmentName);
            appendCell(row, request.quantity.toString());

            const statusCell = document.createElement("td");
            const status = document.createElement("span");
            status.className = `status-pill status-${request.status.toLowerCase()}`;
            status.textContent = request.status;
            statusCell.appendChild(status);
            row.appendChild(statusCell);

            const actions = document.createElement("td");
            actions.className = "actions-cell";

            const editButton = createButton("Edit", "button-small");
            editButton.addEventListener("click", (event) => {
                event.stopPropagation();
                startEdit(request);
            });

            const deleteButton = createButton("Delete", "button-small button-danger");
            deleteButton.addEventListener("click", async (event) => {
                event.stopPropagation();
                await deleteRequest(request);
            });

            actions.append(editButton, deleteButton);
            row.appendChild(actions);
            tableBody.appendChild(row);
        });
    }

    function startEdit(request) {
        idInput.value = request.requestId;
        bookingSelect.value = request.bookingId.toString();
        nameInput.value = request.equipmentName;
        quantityInput.value = request.quantity;
        statusSelect.value = request.status;

        formTitle.textContent = "Edit Equipment Request";
        submitButton.textContent = "Update Request";
        clearMessage();
        nameInput.focus();
    }

    function resetForm() {
        form.reset();
        idInput.value = "";
        formTitle.textContent = "Add Equipment Request";
        submitButton.textContent = "Save Request";
    }

    async function deleteRequest(request) {
        if (!confirm(`Delete the ${request.equipmentName} request? This cannot be undone.`)) {
            return;
        }

        try {
            await apiRequest(`/api/equipment-requests/${request.requestId}`, { method: "DELETE" });
            showMessage("Equipment request deleted.", "success");

            if (Number(idInput.value) === request.requestId) {
                resetForm();
            }

            await loadRequests();
        } catch (error) {
            showMessage(error.message);
        }
    }

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        const bookingId = Number(bookingSelect.value);
        const equipmentName = nameInput.value.trim();
        const quantity = Number(quantityInput.value);

        if (!bookingId) {
            showMessage("Booking is required.");
            bookingSelect.focus();
            return;
        }

        if (!equipmentName) {
            showMessage("Equipment name is required.");
            nameInput.focus();
            return;
        }

        if (!Number.isInteger(quantity) || quantity <= 0) {
            showMessage("Quantity must be a positive whole number.");
            quantityInput.focus();
            return;
        }

        const request = {
            bookingId,
            equipmentName,
            quantity,
            status: statusSelect.value
        };

        const requestId = idInput.value ? Number(idInput.value) : null;
        const url = requestId ? `/api/equipment-requests/${requestId}` : "/api/equipment-requests";
        const method = requestId ? "PUT" : "POST";

        submitButton.disabled = true;
        try {
            await apiRequest(url, { method, body: JSON.stringify(request) });
            showMessage(requestId ? "Equipment request updated." : "Equipment request added.", "success");
            resetForm();
            await loadRequests();
        } catch (error) {
            showMessage(error.message);
        } finally {
            submitButton.disabled = false;
        }
    });

    clearButton.addEventListener("click", () => {
        resetForm();
        clearMessage();
        nameInput.focus();
    });

    searchInput.addEventListener("input", debounce(loadRequests));

    function fillBookingSelect() {
        const currentValue = bookingSelect.value;
        bookingSelect.replaceChildren(new Option("Select a booking", ""));

        bookings.forEach((booking) => {
            const label = `${booking.eventTitle} — ${booking.venueName} (${booking.eventDate})`;
            bookingSelect.add(new Option(label, booking.bookingId.toString()));
        });

        if ([...bookingSelect.options].some((option) => option.value === currentValue)) {
            bookingSelect.value = currentValue;
        }
    }

    function appendCell(row, value) {
        const cell = document.createElement("td");
        cell.textContent = value || "—";
        row.appendChild(cell);
    }

    function createButton(label, className) {
        const button = document.createElement("button");
        button.type = "button";
        button.className = className;
        button.textContent = label;
        return button;
    }

    function createEmptyRow(message, columnCount) {
        const row = document.createElement("tr");
        const cell = document.createElement("td");
        cell.colSpan = columnCount;
        cell.className = "empty-row";
        cell.textContent = message;
        row.appendChild(cell);
        return row;
    }

    loadLookups();
    loadRequests();
})();
