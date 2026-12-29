using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Covid19.DAL.Models
{
    public class TinhTrang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // Không tự động tăng
        public int MaTT { get; set; }

        [Required]
        [MaxLength(150)]
        public string TenTT { get; set; } = string.Empty;

        // Navigation property (phía 1)
        public ICollection<BenhNhan> BenhNhan { get; set; } = new List<BenhNhan>();
    }
}