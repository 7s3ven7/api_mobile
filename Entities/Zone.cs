namespace Entities
{
    public class Zone
    {
        public string _type_zone { get; set; } = "No type";
        public int _severy_number { get; set; } = 0;
        public Position _position { get; set; } = new();
        public int _level_zone { get; set; } = 0;
        public double _radius { get; set; } = 0;
        public double _temperature { get; set; } = 0;
        public double _humidity { get; set; } = 0;
        public double _precipitation { get; set; } = 0;
        public double _probality_precipitation { get; set; } = 0;
        public double _wind_speed { get; set; } = 0;
        public double _max_wind_speed { get; set; } = 0;
        public double _wind_direction { get; set; } = 0;
        public double _visibility { get; set; } = 0;
        public double _cloud_cover { get; set; } = 0;
        public string _conditions { get; set; } = "No conditions";
        public List<Alert> _alerts { get; set; } = new();
    }
}