// Tema düğmesine (.theme-toggle) basılınca açık <-> koyu tema değişir ve seçim hatırlanır.
document.addEventListener("click", (event) => {
    const button = event.target.closest(".theme-toggle");
    if (!button) {
        return;
    }

    const root = document.documentElement;
    const nextTheme = root.dataset.theme === "dark" ? "light" : "dark";

    root.dataset.theme = nextTheme;
    localStorage.setItem("theme", nextTheme);
});

// Blazor sayfa değiştirirken (enhanced navigation) <html>'i sunucudan gelen hâline eşitler
// ve data-theme'i siler. Her sayfa değişiminden sonra kayıtlı temayı geri yazıyoruz.
Blazor.addEventListener("enhancedload", () => {
    document.documentElement.dataset.theme =
        localStorage.getItem("theme") ??
        (matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light");
});