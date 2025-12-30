namespace WpfCharSuche.Api.Models
{
    public class SearchRequest
    {
        public string? Text { get; set; }
        public string? Pattern { get; set; }
        public bool IgnoreCase { get; set; }
    }
}
