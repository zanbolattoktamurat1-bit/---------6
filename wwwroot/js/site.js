(() => {
    const button = document.querySelector(".menu-toggle");
    const sidebar = document.getElementById("sidebar");
    if (!button || !sidebar) return;

    button.addEventListener("click", () => {
        const isOpen = sidebar.classList.toggle("open");
        button.setAttribute("aria-expanded", String(isOpen));
    });

    document.addEventListener("click", event => {
        if (window.innerWidth > 800 || !sidebar.classList.contains("open")) return;
        if (sidebar.contains(event.target) || button.contains(event.target)) return;
        sidebar.classList.remove("open");
        button.setAttribute("aria-expanded", "false");
    });
})();
