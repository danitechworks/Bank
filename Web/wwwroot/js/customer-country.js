const countrySelect = document.getElementById("Country");
const countryCodeInput = document.getElementById("CountryCode");

function updateCountryCode() {
    const selectedOption = countrySelect.options[countrySelect.selectedIndex];
    countryCodeInput.value = selectedOption.dataset.countryCode ?? "";
}

countrySelect.addEventListener("change", updateCountryCode);
updateCountryCode();