const accountInput = document.getElementById("lookup-account");

        accountInput.addEventListener("change", function () {
            if (this.checkValidity()) {
                this.form.requestSubmit();
            }
        });