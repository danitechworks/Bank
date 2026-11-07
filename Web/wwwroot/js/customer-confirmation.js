function confirmCustomerCreate(form) {
    if (approvedForm === form) {
        return true;
    }

    if (!validateConfirmation(form)) {
        return false;
    }

    const firstName = form.elements["GivenName"].value.trim();
    const lastName = form.elements["Surname"].value.trim();

    return showConfirmation(form, "customer creation", [
        ["Name", `${firstName} ${lastName}`],
        ["City", form.elements["City"].value.trim()],
        ["Country", form.elements["Country"].value],
        ["New account", "Created automatically with a balance of 0,00 kr."]
    ]);
}