namespace Services.Zone
{
    public class SafeZoneService
    {
        public async static Task<List<Entities.Zone>> getZone()
        {
            var data = await apiTerceirosService.Get("-26.9101", "-48.6705");

            var zones = new List<Entities.Zone>();

            Entities.Zone zone = new();

            if (data != null)
            {
                zone._position._latitude = data.RootElement
                    .GetProperty("latitude")
                    .GetDouble();

                zone._position._longitude = data.RootElement
                    .GetProperty("longitude")
                    .GetDouble();

                zones.Add(zone);
            }

            return zones;
        }
    }
}
