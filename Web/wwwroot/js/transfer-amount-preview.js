const amountField = document.getElementById("Amount");
const amountPreview = document.getElementById("transfer-amount-preview");
function updateAmountPreview() {
    const amount = amountField.valueAsNumber;
    amountPreview.textContent = Number.isFinite(amount) && amount > 0
        ? formatSek(amount)
        : "—";
}

amountField.addEventListener("input", updateAmountPreview);
updateAmountPreview();
