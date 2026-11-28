public class CoordinateService
{
    public static List<(double Latitude, double Longitude)> GetSquareCorners( double centerLatitude, double centerLongitude, double radiusKm)
    {
        double distance = radiusKm / Math.Sqrt(2);

        double latitudeOffset = distance / 111.32;

        double longitudeOffset = distance /
            (111.32 * Math.Cos(centerLatitude * Math.PI / 180));

        return new List<(double, double)>
        {
            (centerLatitude + latitudeOffset,
             centerLongitude - longitudeOffset),

            (centerLatitude + latitudeOffset,
             centerLongitude + longitudeOffset),

            (centerLatitude - latitudeOffset,
             centerLongitude - longitudeOffset),

            (centerLatitude - latitudeOffset,
             centerLongitude + longitudeOffset)
        };
    }
}
