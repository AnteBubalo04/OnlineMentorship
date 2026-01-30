using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Table("Logs")]
    public class Log
    {
        public int Id { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now;

        [Required, StringLength(20)]
        public string Level { get; set; } = "Info";

        [Required]
        public string Message { get; set; } = string.Empty;
    }
}
