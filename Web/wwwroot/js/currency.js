const sekFormatter = new Intl.NumberFormat("sv-SE", {
    style: "currency",
    currency: "SEK",
    currencyDisplay: "code",
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
});

function formatSek(value) {
    return sekFormatter.format(value);
}
