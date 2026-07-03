window.corpWikiClipboard = {
    copy: async function (text) {
        try {
            await navigator.clipboard.writeText(text);
        } catch {
            // Fallback silencioso si el navegador bloquea el acceso al portapapeles.
        }
    }
};
