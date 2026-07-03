// Blazor Interactive Server actualiza el DOM con SignalR; cada vez que esto
// ocurre hay que volver a pedirle a Lucide que "pinte" los <i data-lucide>
// nuevos. Usamos un MutationObserver liviano en vez de hooks de Blazor.
(function () {
    function renderIcons() {
        if (window.lucide) {
            window.lucide.createIcons();
        }
    }

    document.addEventListener("DOMContentLoaded", renderIcons);

    const observer = new MutationObserver(() => {
        clearTimeout(window.__corpwikiIconTimer);
        window.__corpwikiIconTimer = setTimeout(renderIcons, 30);
    });

    observer.observe(document.body, { childList: true, subtree: true });
})();
