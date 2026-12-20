(() => {
    const form = document.getElementById("venue-form");
    const idInput = document.getElementById("venue-id");
    const nameInput = document.getElementById("venue-name");
    const locationInput = document.getElementById("venue-location");
    const capacityInput = document.getElementById("venue-capacity");
    const availableInput = document.getElementById("venue-available");
    const submitButton = document.getElementById("venue-submit");
    const clearButton = document.getElementById("venue-clear");
    const formTitle = document.getElementById("venue-form-title");
    const tableBody = document.getElementById("venue-table-body");
    const countBadge = document.getElementById("venue-count");
    const searchInput = document.getElementById("venue-search");

    async function loadVenues() {
        tableBody.replaceChildren(createEmptyRow("Loading venues...", 5));

        try {
            const search = searchInput.value.trim();
            const query = search ? `?search=${encodeURIComponent(search)}` : "";
            const venues = await apiRequest(`/api/venues${query}`);
            renderVenues(venues);
        } catch (error) {
            tableBody.replaceChildren(createEmptyRow("Could not load venues.", 5));
            showMessage(error.message);
        }
    }

    function renderVenues(venues) {
        tableBody.replaceChildren();
        countBadge.textContent = venues.length.toString();

        if (venues.length === 0) {
            const message = searchInput.value.trim()
                ? "No venues match your search."
                : "No venues yet. Add one using the form.";
            tableBody.appendChild(createEmptyRow(message, 5));
            return;
        }

        venues.forEach((venue) => {
            const row = document.createElement("tr");
            row.tabIndex = 0;
            row.title = "Click to edit this venue";
            row.addEventListener("click", () => startEdit(venue));
            row.addEventListener("keydown", (event) => {
                if (event.key === "Enter" && event.target === row) {
                    startEdit(venue);
                }
            });

            appendCell(row, venue.name);
            appendCell(row, venue.location);
            appendCell(row, venue.capacity.toString());

            const availabilityCell = document.createElement("td");
            const availability = document.createElement("span");
            availability.className = `status-pill ${venue.isAvailable ? "status-available" : "status-unavailable"}`;
            availability.textContent = venue.isAvailable ? "Available" : "Unavailable";
            availabilityCell.appendChild(availability);
            row.appendChild(availabilityCell);

            const actions = document.createElement("td");
            actions.className = "actions-cell";

            const editButton = createButton("Edit", "button-small");
            editButton.addEventListener("click", (event) => {
                event.stopPropagation();
                startEdit(venue);
            });

            const deleteButton = createButton("Delete", "button-small button-danger");
            deleteButton.addEventListener("click", async (event) => {
                event.stopPropagation();
                await deleteVenue(venue);
            });

            actions.append(editButton, deleteButton);
            row.appendChild(actions);
            tableBody.appendChild(row);
        });
    }

    function startEdit(venue) {
        idInput.value = venue.venueId;
        nameInput.value = venue.name;
        locationInput.value = venue.location;
        capacityInput.value = venue.capacity;
        availableInput.checked = venue.isAvailable;

        formTitle.textContent = "Edit Venue";
        submitButton.textContent = "Update Venue";
        clearMessage();
        nameInput.focus();
    }

    function resetForm() {
        form.reset();
        idInput.value = "";
        availableInput.checked = true;
        formTitle.textContent = "Add Venue";
        submitButton.textContent = "Save Venue";
    }

    async function deleteVenue(venue) {
        if (!confirm(`Delete "${venue.name}"? This cannot be undone.`)) {
            return;
        }

        try {
            await apiRequest(`/api/venues/${venue.venueId}`, { method: "DELETE" });
            showMessage("Venue deleted.", "success");

            if (Number(idInput.value) === venue.venueId) {
                resetForm();
            }

            await loadVenues();
        } catch (error) {
            showMessage(error.message);
        }
    }

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        const name = nameInput.value.trim();
        const capacity = Number(capacityInput.value);

        if (!name) {
            showMessage("Venue name is required.");
            nameInput.focus();
            return;
        }

        if (!Number.isInteger(capacity) || capacity <= 0) {
            showMessage("Capacity must be a positive whole number.");
            capacityInput.focus();
            return;
        }

        const venue = {
            name,
            location: locationInput.value.trim(),
            capacity,
            isAvailable: availableInput.checked
        };

        const venueId = idInput.value ? Number(idInput.value) : null;
        const url = venueId ? `/api/venues/${venueId}` : "/api/venues";
        const method = venueId ? "PUT" : "POST";

        submitButton.disabled = true;
        try {
            await apiRequest(url, { method, body: JSON.stringify(venue) });
            showMessage(venueId ? "Venue updated." : "Venue added.", "success");
            resetForm();
            await loadVenues();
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

    searchInput.addEventListener("input", debounce(loadVenues));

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

    loadVenues();
})();
