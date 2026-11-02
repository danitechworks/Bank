document.querySelectorAll(".operation-dropdown").forEach(dropdown => {
    const form = dropdown.closest("form");
    const input = form.elements["Operation"];
    const toggle = dropdown.querySelector("[data-bs-toggle]");

    const choices = dropdown.querySelectorAll("[data-operation]");

    function updateLabel() {
        const selected = [...choices].find(
            choice => choice.dataset.operation === input.value
        );

        toggle.textContent = selected
            ? selected.textContent.trim()
            : "Select an operation";
    }

    choices.forEach(choice => {
        choice.addEventListener("click", () => {
            input.value = choice.dataset.operation;
            input.dispatchEvent(new Event("change", { bubbles: true }));
            updateLabel();
            toggle.focus();
        });
    });

    updateLabel();
});
