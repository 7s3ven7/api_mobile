namespace Entities
{
    public class Alert
    {

        public string _name { get; set; } = "No name";
        public string _header { get; set; } = "No header";
        public string _severity { get; set; } = "No severity";
        public int _severity_number { get; set; } = 0;
        public DateTime _end_alert { get; set; }
        public string _description { get; set; } = "No description";

    }
}
