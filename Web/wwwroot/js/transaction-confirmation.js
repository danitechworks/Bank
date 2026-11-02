let approvedForm = null;

function validateTransaction(form) {
    if (!form.reportValidity()) {
        return false;
    }

    if (window.jQuery && !window.jQuery(form).valid()) {
        return false;
    }

    return true;
}

function showTransactionConfirmation(form, action, details) {
    const modalElement = document.getElementById("transactionConfirmation");
    const title = document.getElementById("transactionConfirmationTitle");
    const container = document.getElementById("transactionConfirmationDetails");
    const button = document.getElementById("confirmTransactionButton");

    title.textContent = `Confirm ${action}`;
    button.textContent = `Confirm ${action}`;
    button.disabled = false;
    container.replaceChildren();

    for (const [label, value] of details) {
        const line = document.createElement("div");
        const heading = document.createElement("strong");

        heading.textContent = `${label}: `;
        line.append(heading, document.createTextNode(value));
        container.appendChild(line);
    }

    button.onclick = () => {
        if (!validateTransaction(form)) {
            bootstrap.Modal.getInstance(modalElement).hide();
            return;
        }

        button.disabled = true;
        approvedForm = form;
        form.requestSubmit();

        // Allow another attempt if validation prevents submission.
        approvedForm = null;
        button.disabled = false;
    };

    bootstrap.Modal.getOrCreateInstance(modalElement).show();
    return false;
}

function formatTransactionAmount(value) {
    return Number(value).toLocaleString("sv-SE", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

function confirmTransaction(form, transactionType) {
    if (approvedForm === form) {
        return true;
    }

    if (!validateTransaction(form)) {
        return false;
    }

    const operationInput = form.elements["Operation"];

    if (!operationInput.value) {
        const error = form.querySelector('[data-valmsg-for="Operation"]');

        if (error) {
            error.textContent = "Select an operation.";
        }

        form.querySelector(
            ".operation-dropdown [data-bs-toggle], select[name='Operation']"
        )?.focus();

        return false;
    }

    const operation = operationInput.tagName === "SELECT"
        ? operationInput.options[operationInput.selectedIndex].text
        : form.querySelector(".operation-dropdown [data-bs-toggle]")
            .textContent.trim();

    return showTransactionConfirmation(form, transactionType, [
        ["Account", form.elements["AccountId"].value],
        ["Customer(s)", form.dataset.customerNames],
        ["Operation", operation],
        ["Amount", formatTransactionAmount(form.elements["Amount"].value)]
    ]);
}

function confirmTransfer(form) {
    if (approvedForm === form) {
        return true;
    }

    if (!validateTransaction(form)) {
        return false;
    }

    return showTransactionConfirmation(form, "transfer", [
        ["Sender customer(s)", form.dataset.senderNames],
        ["Sender account", form.elements["SenderAccountId"].value],
        ["Receiver customer(s)", form.dataset.receiverNames],
        ["Receiver account", form.elements["ReceiverAccountId"].value],
        ["Amount", formatTransactionAmount(form.elements["Amount"].value)]
    ]);
}