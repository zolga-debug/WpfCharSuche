using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using WpfCharSuche.Web.Models;
namespace WpfCharSuche.Web.Controllers
{
    public class SearchController : Controller
    {
        private const string ApiUrl = "https://localhost:7198/count";

        // GET: /Search
        [HttpGet]
        public IActionResult Index()
        {
            return View(new SearchRequest());
        }

        // POST: /Search
        [HttpPost]
        public async Task<IActionResult> Index(SearchRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var client = new HttpClient();

            // ⚠️ DTO для API (НЕ модель Web)
            var apiRequest = new
            {
                text = model.Text,
                pattern = model.Pattern,
                ignoreCase = model.IgnoreCase
            };

            var json = JsonSerializer.Serialize(apiRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync(ApiUrl, content);
            }
            catch
            {
                ViewBag.Error = "API ist nicht erreichbar";
                return View(model);
            }

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"API Fehler: {response.StatusCode}";
                return View(model);
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<SearchResponse>(responseJson);

            model.Count = result?.count ?? 0;

            return View(model);
        }

    }
}