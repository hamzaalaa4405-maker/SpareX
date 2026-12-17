document.addEventListener("DOMContentLoaded", () => {
    const form = document.querySelector(".js-login-form");
    const roleOptions = [...document.querySelectorAll(".js-login-role")];
    const errorMessage = document.getElementById("rolePickerError");

    // Only one account type can be selected at a time.
    roleOptions.forEach((option) => {
        option.addEventListener("change", () => {
            if (option.checked) {
                roleOptions.filter((other) => other !== option).forEach((other) => {
                    other.checked = false;
                });
            }
            errorMessage.textContent = "";
        });
    });

    form.addEventListener("submit", (event) => {
        const selectedCount = roleOptions.filter((option) => option.checked).length;
        if (selectedCount !== 1) {
            event.preventDefault();
            errorMessage.textContent = "Choose either admin or user before signing in.";
        }
    });
});
