(() => {
    const search = document.querySelector("#product-search");
    const filter = document.querySelector("#status-filter");
    const rows = [...document.querySelectorAll(".product-row")];
    const count = document.querySelector("#results-count");
    const emptyState = document.querySelector("#empty-state");
    const seeAll = document.querySelector("#see-all");
    const sidebar = document.querySelector("#app-sidebar");
    const menuButton = document.querySelector("#mobile-menu");
    const toast = document.querySelector("#toast-message");
    let toastTimer;

    const showToast = (message) => {
        if (!toast) {
            return;
        }
        toast.textContent = message;
        toast.classList.add("visible");
        window.clearTimeout(toastTimer);
        toastTimer = window.setTimeout(() => toast.classList.remove("visible"), 2600);
    };

    document.addEventListener("keydown", (event) => {
        if (search && (event.metaKey || event.ctrlKey) && event.key.toLowerCase() === "k") {
            event.preventDefault();
            search.focus();
        }
        if (event.key === "Escape") {
            search?.blur();
            sidebar?.classList.remove("open");
            menuButton?.setAttribute("aria-expanded", "false");
        }
    });

    menuButton?.addEventListener("click", () => {
        const isOpen = sidebar.classList.toggle("open");
        menuButton.setAttribute("aria-expanded", String(isOpen));
    });

    if (search && filter && count && emptyState && seeAll) {
        let showAll = false;

        const updateInventory = () => {
            const query = search.value.trim().toLocaleLowerCase();
            const selectedStatus = filter.value;
            const matches = rows.filter((row) => {
                const matchesQuery = row.dataset.name.includes(query)
                    || row.dataset.sku.includes(query)
                    || row.dataset.category.includes(query);
                const matchesStatus = selectedStatus === "all" || row.dataset.status === selectedStatus;
                return matchesQuery && matchesStatus;
            });
            const visibleRows = showAll || query || selectedStatus !== "all" ? matches : matches.slice(0, 5);

            rows.forEach((row) => {
                row.hidden = !visibleRows.includes(row);
            });
            emptyState.hidden = matches.length > 0;
            count.textContent = `Showing ${visibleRows.length} of ${matches.length} products`;
            seeAll.hidden = query.length > 0 || selectedStatus !== "all";
            seeAll.innerHTML = `${showAll ? "Show less" : "See all"} <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M5 12h14m-6-6 6 6-6 6" /></svg>`;
        };

        search.addEventListener("input", updateInventory);
        filter.addEventListener("change", updateInventory);
        seeAll.addEventListener("click", () => {
            showAll = !showAll;
            updateInventory();
        });
        updateInventory();
    }

    document.querySelectorAll("[data-coming-soon]").forEach((link) => {
        link.addEventListener("click", (event) => {
            event.preventDefault();
            showToast(`${link.dataset.comingSoon} workspace is coming soon.`);
            sidebar?.classList.remove("open");
            menuButton?.setAttribute("aria-expanded", "false");
        });
    });

    document.querySelectorAll(".row-action").forEach((button) => {
        button.addEventListener("click", () => showToast("Product actions will be available when inventory management is connected."));
    });

    document.querySelector(".notification-button")?.addEventListener("click", () => {
        showToast("You’re all caught up on notifications.");
    });
})();
