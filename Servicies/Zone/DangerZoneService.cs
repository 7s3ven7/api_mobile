namespace Services.Zone
{
    public class DangerZoneService
    {
        public async static Task<List<Entities.Zone>?> getZone(double latitude, double longitude, double radius)
        {

            var data = await ZoneService.getZone(latitude, longitude, radius);

            if (data.Count() == 0)
            {
                return null;
            }

            return data;
        }
    }
}
