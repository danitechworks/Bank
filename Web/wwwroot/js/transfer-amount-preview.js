const amountField = document.getElementById("Amount");
const amountPreview = document.getElementById("transfer-amount-preview");
const amountFormatter = new Intl.NumberFormat("sv-SE", {
    style: "currency",
    currency: "SEK"
});

function updateAmountPreview() {
    const amount = amountField.valueAsNumber;
    amountPreview.textContent = Number.isFinite(amount) && amount > 0
        ? amountFormatter.format(amount)
        : "—";
}

amountField.addEventListener("input", updateAmountPreview);
updateAmountPreview();