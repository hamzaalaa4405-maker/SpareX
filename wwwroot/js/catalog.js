document.addEventListener("DOMContentLoaded", () => {
    const search = document.getElementById("productSearch");
    const category = document.getElementById("categoryFilter");
    const cards = [...document.querySelectorAll("#productGrid .product-card")];
    const count = document.getElementById("resultCount");
    const noResults = document.getElementById("noResults");

    function filterProducts() {
        const term = (search.value || "").trim().toLowerCase();
        let visible = 0;
        cards.forEach((card) => {
            const matchesText = card.dataset.name.includes(term) || card.dataset.compatible.includes(term);
            const matchesCategory = !category.value || card.dataset.category === category.value;
            const show = matchesText && matchesCategory;
            card.classList.toggle("d-none", !show);
            if (show) visible++;
        });
        count.textContent = `${visible} product${visible === 1 ? "" : "s"}`;
        noResults.classList.toggle("d-none", visible !== 0);
    }

    search.addEventListener("input", filterProducts);
    category.addEventListener("change", filterProducts);
    filterProducts();

    document.querySelectorAll(".js-delete-product").forEach((button) => {
        button.addEventListener("click", async () => {
            if (!window.confirm("Delete this product from the catalog?")) return;
            const token = document.querySelector('#deleteTokenForm input[name="__RequestVerificationToken"]')?.value;
            try {
                const response = await fetch(button.dataset.url, {
                    method: "POST",
                    headers: { "RequestVerificationToken": token }
                });
                if (!response.ok) throw new Error("The product could not be deleted.");
                button.closest(".product-card").remove();
                const remaining = [...document.querySelectorAll("#productGrid .product-card")];
                cards.splice(0, cards.length, ...remaining);
                filterProducts();
            } catch (error) {
                window.alert(error.message);
            }
        });
    });
});
