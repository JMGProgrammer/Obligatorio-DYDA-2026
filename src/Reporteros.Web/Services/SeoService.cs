namespace Reporteros.Web.Services;

public sealed class SeoService
{
    public event Action? OnChange;

    private string _title = "REPORTEROS · Deportes Uruguayos";
    private string _description = "Resultados, posiciones, agenda y crónicas del fútbol, básquetbol y esports uruguayos.";
    private string _imageUrl = "https://reporteros.uy/assets/reporteros-banner.png";
    private string _url = "https://reporteros.uy";

    public string Title
    {
        get => _title;
        private set
        {
            _title = value;
            OnChange?.Invoke();
        }
    }

    public string Description
    {
        get => _description;
        private set
        {
            _description = value;
            OnChange?.Invoke();
        }
    }

    public string ImageUrl
    {
        get => _imageUrl;
        private set
        {
            _imageUrl = value;
            OnChange?.Invoke();
        }
    }

    public string Url
    {
        get => _url;
        private set
        {
            _url = value;
            OnChange?.Invoke();
        }
    }

    public void SetMeta(string title, string description, string? imageUrl = null, string? url = null)
    {
        Title = title;
        Description = description;
        ImageUrl = imageUrl ?? "https://reporteros.uy/assets/reporteros-banner.png";
        Url = url ?? "https://reporteros.uy";
    }

    public void Reset()
    {
        Title = "REPORTEROS · Deportes Uruguayos";
        Description = "Resultados, posiciones, agenda y crónicas del fútbol, básquetbol y esports uruguayos.";
        ImageUrl = "https://reporteros.uy/assets/reporteros-banner.png";
        Url = "https://reporteros.uy";
    }
}
