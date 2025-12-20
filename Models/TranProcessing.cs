using System.ComponentModel.DataAnnotations;

namespace BlazorWebApp.Models
{
    public class TranProcessing
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string SenderAddress { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string ReceiverAddress { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(140)]
        public string FilePath { get; set; } = string.Empty;
        
        public DateTime? CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
    }
}
