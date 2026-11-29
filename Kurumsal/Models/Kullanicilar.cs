using System.ComponentModel.DataAnnotations;

namespace Kurumsal.Models
{
    public class Kullanicilar
    {
        [Key]
        public int id { get; set; }

        [Required]
        [MaxLength(50)]
        public string mail { get; set; }

        [Required]
        [MaxLength(250)]
        public string sifre { get; set; }

        public int kod {  get; set; }

        public bool durum { get; set; }


    }
}
