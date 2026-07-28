using Microsoft.AspNetCore.Http;

namespace WebApp.Services
{
    public interface ITranslationService
    {
        string GetLang(HttpRequest request);
        string T(string key);
        string GetCurrentLang();
    }

    public class TranslationService : ITranslationService
    {
        private readonly Dictionary<string, Dictionary<string, string>> _translations;
        private readonly IHttpContextAccessor _http;

        public TranslationService(
            Dictionary<string, Dictionary<string, string>> translations,
            IHttpContextAccessor http)
        {
            _translations = translations;
            _http = http;
        }

        public string GetLang(HttpRequest request)
        {
            var lang = request.Headers.AcceptLanguage.ToString();
            if (string.IsNullOrWhiteSpace(lang))
                lang = "en";

            return lang;
        }

        public string GetCurrentLang()
        {
            var langHeader = _http.HttpContext?.Request.Headers.AcceptLanguage.ToString();
            var lang = langHeader?.Split(',').FirstOrDefault()?.Split(';').FirstOrDefault();

            if (string.IsNullOrWhiteSpace(lang))
                lang = "en";

            if (!_translations.ContainsKey(lang))
                lang = "en";

            return lang;
        }

        public string T(string key)
        {
            var langHeader = _http.HttpContext?.Request.Headers.AcceptLanguage.ToString();
            var lang = langHeader?.Split(',').FirstOrDefault()?.Split(';').FirstOrDefault();

            if (string.IsNullOrWhiteSpace(lang))
                lang = "en";

            if (!_translations.ContainsKey(lang))
                lang = "en";

            if (!_translations[lang].TryGetValue(key, out string? value))
                return key;

            return value;
        }
    }

}
