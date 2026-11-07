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

    if (!validateConfirmation(form)) {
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

    return showConfirmation(form, transactionType, [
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

    if (!validateConfirmation(form)) {
        return false;
    }

    return showConfirmation(form, "transfer", [
        ["Sender customer(s)", form.dataset.senderNames],
        ["Sender account", form.elements["SenderAccountId"].value],
        ["Receiver customer(s)", form.dataset.receiverNames],
        ["Receiver account", form.elements["ReceiverAccountId"].value],
        ["Amount", formatTransactionAmount(form.elements["Amount"].value)]
    ]);
}
