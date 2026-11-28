using Entities;
using System.Globalization;

namespace Services.Zone
{
    public class ZoneService
    {
        public async static Task<List<Entities.Zone>> getZone(double latitude, double longitude)
        {

            var coordenations = CoordinateService.GetSquareCorners(latitude, longitude, 10);

            var zones = new List<Entities.Zone>();

            foreach (var point in coordenations)
            {
                var data = await apiTerceirosService.Get(
                    point.Latitude.ToString(CultureInfo.InvariantCulture),
                    point.Longitude.ToString(CultureInfo.InvariantCulture)
                );

                Entities.Zone zone = new();

                if (data != null)
                {
                    zone._position._latitude = data.RootElement
                        .GetProperty("latitude")
                        .GetDouble();

                    zone._position._longitude = data.RootElement
                        .GetProperty("longitude")
                        .GetDouble();

                    zone._temperature = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("temp")
                        .GetDouble();

                    zone._humidity = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("humidity")
                        .GetDouble();

                    zone._precipitation = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("precip")
                        .GetDouble();

                    zone._probality_precipitation = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("precipprob")
                        .GetDouble();

                    zone._wind_speed = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("windspeed")
                        .GetDouble();

                    zone._max_wind_speed = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("windgust")
                        .GetDouble();

                    zone._wind_direction = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("winddir")
                        .GetDouble();

                    zone._visibility = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("visibility")
                        .GetDouble();

                    zone._cloud_cover = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("cloudcover")
                        .GetDouble();

                    zone._conditions = data.RootElement
                        .GetProperty("currentConditions")
                        .GetProperty("conditions")
                        .GetString() ?? "Sem condições";

                    foreach (var alert in data.RootElement.GetProperty("alerts").EnumerateArray())
                    {
                        Alert alert_zone = new();

                        DateTime date = DateTime.Parse(alert.GetProperty("ends").GetString() ?? DateTime.Now.ToString());

                        alert_zone._name = alert.GetProperty("event").GetString() ?? "";

                        string headline = alert.GetProperty("headline").GetString() ?? "";
                        string message = headline.Split("Severidade Grau:")[0].Trim();

                        alert_zone._header = message;

                        string severity = headline.Split("Severidade Grau: ").LastOrDefault() ?? "";


                        switch (severity)
                        {
                            case "Minor":
                                alert_zone._severity_number = 1;
                                alert_zone._severity = "Risco Baixo";
                                break;
                            case "Moderate":
                                alert_zone._severity_number = 2;
                                alert_zone._severity = "Risco Moderado";
                                break;
                            case "Severe":
                                alert_zone._severity_number = 3;
                                alert_zone._severity = "Risco Severo";
                                break;
                            case "Extreme":
                                alert_zone._severity_number = 4;
                                alert_zone._severity = "Risco Extremo";
                                break;
                            default:
                                alert_zone._severity_number = 0;
                                alert_zone._severity = "Risco Desconhecido";
                                break;
                        }

                        alert_zone._end_alert = date;
                        alert_zone._description = alert.GetProperty("description").GetString() ?? "";

                        if (zone._severy_number < alert_zone._severity_number)
                        {
                            zone._severy_number = alert_zone._severity_number;
                        }

                        switch (zone._severy_number)
                        {
                            case 1:
                                zone._type_zone = "Risco Baixo";
                                break;
                            case 2:
                                zone._type_zone = "Risco Moderado";
                                break;
                            case 3:
                                zone._type_zone = "Risco Severo";
                                break;
                            case 4:
                                zone._type_zone = "Risco Extremo";
                                break;
                            default:
                                zone._type_zone = "Risco Desconhecido";
                                break;
                        }

                        zone._alerts.Add(alert_zone);

                    }

                    if(zone._alerts.Count == 0)
                    {
                        zone._type_zone = "Sem Risco";
                    }

                    zones.Add(zone);
                }

            }
            
            return zones;
        }
    }
}
