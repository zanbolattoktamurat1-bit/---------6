(() => {
    const input = document.getElementById("ProfileImage");
    const preview = document.getElementById("image-preview");
    if (!input || !preview) return;

    input.addEventListener("change", () => {
        const file = input.files && input.files[0];
        if (!file) return;
        if (file.type !== "image/jpeg" && file.type !== "image/png") return;
        if (file.size > 2 * 1024 * 1024) return;
        preview.src = URL.createObjectURL(file);
    });
})();
