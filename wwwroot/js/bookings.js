(() => {
    const form = document.getElementById("booking-form");
    const idInput = document.getElementById("booking-id");
    const organizationSelect = document.getElementById("booking-organization");
    const venueSelect = document.getElementById("booking-venue");
    const venueCapacityHint = document.getElementById("venue-capacity-hint");
    const titleInput = document.getElementById("booking-title");
    const dateInput = document.getElementById("booking-date");
    const startInput = document.getElementById("booking-start");
    const endInput = document.getElementById("booking-end");
    const attendeesInput = document.getElementById("booking-attendees");
    const statusSelect = document.getElementById("booking-status");
    const submitButton = document.getElementById("booking-submit");
    const clearButton = document.getElementById("booking-clear");
    const formTitle = document.getElementById("booking-form-title");
    const tableBody = document.getElementById("booking-table-body");
    const countBadge = document.getElementById("booking-count");
    const searchInput = document.getElementById("booking-search");

    let organizations = [];
    let venues = [];

    dateInput.min = todayAsIsoDate();

    async function loadLookups() {
        try {
            const [organizationData, venueData] = await Promise.all([
                apiRequest("/api/organizations"),
                apiRequest("/api/venues")
            ]);

            organizations = organizationData;
            venues = venueData;

            fillSelect(organizationSelect, organizations, "organizationId", "name", "Select an organization");
            fillSelect(venueSelect, venues, "venueId", "name", "Select a venue");
            updateVenueCapacityHint();
        } catch (error) {
            showMessage(error.message);
        }
    }

    async function loadBookings() {
        tableBody.replaceChildren(createEmptyRow("Loading bookings...", 8));

        try {
            const search = searchInput.value.trim();
            const query = search ? `?search=${encodeURIComponent(search)}` : "";
            const bookings = await apiRequest(`/api/bookings${query}`);
            renderBookings(bookings);
        } catch (error) {
            tableBody.replaceChildren(createEmptyRow("Could not load bookings.", 8));
            showMessage(error.message);
        }
    }

    function renderBookings(bookings) {
        tableBody.replaceChildren();
        countBadge.textContent = bookings.length.toString();

        if (bookings.length === 0) {
            const message = searchInput.value.trim()
                ? "No bookings match your search."
                : "No bookings yet. Add one using the form.";
            tableBody.appendChild(createEmptyRow(message, 8));
            return;
        }

        bookings.forEach((booking) => {
            const row = document.createElement("tr");
            row.tabIndex = 0;
            row.title = "Click to edit this booking";
            row.addEventListener("click", () => startEdit(booking));
            row.addEventListener("keydown", (event) => {
                if (event.key === "Enter" && event.target === row) {
                    startEdit(booking);
                }
            });

            appendCell(row, booking.eventTitle);
            appendCell(row, booking.organizationName);
            appendCell(row, booking.venueName);
            appendCell(row, booking.eventDate);
            appendCell(row, `${booking.startTime} – ${booking.endTime}`);
            appendCell(row, booking.expectedAttendees.toString());

            const statusCell = document.createElement("td");
            const status = document.createElement("span");
            status.className = `status-pill status-${booking.status.toLowerCase()}`;
            status.textContent = booking.status;
            statusCell.appendChild(status);
            row.appendChild(statusCell);

            const actions = document.createElement("td");
            actions.className = "actions-cell";

            const editButton = createButton("Edit", "button-small");
            editButton.addEventListener("click", (event) => {
                event.stopPropagation();
                startEdit(booking);
            });

            const deleteButton = createButton("Delete", "button-small button-danger");
            deleteButton.addEventListener("click", async (event) => {
                event.stopPropagation();
                await deleteBooking(booking);
            });

            actions.append(editButton, deleteButton);
            row.appendChild(actions);
            tableBody.appendChild(row);
        });
    }

    function startEdit(booking) {
        idInput.value = booking.bookingId;
        organizationSelect.value = booking.organizationId.toString();
        venueSelect.value = booking.venueId.toString();
        titleInput.value = booking.eventTitle;
        dateInput.value = booking.eventDate;
        startInput.value = booking.startTime;
        endInput.value = booking.endTime;
        attendeesInput.value = booking.expectedAttendees;
        statusSelect.value = booking.status;

        formTitle.textContent = "Edit Booking";
        submitButton.textContent = "Update Booking";
        updateVenueCapacityHint();
        clearMessage();
        titleInput.focus();
    }

    function resetForm() {
        form.reset();
        idInput.value = "";
        formTitle.textContent = "Add Booking";
        submitButton.textContent = "Save Booking";
        updateVenueCapacityHint();
    }

    async function deleteBooking(booking) {
        if (!confirm(`Delete booking "${booking.eventTitle}"? This cannot be undone.`)) {
            return;
        }

        try {
            await apiRequest(`/api/bookings/${booking.bookingId}`, { method: "DELETE" });
            showMessage("Booking deleted.", "success");

            if (Number(idInput.value) === booking.bookingId) {
                resetForm();
            }

            await loadBookings();
        } catch (error) {
            showMessage(error.message);
        }
    }

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        const organizationId = Number(organizationSelect.value);
        const venueId = Number(venueSelect.value);
        const eventTitle = titleInput.value.trim();
        const eventDate = dateInput.value;
        const startTime = startInput.value;
        const endTime = endInput.value;
        const expectedAttendees = Number(attendeesInput.value);
        const selectedVenue = venues.find((venue) => venue.venueId === venueId);

        if (!eventTitle) {
            showMessage("Event title is required.");
            titleInput.focus();
            return;
        }

        if (!organizationId) {
            showMessage("Organization is required.");
            organizationSelect.focus();
            return;
        }

        if (!venueId) {
            showMessage("Venue is required.");
            venueSelect.focus();
            return;
        }

        if (!eventDate) {
            showMessage("Event date is required.");
            dateInput.focus();
            return;
        }

        if (eventDate < todayAsIsoDate()) {
            showMessage("Event date cannot be in the past.");
            dateInput.focus();
            return;
        }

        if (!startTime || !endTime) {
            showMessage("Start time and end time are required.");
            (!startTime ? startInput : endInput).focus();
            return;
        }

        if (endTime <= startTime) {
            showMessage("End time must be after start time.");
            endInput.focus();
            return;
        }

        if (!Number.isInteger(expectedAttendees) || expectedAttendees <= 0) {
            showMessage("Expected attendees must be a positive whole number.");
            attendeesInput.focus();
            return;
        }

        if (selectedVenue && expectedAttendees > selectedVenue.capacity) {
            showMessage(`Expected attendees cannot exceed the venue capacity of ${selectedVenue.capacity}.`);
            attendeesInput.focus();
            return;
        }

        const booking = {
            organizationId,
            venueId,
            eventTitle,
            eventDate,
            startTime,
            endTime,
            expectedAttendees,
            status: statusSelect.value
        };

        const bookingId = idInput.value ? Number(idInput.value) : null;
        const url = bookingId ? `/api/bookings/${bookingId}` : "/api/bookings";
        const method = bookingId ? "PUT" : "POST";

        submitButton.disabled = true;
        try {
            await apiRequest(url, { method, body: JSON.stringify(booking) });
            showMessage(bookingId ? "Booking updated." : "Booking added.", "success");
            resetForm();
            await loadBookings();
        } catch (error) {
            showMessage(error.message);
        } finally {
            submitButton.disabled = false;
        }
    });

    venueSelect.addEventListener("change", updateVenueCapacityHint);

    clearButton.addEventListener("click", () => {
        resetForm();
        clearMessage();
        titleInput.focus();
    });

    searchInput.addEventListener("input", debounce(loadBookings));

    function updateVenueCapacityHint() {
        const venueId = Number(venueSelect.value);
        const venue = venues.find((item) => item.venueId === venueId);

        if (!venue) {
            venueCapacityHint.textContent = "";
            attendeesInput.removeAttribute("max");
            return;
        }

        venueCapacityHint.textContent = `Capacity: ${venue.capacity} attendees`;
        attendeesInput.max = venue.capacity.toString();
    }

    function fillSelect(select, items, idKey, labelKey, placeholder) {
        const currentValue = select.value;
        select.replaceChildren(new Option(placeholder, ""));

        items.forEach((item) => {
            select.add(new Option(item[labelKey], item[idKey].toString()));
        });

        if ([...select.options].some((option) => option.value === currentValue)) {
            select.value = currentValue;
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

    function todayAsIsoDate() {
        const now = new Date();
        const local = new Date(now.getTime() - now.getTimezoneOffset() * 60000);
        return local.toISOString().slice(0, 10);
    }

    loadLookups();
    loadBookings();
})();
