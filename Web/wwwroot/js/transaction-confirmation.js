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
