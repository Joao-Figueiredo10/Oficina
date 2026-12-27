using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyCoreApp.Models;
using System.Text.Json;

namespace Oficina.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;


        public IndexModel(IHttpClientFactory httpClientFactory)

        {

            _httpClientFactory = httpClientFactory;

        }


        public List<Pais> Paises { get; set; } = new();


        [BindProperty(SupportsGet = true)]

        public string? Pesquisa { get; set; }


        public string? Erro { get; set; }


        public async Task OnGetAsync()

        {

            var client = _httpClientFactory.CreateClient(

                "RestCountries");


            try

            {

                string campos =

                    "names.common,names.official," +

                    "codes.alpha_2,flag.emoji";


                if (!string.IsNullOrWhiteSpace(Pesquisa))

                {

                    // Pesquisa apenas pelo nome comum

                    string pesquisa = Uri.EscapeDataString(

                        Pesquisa.Trim());


                    string url =

                        $"countries/v5/names.common?q={pesquisa}" +

                        $"&limit=100&response_fields={campos}";


                    await ObterPaises(client, url);

                }

                else

                {

                    // Listar os países, página a página

                    int offset = 0;

                    bool existemMais = true;


                    while (existemMais)

                    {

                        string url =

                            $"countries/v5?limit=100&offset={offset}" +

                            $"&response_fields={campos}";


                        var response = await client.GetAsync(url);


                        response.EnsureSuccessStatusCode();


                        var json = await response.Content

                            .ReadAsStringAsync();


                        var dados =

                            JsonSerializer.Deserialize<CountryApiResponse>(

                                json);


                        if (dados?.Data == null)

                            break;


                        AdicionarPaises(dados);


                        existemMais =

                            dados.Data.Meta?.More ?? false;


                        offset += 100;

                    }

                }

            }

            catch (HttpRequestException)

            {

                Erro = "Não foi possível comunicar com a REST Countries.";

            }

            catch (JsonException)

            {

                Erro = "Não foi possível interpretar os dados recebidos.";

            }

        }


        private async Task ObterPaises(

            HttpClient client, string url)

        {

            var response = await client.GetAsync(url);


            response.EnsureSuccessStatusCode();


            var json = await response.Content.ReadAsStringAsync();


            var dados =

                JsonSerializer.Deserialize<CountryApiResponse>(json);


            if (dados != null)

                AdicionarPaises(dados);

        }


        private void AdicionarPaises(CountryApiResponse dados)

        {

            if (dados.Data?.Objects == null)

                return;


            foreach (var pais in dados.Data.Objects)

            {

                Paises.Add(new Pais

                {

                    Nome = pais.Names?.Common ?? "",

                    NomeOficial = pais.Names?.Official ?? "",

                    Codigo = pais.Codes?.Alpha2 ?? "",

                    Bandeira = pais.Flag?.Emoji ?? ""

                });

            }

        }


        //public void OnGet()
        //{

        //}
    }
}
