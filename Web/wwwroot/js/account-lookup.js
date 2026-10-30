document.querySelectorAll(
    "#lookup-account, [data-account-lookup]"
).forEach(function (accountInput) {
    accountInput.addEventListener("change", function () {
        if (this.checkValidity()) {
            this.form.requestSubmit();
        }
    });
});