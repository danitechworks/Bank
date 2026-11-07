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

function confirmStaffUserDelete(form) {
    if (approvedForm === form) {
        return true;
    }

    if (!validateConfirmation(form)) {
        return false;
    }

    return showConfirmation(form, "user deletion", [
        ["Username / Email", form.dataset.username],
        ["Warning", "This staff account will be permanently deleted."]
    ], true);
}