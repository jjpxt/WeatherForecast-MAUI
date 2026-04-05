namespace WeatherForecast_MAUI.Models
{
    public class HistoricoClima
    {
        public string Hora { get; set; }
        public double Temperatura { get; set; }
        public string Descricao { get; set; }
        public string Icone { get; set; }

        public string IconeUrl => $"https://openweathermap.org/img/wn/{Icone}@2x.png";
    }
}
