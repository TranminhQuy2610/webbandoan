using System.ComponentModel.DataAnnotations;

namespace webbandoan.Models
{
    public class SystemConfig
    {
        [Key]
        public string ConfigKey { get; set; } = string.Empty;
        public string ConfigValue { get; set; } = string.Empty;
    }
}
