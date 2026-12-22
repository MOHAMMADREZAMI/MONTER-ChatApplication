using System.ComponentModel.DataAnnotations;

namespace MONTER.Models
{
    public class Devices
    {

        [Key]
        public string DeviceId { get; set; }
        public string username { get; set; }
        public string token { get; set; }
        public string platform { get; set; }
        public int? chatid { get; set; }
    }
}
