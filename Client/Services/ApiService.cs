using System.Net.Http.Json;
using Client.Models;

namespace Client.Services;

/// <summary>
/// Service for API communication
/// </summary>
public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    // ==================== USUARIOS ====================

    public async Task<ApiResponse<LoginResponseDto>?> LoginAsync(UsuarioLoginDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/usuarios/login", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();
    }

    public async Task<ApiResponse<UsuarioDto>?> RegisterAsync(UsuarioCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/usuarios/register", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<UsuarioDto>>();
    }

    public async Task<ApiResponse<UsuarioDto>?> GetUsuarioAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<UsuarioDto>>($"api/usuarios/{id}");
    }

    // ==================== TAREAS ====================

    public async Task<ApiResponse<List<TareaDto>>?> GetTareasUsuarioAsync(int usuarioId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<TareaDto>>>($"api/tareas/usuario/{usuarioId}");
    }

    public async Task<ApiResponse<List<TareaDto>>?> GetTareasByEstadoAsync(int usuarioId, string estado)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<TareaDto>>>($"api/tareas/usuario/{usuarioId}/estado/{estado}");
    }

    public async Task<ApiResponse<List<TareaDto>>?> GetTareasByCategoriaAsync(int categoriaId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<TareaDto>>>($"api/tareas/categoria/{categoriaId}");
    }

    public async Task<ApiResponse<TareaDto>?> GetTareaAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<TareaDto>>($"api/tareas/{id}");
    }

    public async Task<ApiResponse<TareaCompleteDto>?> GetTareaCompleteAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<TareaCompleteDto>>($"api/tareas/{id}/complete");
    }
    
    public async Task<ApiResponse<TareaCompleteDto>?> GetTareaCompletaAsync(int id)
    {
        return await GetTareaCompleteAsync(id);
    }

    public async Task<ApiResponse<TareaDto>?> CreateTareaAsync(TareaCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/tareas", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TareaDto>>();
    }

    public async Task<ApiResponse<TareaDto>?> UpdateTareaAsync(int id, TareaUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/tareas/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TareaDto>>();
    }

    public async Task<ApiResponse<bool>?> DeleteTareaAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/tareas/{id}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
    }

    public async Task<ApiResponse<TareaDto>?> CambiarEstadoTareaAsync(int id, string nuevoEstado)
    {
        var response = await _httpClient.PatchAsync($"api/tareas/{id}/estado/{nuevoEstado}", null);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TareaDto>>();
    }

    // ==================== CATEGORIAS ====================

    public async Task<ApiResponse<List<CategoriaDto>>?> GetCategoriasUsuarioAsync(int usuarioId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<CategoriaDto>>>($"api/categorias/usuario/{usuarioId}");
    }

    public async Task<ApiResponse<CategoriaDto>?> GetCategoriaAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<CategoriaDto>>($"api/categorias/{id}");
    }

    public async Task<ApiResponse<CategoriaDto>?> CreateCategoriaAsync(CategoriaCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/categorias", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<CategoriaDto>>();
    }

    public async Task<ApiResponse<CategoriaDto>?> UpdateCategoriaAsync(int id, CategoriaUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/categorias/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<CategoriaDto>>();
    }

    public async Task<ApiResponse<bool>?> DeleteCategoriaAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/categorias/{id}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
    }

    // ==================== CHECKLIST ITEMS ====================

    public async Task<ApiResponse<List<ChecklistItemDto>>?> GetChecklistItemsAsync(int tareaId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<ChecklistItemDto>>>($"api/checklistitems/tarea/{tareaId}");
    }

    public async Task<ApiResponse<ChecklistItemDto>?> CreateChecklistItemAsync(ChecklistItemCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/checklistitems", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<ChecklistItemDto>>();
    }

    public async Task<ApiResponse<ChecklistItemDto>?> UpdateChecklistItemAsync(int id, ChecklistItemUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/checklistitems/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<ChecklistItemDto>>();
    }

    public async Task<ApiResponse<ChecklistItemDto>?> ToggleChecklistItemAsync(int id)
    {
        var response = await _httpClient.PatchAsync($"api/checklistitems/{id}/toggle", null);
        return await response.Content.ReadFromJsonAsync<ApiResponse<ChecklistItemDto>>();
    }

    public async Task<ApiResponse<bool>?> DeleteChecklistItemAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/checklistitems/{id}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
    }

    // ==================== NOTAS ====================

    public async Task<ApiResponse<List<NotasTareaDto>>?> GetNotasAsync(int tareaId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<NotasTareaDto>>>($"api/notas/tarea/{tareaId}");
    }

    public async Task<ApiResponse<NotasTareaDto>?> CreateNotaAsync(NotasTareaCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/notas", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<NotasTareaDto>>();
    }

    public async Task<ApiResponse<bool>?> DeleteNotaAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/notas/{id}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
    }

    // ==================== DEPENDENCIAS ====================

    public async Task<ApiResponse<List<TareaDependenciaDto>>?> GetDependenciasAsync(int tareaId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<TareaDependenciaDto>>>($"api/dependencias/tarea/{tareaId}/dependencias");
    }

    public async Task<ApiResponse<List<TareaDependenciaDto>>?> GetDependientesAsync(int tareaId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<List<TareaDependenciaDto>>>($"api/dependencias/tarea/{tareaId}/dependientes");
    }

    public async Task<ApiResponse<TareaDependenciaDto>?> CreateDependenciaAsync(TareaDependenciaCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/dependencias", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TareaDependenciaDto>>();
    }

    public async Task<ApiResponse<bool>?> DeleteDependenciaAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/dependencias/{id}");
        return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
    }

    public async Task<ApiResponse<bool>?> CanStartTareaAsync(int tareaId)
    {
        return await _httpClient.GetFromJsonAsync<ApiResponse<bool>>($"api/dependencias/tarea/{tareaId}/can-start");
    }

    // ==================== USUARIO PERFIL ====================

    public async Task<ApiResponse<UsuarioDto>?> UpdateUsuarioAsync(int id, UsuarioUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/usuarios/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<UsuarioDto>>();
    }

    public async Task<ApiResponse<bool>?> ChangePasswordAsync(int id, string currentPassword, string newPassword)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/usuarios/{id}/change-password", 
            new { CurrentPassword = currentPassword, NewPassword = newPassword });
        return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
    }
}
