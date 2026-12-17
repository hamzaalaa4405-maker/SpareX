// Add a small client-side check before an admin form is submitted.
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".js-product-form").forEach((form) => {
        form.addEventListener("submit", (event) => {
            const price = Number(form.querySelector("#Price")?.value);
            const stock = Number(form.querySelector("#StockQuantity")?.value);
            const image = form.querySelector("#ImageFile");
            const imageIsSmallEnough = !image?.files?.length || image.files[0].size <= 10 * 1024 * 1024;

            if (image && !imageIsSmallEnough) {
                image.setCustomValidity("Choose an image that is 10 MB or smaller.");
            } else if (image) {
                image.setCustomValidity("");
            }

            const valid = form.checkValidity() && price > 0 && stock >= 0;

            if (!valid) {
                event.preventDefault();
                form.classList.add("was-validated");
                form.reportValidity();
            }
        });
    });
});
