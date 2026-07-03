// Aplica el tema guardado lo antes posible para evitar "flash" de tema incorrecto.
(function () {
    const saved = localStorage.getItem("corpwiki-theme");
    if (saved === "dark" || saved === "light") {
        document.documentElement.setAttribute("data-theme", saved);
    }
})();

window.corpWikiTheme = {
    save: function (theme) {
        localStorage.setItem("corpwiki-theme", theme);
        document.documentElement.setAttribute("data-theme", theme);
    },
    get: function () {
        return localStorage.getItem("corpwiki-theme") || "dark";
    }
};
