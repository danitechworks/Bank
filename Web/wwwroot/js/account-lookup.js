document.querySelectorAll(
    "#lookup-account, [data-account-lookup], [data-submit-on-change]"
).forEach(function (input) {
    input.addEventListener("change", function () {
        if (this.checkValidity()) {
            this.form.requestSubmit();
        }
    });
});
