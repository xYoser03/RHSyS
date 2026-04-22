using System.Net;
using System.Net.Http.Headers;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;

namespace RhFrontend.Auth;

public class CustomHttpInterceptor : DelegatingHandler
{
    private readonly ILocalStorageService _localStorage;
    private readonly NavigationManager _navigation;

    public CustomHttpInterceptor(ILocalStorageService localStorage, NavigationManager navigation)
    {
        _localStorage = localStorage;
        _navigation = navigation;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _localStorage.GetItemAsync<string>("authToken", cancellationToken);
        
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            // OJO: Aquí deberíamos intentar usar el RefreshToken si falla el original.
            // Por ahora, si da 401, cerramos sesión inmediatamente por seguridad.
            await _localStorage.RemoveItemAsync("authToken", cancellationToken);
            await _localStorage.RemoveItemAsync("refreshToken", cancellationToken);
            
            // Redirigir al login (usamos forceLoad: true para recargar el estado completo)
            _navigation.NavigateTo("/login", true);
        }

        return response;
    }
}
