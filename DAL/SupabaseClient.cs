using Microsoft.Extensions.Configuration;
using Supabase;
using System;
using System.Threading.Tasks;

namespace LightAndVibe.ApiGateway.DAL
{
    public class SupabaseClient
    {
        private readonly IConfiguration _configuration;
        private Client _client;

        public SupabaseClient(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<Client> GetClientAsync()
        {
            if (_client == null)
            {
                var url = _configuration["Supabase:Url"];
                var key = _configuration["Supabase:Key"];

                if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
                {
                    throw new InvalidOperationException("Configurações do Supabase não encontradas no appsettings.json");
                }

                var options = new SupabaseOptions
                {
                    AutoConnectRealtime = false
                };

                _client = new Client(url, key, options);
                await _client.InitializeAsync();
            }

            return _client;
        }
    }
}
