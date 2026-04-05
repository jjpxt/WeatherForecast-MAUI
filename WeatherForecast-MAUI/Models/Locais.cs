namespace WeatherForecast_MAUI.Models;

public class Locais
{
    public string Nome { get; set; }
    public string Estado { get; set; }
    public string Pais { get; set; }
    public double Lat{ get; set; }
    public double Lon{ get; set; }

    public override string ToString()
    {
        return $"{Nome}, {Estado}, {Pais}";
    }
}
