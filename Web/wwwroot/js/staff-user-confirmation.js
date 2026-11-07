function confirmStaffUserEdit(form) {
    if (approvedForm === form) {
        return true;
    }

    if (!validateConfirmation(form)) {
        return false;
    }

    const email = form.elements["Email"].value.trim();
    const roleSelect = form.elements["SelectedRole"];
    const selectedRole = roleSelect.options[roleSelect.selectedIndex].text;

    return showConfirmation(form, "user changes", [
        ["Account", form.dataset.currentUsername],
        ["Username / Email", email],
        ["Current role(s)", form.dataset.currentRoles],
        ["Selected role", selectedRole]
    ]);
}