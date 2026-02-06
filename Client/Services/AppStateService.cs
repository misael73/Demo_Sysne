using Microsoft.JSInterop;
using System.Text.Json;

namespace Client.Services;

/// <summary>
/// Service to manage application state with localStorage persistence
/// </summary>
public class AppStateService
{
    private readonly IJSRuntime _jsRuntime;
    private const string StorageKey = "taskflow_session";
    private bool _isInitialized = false;

    public int? UsuarioId { get; private set; }
    public string? UsuarioNombre { get; private set; }
    public string? UsuarioEmail { get; private set; }
    public bool IsAuthenticated => UsuarioId.HasValue;

    public event Action? OnChange;

    public AppStateService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Initialize state from localStorage. Call this on app startup.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_isInitialized) return;
        
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (!string.IsNullOrEmpty(json))
            {
                var session = JsonSerializer.Deserialize<SessionData>(json);
                if (session != null)
                {
                    UsuarioId = session.UsuarioId;
                    UsuarioNombre = session.UsuarioNombre;
                    UsuarioEmail = session.UsuarioEmail;
                    NotifyStateChanged();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading session from localStorage: {ex.Message}");
        }
        
        _isInitialized = true;
    }

    public async Task SetUsuarioAsync(int id, string nombre, string email)
    {
        UsuarioId = id;
        UsuarioNombre = nombre;
        UsuarioEmail = email;
        
        await SaveToStorageAsync();
        NotifyStateChanged();
    }

    public async Task ClearUsuarioAsync()
    {
        UsuarioId = null;
        UsuarioNombre = null;
        UsuarioEmail = null;
        
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKey);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error clearing session from localStorage: {ex.Message}");
        }
        
        NotifyStateChanged();
    }

    private async Task SaveToStorageAsync()
    {
        try
        {
            var session = new SessionData
            {
                UsuarioId = UsuarioId,
                UsuarioNombre = UsuarioNombre,
                UsuarioEmail = UsuarioEmail
            };
            var json = JsonSerializer.Serialize(session);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving session to localStorage: {ex.Message}");
        }
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

    private class SessionData
    {
        public int? UsuarioId { get; set; }
        public string? UsuarioNombre { get; set; }
        public string? UsuarioEmail { get; set; }
    }
}
