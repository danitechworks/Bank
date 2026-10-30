function confirmTransaction(form, transactionType) {
    const accountId = form.elements["AccountId"].value;
    const amount = form.elements["Amount"].value;
    const operationSelect = form.elements["Operation"];

    if (!form.checkValidity() || !operationSelect.value) {
        return false;
    }

    const operation =
        operationSelect.options[operationSelect.selectedIndex].text;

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
