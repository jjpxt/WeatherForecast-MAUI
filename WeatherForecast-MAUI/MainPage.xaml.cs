using System.Text.Json;
using WeatherForecast_MAUI.Models;

namespace WeatherForecast_MAUI;

public partial class MainPage : ContentPage
{
    string chaveApi = "678fc6521a95250a295306e83bd09292"; //chave desativada
    CancellationTokenSource ctsBusca;
    bool selecionandoLocal = false;


    public MainPage()
    {
        InitializeComponent();
        _ = Localizar();
    }

    public async Task Localizar()
    {
        try
        {
            LBLLocalizacao.Text = "Localizando...";
            LBLClima.Text = string.Empty;
            IMGClima.Source = null;
            CVPrevisao.ItemsSource = null;
            CVHistorico.ItemsSource = null;
            SHAguarde.IsActive = true;

            var solicitar = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            Location localizacao = await Geolocation.GetLocationAsync(solicitar);

            var nomesLocais = await Geocoding.GetPlacemarksAsync(localizacao);
            var nomeLocal = nomesLocais?.FirstOrDefault();

            if (localizacao == null)
            {
                LBLLocalizacao.Text = "Localização não encontrada";
                return;
            }

            await BuscarClima(localizacao.Latitude, localizacao.Longitude);
            await BuscarLocalizacao(localizacao.Latitude, localizacao.Longitude);
            await BuscarPrevisao(localizacao.Latitude, localizacao.Longitude);
            await BuscarHistorico(localizacao.Latitude, localizacao.Longitude);
        }
        catch (FeatureNotSupportedException)
        {
            LBLLocalizacao.Text = "GPS não suportado neste dispotisitivo";
        }
        catch (FeatureNotEnabledException)
        {
            LBLLocalizacao.Text = "GPS desativado. Ative a localização";
        }
        catch (PermissionException)
        {
            LBLLocalizacao.Text = "Permissão de localização negada";
        }
        catch (Exception ex)
        {
            LBLLocalizacao.Text = $"Erro: {ex.Message}";
        }
        finally
        {
            SHAguarde.IsActive = false;
        }
    }

    public async Task BuscarClima(double latitude, double longitude)
    {
        try
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?lat={latitude}&lon={longitude}&appid={chaveApi}&units=metric&lang=pt_br";

            using HttpClient client = new();
            var resposta = await client.GetAsync(url);

            if (resposta.IsSuccessStatusCode)
            {
                var json = await resposta.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(json);
                var main = doc.RootElement.GetProperty("main");
                var weather = doc.RootElement.GetProperty("weather")[0];

                double temp = main.GetProperty("temp").GetDouble();
                string umidade = main.GetProperty("humidity").GetInt32().ToString();
                string descricao = weather.GetProperty("description").GetString();

                string icone = weather.GetProperty("icon").GetString();
                string iconeUrl = $"https://openweathermap.org/img/wn/{icone}@2x.png";

                IMGClima.Source = iconeUrl;

                LBLClima.Text = $"Temperatura: {temp:F1}°C\nClima: {descricao}\nUmidade: {umidade}";
            }
            else
            {
                LBLClima.Text = $"Não foi possivel obter dados";
            }
        }
        catch (Exception ex)
        {
            LBLClima.Text = $"Erro: {ex.Message}";
        }
    }

    public async Task BuscarLocalizacao(double latitude, double longitude)
    {
        try
        {
            string url = $"https://api.openweathermap.org/geo/1.0/reverse?lat={latitude}&lon={longitude}&limit=1&appid={chaveApi}";

            using HttpClient client = new();
            var resposta = await client.GetAsync(url);

            if (resposta.IsSuccessStatusCode)
            {
                var json = await resposta.Content.ReadAsStringAsync();
                var locais = JsonSerializer.Deserialize<List<GeoLocal>>(json);

                if (locais != null && locais.Count > 0)
                {
                    var local = locais.First();
                    LBLLocalizacao.Text = $"{local.name}\n{local.state}, {local.country}\n\nLatitude: {latitude:F4}" +
                        $"\nLongitude: {longitude:F4}";
                }
            }
            else
            {
                LBLLocalizacao.Text = $"Erro: Não foi possivel obter dados";
            }
        }
        catch (Exception ex)
        {
            LBLLocalizacao.Text = $"Erro: {ex.Message}";
        }
    }

    public async Task BuscarPrevisao(double latitude, double longitude)
    {
        try
        {
            string url = $"https://api.openweathermap.org/data/2.5/forecast?lat={latitude}&lon={longitude}&appid={chaveApi}&units=metric&lang=pt_br";

            using HttpClient client = new();
            var resposta = await client.GetAsync(url);

            if (resposta.IsSuccessStatusCode)
            {
                var json = await resposta.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var lista = doc.RootElement.GetProperty("list");

                var previsoes = new List<Previsao>();

                foreach (var item in lista.EnumerateArray())
                {
                    var dataHora = DateTime.Parse(item.GetProperty("dt_txt").GetString());
                    if (dataHora.Hour == 12)
                    {
                        var main = item.GetProperty("main");
                        var weather = item.GetProperty("weather")[0];

                        previsoes.Add(new Previsao
                        {
                            Data = dataHora.ToString("dd/MM"),
                            Temperatura = main.GetProperty("temp").GetDouble(),
                            Descricao = weather.GetProperty("description").GetString(),
                            Icone = weather.GetProperty("icon").GetString()
                        });
                    }
                }

                CVPrevisao.ItemsSource = previsoes;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", "Falha ao obter previsão", "Ok");
        }
    }

    public async Task BuscarHistorico(double latitude, double longitude)
    {
        try
        {
            string url = $"https://api.openweathermap.org/data/2.5/forecast?lat={latitude}&lon={longitude}&appid={chaveApi}&units=metric&lang=pt_br";

            using HttpClient client = new();
            var resposta = await client.GetAsync(url);

            if (resposta.IsSuccessStatusCode)
            {
                var json = await resposta.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var lista = doc.RootElement.GetProperty("list");

                var previsoes = new List<HistoricoClima>();

                foreach (var item in lista.EnumerateArray().Take(8))
                {
                    var hora = DateTime.Parse(item.GetProperty("dt_txt").GetString());

                    var main = item.GetProperty("main");
                    var weather = item.GetProperty("weather")[0];

                    previsoes.Add(new HistoricoClima
                    {
                        Hora = hora.ToString("HH:mm"),
                        Temperatura = main.GetProperty("temp").GetDouble(),
                        Descricao = weather.GetProperty("description").GetString(),
                        Icone = weather.GetProperty("icon").GetString()
                    });
                }

                CVHistorico.ItemsSource = previsoes;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", "Falha ao obter previsão", "Ok");
        }
    }

    private async void BTNLocalizar_Clicked(object sender, EventArgs e)
    {
        await Localizar();
    }

    private async void TXTLocal_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (selecionandoLocal)
        {
            await Task.Delay(500);
            selecionandoLocal = false;
            return;
        }

        if (string.IsNullOrWhiteSpace(e.NewTextValue) || e.NewTextValue.Length < 3)
        {
            PKLocais.IsVisible = false;
            return;
        }

        ctsBusca?.Cancel();
        ctsBusca = new CancellationTokenSource();

        try
        {
            await Task.Delay(400, ctsBusca.Token);
            var locais = await BuscarLocais(e.NewTextValue);

            PKLocais.ItemsSource = locais;
            PKLocais.IsVisible = locais.Any();
            PKLocais.SelectedIndex = 0;
        }
        catch(TaskCanceledException)
        {

        }
    }

    private async void PKLocais_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (PKLocais.SelectedIndex == 0) return;

        if(PKLocais.SelectedItem is Locais loc)
        {
            selecionandoLocal = true;
            TXTLocal.Text = $"{loc.Nome}, {loc.Estado}, {loc.Pais}";
            PKLocais.IsVisible = false;

            SHAguarde.IsActive = true;

            await BuscarLocalizacao(loc.Lat, loc.Lon);
            await BuscarClima(loc.Lat, loc.Lon);
            await BuscarPrevisao(loc.Lat, loc.Lon);
            await BuscarHistorico(loc.Lat, loc.Lon);

            SHAguarde.IsActive = false;
        }
    }

    public async Task<List<Locais>> BuscarLocais(string texto)
    {
        try
        {
            string url = $"https://api.openweathermap.org/geo/1.0/direct?q={texto}&limit=5&appid={chaveApi}&lang=pt_br";

            using HttpClient client = new();
            var resp = await client.GetAsync(url);

            if (!resp.IsSuccessStatusCode) 
                return new List<Locais>();

            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var lista = new List<Locais>();

            lista.Add(new Locais
            {
                Nome = "Selecione um local",
                Estado = "",
                Pais = "",
                Lat = 0,
                Lon = 0
            });

            foreach(var item in doc.RootElement.EnumerateArray())
            {
                lista.Add(new Locais
                {
                    Nome = item.GetProperty("name").GetString(),
                    Estado = item.TryGetProperty("state", out var s) ? s.GetString() : "",
                    Pais = item.GetProperty("country").GetString(),
                    Lat = item.GetProperty("lat").GetDouble(),
                    Lon = item.GetProperty("lon").GetDouble()
                });
            }

            return lista;
        }
        catch
        {
            return new List<Locais>();
        }
    }
}
