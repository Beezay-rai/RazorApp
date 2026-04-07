using System.ComponentModel.DataAnnotations;

namespace Frontend.Data
{
    public class MyRatePolicy
    {
        [Key]
        public int Id { get; set; }
        public string RouteId { get; set; }
        public int rateLimit { get; set; }  
    }
}
