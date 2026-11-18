const countrySelect = document.getElementById("Country");
const countryCodeInput = document.getElementById("CountryCode");

$.validator.addMethod("unicodepattern", function (value, element, pattern) {
    return this.optional(element) || new RegExp(pattern, "u").test(value);
});
$.validator.unobtrusive.adapters.addSingleVal("unicodepattern", "pattern");

$.validator.addMethod("birthday", function (value, element) {
    return !element.validity.badInput &&
        (this.optional(element) ||
            (/^[0-9]{4}-[0-9]{2}-[0-9]{2}$/.test(value) &&
                value >= element.min && value <= element.max));
});
$.validator.unobtrusive.adapters.addBool("birthday");

$.validator.addMethod("postalcode", function (value, element) {
    const pattern = countrySelect.selectedOptions[0]?.dataset.postalCodePattern;
    return this.optional(element) || !pattern || new RegExp(pattern).test(value.trim());
});
$.validator.unobtrusive.adapters.addBool("postalcode");

function updateCountryCode() {
    const selectedOption = countrySelect.options[countrySelect.selectedIndex];
    countryCodeInput.value = selectedOption.dataset.countryCode ?? "";
}

countrySelect.addEventListener("change", () => {
    updateCountryCode();
    const postalCode = $("#Zipcode");
    if (postalCode.val()) {
        postalCode.valid();
    }
});
updateCountryCode();
