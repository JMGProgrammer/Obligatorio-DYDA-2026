# Plan de Implementación — Blazor UX Polish (feat/blazor-ux-polish)

**Objetivo:** Elevar la experiencia de usuario de la Blazor Web App a nivel "producción junior" antes de la entrega académica (23:59).

**Branch:** `feat/blazor-ux-polish`  
**Base:** `main` (v1.0.0)  
**Estimación total:** ~2.5-3 horas  
**Criterio de done:** `dotnet build` + `dotnet format --verify-no-changes` + verificación manual en navegador

---

## 1. Pull-to-Refresh en páginas principales (Home, Partidos, Noticias)

**Archivos a tocar:**
- `src/Reporteros.Web/Components/Pages/Home.razor`
- `src/Reporteros.Web/Components/Pages/Partidos.razor`
- `src/Reporteros.Web/Components/Pages/Noticias.razor`
- **Nuevo:** `src/Reporteros.Web/Components/Shared/RefreshContainer.razor` (componente reutilizable)

**Implementación:**
```razor
<!-- RefreshContainer.razor -->
<div class="refresh-container" @onscroll="OnScroll" @ref="scrollRef">
    @if (showPullIndicator)
    {
        <div class="pull-indicator @(pullDistance > threshold ? "ready" : "")">
            <i class="bi bi-arrow-clockwise" style="transform: rotate(@(pullDistance / threshold * 180)deg)"></i>
            <span>@(pullDistance > threshold ? "Soltar para actualizar" : "Tirar para actualizar")</span>
        </div>
    }
    <div class="content" @ref="contentRef">
        @ChildContent
    </div>
</div>

@code {
    [Parameter] public RenderFragment ChildContent { get; set; }
    [Parameter] public EventCallback OnRefresh { get; set; }
    [Parameter] public int Threshold { get; set; } = 80;

    private ElementReference scrollRef, contentRef;
    private double pullDistance;
    private bool showPullIndicator;
    private bool isRefreshing;

    private void OnScroll()
    {
        // JS interop para obtener scrollTop
    }

    private async Task TriggerRefresh()
    {
        if (isRefreshing) return;
        isRefreshing = true;
        showPullIndicator = false;
        await OnRefresh.InvokeAsync();
        isRefreshing = false;
        pullDistance = 0;
        StateHasChanged();
    }
}
```

**Integración en Home.razor:**
```razor
<RefreshContainer OnRefresh="CargarAsync">
    <!-- contenido existente -->
</RefreshContainer>
```

**Esfuerzo:** ~45 min (contenedor reutilizable + 3 páginas)

---

## 2. Paginación "Cargar más" en MatchBrowser y HeadlineList

**Archivos a tocar:**
- `src/Reporteros.Web/Services/ApiClients/ReporterosApiClient.cs` (nuevos métodos)
- `src/Reporteros.Web/Components/Shared/MatchBrowser.razor`
- `src/Reporteros.Web/Components/Shared/HeadlineList.razor`
- **API:** `src/Reporteros.Api/Controllers/PartidosController.cs` + `ArticulosController.cs` (parámetros page/pageSize)

**API - PartidosController:**
```csharp
[HttpGet("por-temporada/{temporadaId:long}")]
public async Task<ActionResult<PagedResult<PartidoReadDTO>>> ObtenerPorTemporada(
    long temporadaId, 
    [FromQuery] int page = 1, 
    [FromQuery] int pageSize = 20,
    CancellationToken ct = default)
{
    var resultado = await _servicio.ObtenerPorTemporadaPaginadoAsync(temporadaId, page, pageSize, ct);
    return Ok(resultado);
}
```

**DTO de respuesta paginada:**
```csharp
// Nuevo: src/Reporteros.Api/DTOs/PagedResult.cs
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages
);
```

**MatchBrowser.razor - botón "Cargar más":**
```razor
@if (hayMas)
{
    <button class="btn btn-outline-primary w-100 mt-3" @onclick="CargarMasAsync" disabled="@cargandoMas">
        @if (cargandoMas) { <span class="spinner-border spinner-border-sm"></span> } 
        Cargar más (@partidosCargados de @total)
    </button>
}
```

**Esfuerzo:** ~60 min (API + cliente + 2 componentes)

---

## 3. Sistema de Toasts/Notificaciones globales

**Archivos nuevos:**
- `src/Reporteros.Web/Components/Shared/ToastContainer.razor`
- `src/Reporteros.Web/Services/ToastService.cs`
- Registro en `Program.cs`

**ToastService.cs:**
```csharp
public sealed class ToastService
{
    public event Action<ToastMessage> OnShow;
    
    public void ShowSuccess(string mensaje, string? titulo = null) 
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Éxito", mensaje, ToastType.Success));
    
    public void ShowError(string mensaje, string? titulo = null) 
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Error", mensaje, ToastType.Error));
    
    public void ShowInfo(string mensaje, string? titulo = null) 
        => OnShow?.Invoke(new ToastMessage(titulo ?? "Info", mensaje, ToastType.Info));
}

public sealed record ToastMessage(string Titulo, string Mensaje, ToastType Tipo);
public enum ToastType { Success, Error, Warning, Info }
```

**ToastContainer.razor (fijo top-right):**
```razor
<div class="toast-container position-fixed top-0 end-0 p-3" style="z-index: 1080">
    @foreach (var toast in toasts)
    {
        <div class="toast show align-items-center text-bg-@CssClass(toast.Tipo) border-0 mb-2" role="alert" style="min-width: 300px">
            <div class="d-flex">
                <div class="toast-body">
                    <strong>@toast.Titulo</strong> @toast.Mensaje
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" @onclick="() => Remover(toast)"></button>
            </div>
        </div>
    }
</div>

@code {
    private List<ToastMessage> toasts = new();
    
    protected override void OnInitialized()
    {
        ToastService.OnShow += Mostrar;
    }
    
    private void Mostrar(ToastMessage msg)
    {
        toasts.Add(msg);
        StateHasChanged();
        _ = AutoRemove(msg);
    }
    
    private async Task AutoRemove(ToastMessage msg)
    {
        await Task.Delay(5000);
        Remover(msg);
    }
}
```

**Uso en componentes admin (ej. PublicarResultado.razor):**
```razor
@inject ToastService Toasts

private async Task PublicarAsync()
{
    try 
    {
        await Api.PublicarResultadoAsync(id, dto);
        Toasts.ShowSuccess("Resultado publicado correctamente");
        NavigationManager.NavigateTo("/partidos");
    }
    catch (ApiException ex)
    {
        Toasts.ShowError(ErroresApi.Describir(ex));
    }
}
```

**Esfuerzo:** ~35 min (servicio + contenedor + integración en 4 páginas admin)

---

## 4. Filtro por deporte en Partidos.razor (query string)

**Archivo:** `src/Reporteros.Web/Components/Pages/Partidos.razor`

**Cambios mínimos (reutiliza lógica de Home.razor):**
```razor
@page "/partidos"
@rendermode InteractiveServer
@inject ReporterosApiClient Api
@inject NavigationManager Nav

[SupplyParameterFromQuery(Name = "deporte")] public string? Deporte { get; set; }
[SupplyParameterFromQuery(Name = "vista")] public string? Vista { get; set; }

// En CargarAsync: filtrar partidos por DeporteActual igual que Home
// En UI: chips de deporte igual que Home (copiar bloque lines 77-92 de Home.razor)
```

**Esfuerzo:** ~15 min (copiar/pegar + ajustar)

---

## 5. Meta tags SEO/Open Graph dinámicos

**Archivos:**
- `src/Reporteros.Web/Components/App.razor` (base)
- `src/Reporteros.Web/Components/Layout/MainLayout.razor` (por página)
- **Nuevo:** `src/Reporteros.Web/Services/SeoService.cs`

**SeoService.cs:**
```csharp
public sealed class SeoService
{
    public event Action OnChange;
    
    public void SetMeta(string title, string description, string? imageUrl = null, string? url = null)
    {
        Title = title;
        Description = description;
        ImageUrl = imageUrl ?? "https://reporteros.uy/assets/reporteros-banner.png";
        Url = url ?? "https://reporteros.uy";
        OnChange?.Invoke();
    }
    
    public string Title { get; private set; } = "REPORTEROS · Deportes Uruguayos";
    public string Description { get; private set; } = "Resultados, agenda y crónicas del fútbol, básquetbol y esports uruguayos.";
    public string ImageUrl { get; private set; }
    public string Url { get; private set; }
}
```

**App.razor (head):**
```razor
<HeadOutlet @rendermode="RenderMode.InteractiveServer" />

@inject SeoService Seo
<title>@Seo.Title</title>
<meta name="description" content="@Seo.Description" />
<meta property="og:title" content="@Seo.Title" />
<meta property="og:description" content="@Seo.Description" />
<meta property="og:image" content="@Seo.ImageUrl" />
<meta property="og:url" content="@Seo.Url" />
<meta property="og:type" content="website" />
<meta name="twitter:card" content="summary_large_image" />
```

**En cada página (ej. EquipoDetalle.razor):**
```razor
@inject SeoService Seo

protected override void OnParametersSet()
{
    if (perfil is not null)
    {
        Seo.SetMeta(
            $"{perfil.Nombre} — REPORTEROS",
            $"Perfil de {perfil.Nombre}: palmarés, temporadas y partidos.",
            AssetResolver.ResolveTeamLogo(perfil.Slug),
            NavigationManager.Uri
        );
    }
}
```

**Esfuerzo:** ~25 min (servicio + head + 6 páginas clave)

---

## 6. Validación client-side en formularios admin (DataAnnotations)

**Archivos:**
- `src/Reporteros.Api/DTOs/*.cs` (añadir atributos)
- `src/Reporteros.Web/Components/Pages/Admin/*.razor` (usar EditForm + ValidationSummary)

**Ejemplo - CompeticionCreateDTO:**
```csharp
public sealed record CompeticionCreateDTO(
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "2-120 caracteres")]
    string Nombre,
    
    [Required(ErrorMessage = "Seleccioná un deporte")]
    long DeporteId,
    
    [Required(ErrorMessage = "El ámbito es obligatorio")]
    string Ambito,
    
    [Required(ErrorMessage = "El formato es obligatorio")]
    string Formato,
    
    long? JuegoId,
    string? UrlLogo
);
```

**En CompeticionesCrear.razor:**
```razor
<EditForm Model="@modelo" OnValidSubmit="@GuardarAsync">
    <DataAnnotationsValidator />
    <ValidationSummary class="text-danger" />
    
    <div class="mb-3">
        <label class="form-label">Nombre</label>
        <InputText @bind-Value="modelo.Nombre" class="form-control" />
        <ValidationMessage For="@(() => modelo.Nombre)" class="text-danger" />
    </div>
    <!-- resto campos -->
    <button type="submit" class="btn btn-primary" disabled="@cargando">
        @if (cargando) { <span class="spinner-border spinner-border-sm"></span> } Guardar
    </button>
</EditForm>
```

**Esfuerzo:** ~30 min (DTOs + 4 formularios admin)

---

## Checklist de Verificación (Definition of Done)

| Item | Comando/Verificación |
|------|---------------------|
| **Build limpio** | `dotnet build Reporteros.sln --configuration Release` |
| **Formato** | `dotnet format Reporteros.sln --verify-no-changes` |
| **Tests pasan** | `dotnet test` |
| **Home: pull-to-refresh** | Manual: drag down → spinner → recarga |
| **Partidos/Noticias: paginación** | Manual: scroll → "Cargar más" → append items |
| **Toasts admin** | Manual: publicar resultado → toast verde ↑ |
| **Filtro deporte /partidos** | Manual: `/partidos?deporte=futbol` → solo fútbol |
| **Meta tags** | Ver fuente HTML: `<meta property="og:...">` presentes |
| **Validación forms** | Manual: submit vacío → mensajes rojos sin ir a API |

---

## Orden de Implementación Recomendado

1. **ToastService + ToastContainer** (base para feedback en todo lo demás) — 35 min
2. **Pull-to-refresh (RefreshContainer + 3 páginas)** — 45 min  
3. **Paginación API + MatchBrowser + HeadlineList** — 60 min
4. **Filtro deporte Partidos.razor** — 15 min
5. **SEO/Open Graph (SeoService + 6 páginas)** — 25 min
6. **Validación DataAnnotations (DTOs + 4 forms)** — 30 min
7. **Verificación completa + commit** — 20 min

**Total estimado: ~3.5h** (con buffer)

---

## Commits Sugeridos (Conventional Commits en español)

```bash
git add -A
git commit -m "feat(web): add ToastService y ToastContainer para notificaciones globales"

git add -A
git commit -m "feat(web): implementar pull-to-refresh en Home, Partidos y Noticias"

git add -A
git commit -m "feat(api+web): paginación 'Cargar más' en MatchBrowser y HeadlineList"

git add -A
git commit -m "feat(web): filtro por deporte en /partidos via query string"

git add -A
git commit -m "feat(web): meta tags SEO/Open Graph dinámicos con SeoService"

git add -A
git commit -m "feat(web): validación client-side DataAnnotations en formularios admin"

# Final
git tag v1.1.0
```

---

## Notas de Riesgo / Rollback

- **Paginación API:** Requiere cambios en controladores + servicios + DTOs. Si hay tiempo justo, priorizar solo MatchBrowser (Partidos) y dejar HeadlineList para后续.
- **Pull-to-refresh:** Requiere JS interop para scroll nativo. Alternativa rápida: botón "Actualizar" flotante (FAB) bottom-right — 10 min vs 45 min.
- **SEO:** Solo útil si hay SSR/prerender. En InteractiveServer los bots no ejecutan WASM; pero cumple requisito académico "meta tags presentes".

---

**¿Empezamos por el ToastService (base para todo lo demás) o preferís el pull-to-refresh visual primero?**