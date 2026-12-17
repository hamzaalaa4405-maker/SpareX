document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".js-image-input").forEach((input) => {
        const preview = document.getElementById("imagePreview");
        if (!preview) return;

        const originalSource = preview.getAttribute("src");
        let temporarySource = null;

        input.addEventListener("change", () => {
            if (temporarySource) URL.revokeObjectURL(temporarySource);

            const image = input.files?.[0];
            if (!image) {
                if (originalSource) {
                    preview.src = originalSource;
                    preview.classList.remove("d-none");
                } else {
                    preview.removeAttribute("src");
                    preview.classList.add("d-none");
                }
                return;
            }

            temporarySource = URL.createObjectURL(image);
            preview.src = temporarySource;
            preview.classList.remove("d-none");
        });
    });
});
