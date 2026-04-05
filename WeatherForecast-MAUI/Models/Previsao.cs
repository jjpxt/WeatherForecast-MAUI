namespace WeatherForecast_MAUI.Models
{
    public class Previsao
    {
        public string Data { get; set; }
        public double Temperatura { get; set; }
        public string Descricao { get; set; }
        public string Icone { get; set; }

        public string IconeUrl => $"https://openweathermap.org/img/wn/{Icone}@2x.png";
    }
}
