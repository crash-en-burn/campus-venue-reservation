(() => {
    const form = document.getElementById("organization-form");
    const idInput = document.getElementById("organization-id");
    const nameInput = document.getElementById("organization-name");
    const adviserInput = document.getElementById("organization-adviser");
    const emailInput = document.getElementById("organization-email");
    const contactInput = document.getElementById("organization-contact");
    const submitButton = document.getElementById("organization-submit");
    const clearButton = document.getElementById("organization-clear");
    const formTitle = document.getElementById("organization-form-title");
    const tableBody = document.getElementById("organization-table-body");
    const countBadge = document.getElementById("organization-count");
    const searchInput = document.getElementById("organization-search");

    async function loadOrganizations() {
        tableBody.replaceChildren(createEmptyRow("Loading organizations...", 5));

        try {
            const search = searchInput.value.trim();
            const query = search ? `?search=${encodeURIComponent(search)}` : "";
            const organizations = await apiRequest(`/api/organizations${query}`);
            renderOrganizations(organizations);
        } catch (error) {
            tableBody.replaceChildren(createEmptyRow("Could not load organizations.", 5));
            showMessage(error.message);
        }
    }

    function renderOrganizations(organizations) {
        tableBody.replaceChildren();
        countBadge.textContent = organizations.length.toString();

        if (organizations.length === 0) {
            const message = searchInput.value.trim()
                ? "No organizations match your search."
                : "No organizations yet. Add one using the form.";
            tableBody.appendChild(createEmptyRow(message, 5));
            return;
        }

        organizations.forEach((organization) => {
            const row = document.createElement("tr");
            row.tabIndex = 0;
            row.title = "Click to edit this organization";
            row.addEventListener("click", () => startEdit(organization));
            row.addEventListener("keydown", (event) => {
                if (event.key === "Enter" && event.target === row) {
                    startEdit(organization);
                }
            });

            appendCell(row, organization.name);
            appendCell(row, organization.adviser);
            appendCell(row, organization.contactEmail);
            appendCell(row, organization.contactNumber);

            const actions = document.createElement("td");
            actions.className = "actions-cell";

            const editButton = createButton("Edit", "button-small");
            editButton.addEventListener("click", (event) => {
                event.stopPropagation();
                startEdit(organization);
            });

            const deleteButton = createButton("Delete", "button-small button-danger");
            deleteButton.addEventListener("click", async (event) => {
                event.stopPropagation();
                await deleteOrganization(organization);
            });

            actions.append(editButton, deleteButton);
            row.appendChild(actions);
            tableBody.appendChild(row);
        });
    }

    function startEdit(organization) {
        idInput.value = organization.organizationId;
        nameInput.value = organization.name;
        adviserInput.value = organization.adviser;
        emailInput.value = organization.contactEmail;
        contactInput.value = organization.contactNumber;

        formTitle.textContent = "Edit Organization";
        submitButton.textContent = "Update Organization";
        clearMessage();
        nameInput.focus();
    }

    function resetForm() {
        form.reset();
        idInput.value = "";
        formTitle.textContent = "Add Organization";
        submitButton.textContent = "Save Organization";
    }

    async function deleteOrganization(organization) {
        if (!confirm(`Delete "${organization.name}"? This cannot be undone.`)) {
            return;
        }

        try {
            await apiRequest(`/api/organizations/${organization.organizationId}`, { method: "DELETE" });
            showMessage("Organization deleted.", "success");

            if (Number(idInput.value) === organization.organizationId) {
                resetForm();
            }

            await loadOrganizations();
        } catch (error) {
            showMessage(error.message);
        }
    }

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        const name = nameInput.value.trim();
        const email = emailInput.value.trim();

        if (!name) {
            showMessage("Organization name is required.");
            nameInput.focus();
            return;
        }

        if (email && !emailInput.validity.valid) {
            showMessage("Enter a valid contact email address.");
            emailInput.focus();
            return;
        }

        const organization = {
            name,
            adviser: adviserInput.value.trim(),
            contactEmail: email,
            contactNumber: contactInput.value.trim()
        };

        const organizationId = idInput.value ? Number(idInput.value) : null;
        const url = organizationId ? `/api/organizations/${organizationId}` : "/api/organizations";
        const method = organizationId ? "PUT" : "POST";

        submitButton.disabled = true;
        try {
            await apiRequest(url, { method, body: JSON.stringify(organization) });
            showMessage(organizationId ? "Organization updated." : "Organization added.", "success");
            resetForm();
            await loadOrganizations();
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

    searchInput.addEventListener("input", debounce(loadOrganizations));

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

    loadOrganizations();
})();
