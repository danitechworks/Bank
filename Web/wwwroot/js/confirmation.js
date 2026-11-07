let approvedForm = null;

function validateConfirmation(form) {
    if (!form.reportValidity()) {
        return false;
    }

    if (window.jQuery?.fn.valid && !window.jQuery(form).valid()) {
        return false;
    }

    return true;
}

function showConfirmation(form, action, details, destructive = false) {
    const modalElement = document.getElementById("transactionConfirmation");
    const title = document.getElementById("transactionConfirmationTitle");
    const container = document.getElementById("transactionConfirmationDetails");
    const button = document.getElementById("confirmTransactionButton");

    title.textContent = `Confirm ${action}`;
    button.textContent = `Confirm ${action}`;
    button.disabled = false;
    button.classList.toggle("btn-danger", destructive);
    button.classList.toggle("btn-primary", !destructive);
    container.replaceChildren();

    for (const [label, value] of details) {
        const line = document.createElement("div");
        const heading = document.createElement("strong");

        heading.textContent = `${label}: `;
        line.append(heading, document.createTextNode(value ?? ""));
        container.appendChild(line);
    }

    button.onclick = () => {
        if (!validateConfirmation(form)) {
            bootstrap.Modal.getInstance(modalElement).hide();
            return;
        }

        button.disabled = true;
        approvedForm = form;

        try {
            form.requestSubmit();
        } finally {
            approvedForm = null;
            button.disabled = false;
        }
    };

    bootstrap.Modal.getOrCreateInstance(modalElement).show();
    return false;
}
