function confirmTransaction(form, transactionType) {
    const accountId = form.elements["AccountId"].value;
    const amount = form.elements["Amount"].value;
    const operationSelect = form.elements["Operation"];

    if (!form.checkValidity() || !operationSelect.value) {
        return false;
    }

    const operation = operationSelect.tagName === "SELECT"
        ? operationSelect.options[operationSelect.selectedIndex].text
        : form.querySelector(".operation-dropdown [data-bs-toggle]")
            .textContent.trim();

    return confirm(
        `Confirm ${transactionType}\n\n` +
        `Account number: ${accountId}\n` +
        `Operation: ${operation}\n` +
        `Amount: ${amount}\n\n` +
        `Do you want to continue?`
    );
}

function confirmTransfer(form) {
    if (!form.checkValidity()) {
        form.reportValidity();
        return false;
    }

    if (!operationSelect.value) {
        const error = form.querySelector('[data-valmsg-for="Operation"]');
        if (error) {
            error.textContent = "Select an operation.";
        }

        form.querySelector(".operation-dropdown [data-bs-toggle]")?.focus();
        return false;
    }

    if (window.jQuery && !window.jQuery(form).valid()) {
        return false;
    }

    const sender = form.elements["SenderAccountId"].value;
    const receiver = form.elements["ReceiverAccountId"].value;
    const amount = form.elements["Amount"].value;

    return confirm(
        `Confirm transfer\n\n` +
        `Sender account: ${sender}\n` +
        `Receiver account: ${receiver}\n` +
        `Amount: ${amount}\n\n` +
        `Do you want to continue?`
    );
}
