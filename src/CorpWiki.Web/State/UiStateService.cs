namespace CorpWiki.Web.State;

/// <summary>
/// Estado de UI compartido dentro de un mismo circuito de Blazor Server
/// (Scoped = por sesión de usuario): colapso del sidebar, Command Palette
/// y tema claro/oscuro. MainLayout, SidebarNav, TopBar y CommandPalette
/// se suscriben a <see cref="OnChange"/> para re-renderizar cuando cambia.
/// </summary>
public class UiStateService
{
    public event Action? OnChange;

    public bool IsSidebarCollapsed { get; private set; }
    public bool IsCommandPaletteOpen { get; private set; }
    public string Theme { get; private set; } = "dark";

    public void ToggleSidebar()
    {
        IsSidebarCollapsed = !IsSidebarCollapsed;
        NotifyChange();
    }

    public void OpenCommandPalette()
    {
        IsCommandPaletteOpen = true;
        NotifyChange();
    }

    public void CloseCommandPalette()
    {
        IsCommandPaletteOpen = false;
        NotifyChange();
    }

    public void SetTheme(string? theme)
    {
        Theme = theme == "light" ? "light" : "dark";
        NotifyChange();
    }

    public void ToggleTheme() => SetTheme(Theme == "dark" ? "light" : "dark");

    private void NotifyChange() => OnChange?.Invoke();
}
