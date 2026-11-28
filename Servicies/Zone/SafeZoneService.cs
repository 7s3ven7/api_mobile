namespace Services.Zone
{
    public class SafeZoneService
    {
        public async static Task<List<Entities.Zone>?> getZone(double latitude, double longitude, double radius)
        {

            var data = await ZoneService.getZone(latitude, longitude, radius);

            foreach (var zone in data)
            {

                if (
                    zone._temperature >= 40 || zone._temperature <= 0 ||
                    zone._wind_speed >= 60 ||
                    zone._max_wind_speed >= 70
                    )
                {
                    zone._severy_number = 3;
                }
                else
                {
                    if (
                        zone._humidity <= 20 ||
                        (zone._precipitation >= 30 && zone._precipitation <= 50) ||
                        (zone._temperature >= 0 && zone._temperature <= 10) ||
                        (zone._wind_speed >= 40 && zone._wind_speed <= 60) ||
                        (zone._max_wind_speed >= 50 && zone._max_wind_speed <= 70)
                        )
                    {
                        zone._severy_number = 2;
                    }
                }

                zone._severy_number = zone._severy_number switch
                {
                    0 => 0,
                    1 => 1,
                    2 => 2,
                    3 or 4 => 3,
                    _ => 0
                };

                if(zone._alerts.Count() < 1 && zone._severy_number < 1)
                {
                    zone._severy_number = 1;
                }

                zone._type_zone = zone._severy_number switch
                {
                    0 => "Segurança Desconhecida",
                    1 => "Zona Segura",
                    2 => "Zona Pouco Segura",
                    3 or 4 => "Zona Insegura",
                    _ => "Segurança Desconhecida"
                };

            }

            if (data.Count() == 0)
            {
                return null;
            }

            return data;
        }
    }
}
