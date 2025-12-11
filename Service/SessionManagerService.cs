using System.Text.Json;
using Microsoft.AspNetCore.Http;
using WebApplication3.services;

namespace WebApplication3.services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add(string key, object obj, HttpContext context)
        {
            string chaine = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, chaine);
        }

        public T Get<T>(string key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }
    }
}
