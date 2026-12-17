document.addEventListener("DOMContentLoaded", () => {
    const categorySelect = document.querySelector(".js-category-select");
    const categoryPanel = document.getElementById("newCategoryPanel");
    const categoryName = document.getElementById("NewCategoryName");

    if (!categorySelect || !categoryPanel || !categoryName) return;

    function updateCategoryField() {
        const addingNewCategory = categorySelect.value === "-1";
        categoryPanel.classList.toggle("d-none", !addingNewCategory);
        categoryName.required = addingNewCategory;
    }

    categorySelect.addEventListener("change", updateCategoryField);
    updateCategoryField();
});
