using System.ComponentModel.DataAnnotations;
using WebApplication3.Enums;

namespace WebApplication3.ViewModels
{
    public class TodoEditVM
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string libelle { get; set; }

        [Required]
        public string description { get; set; }

        [DataType(DataType.Date)]
        public string datelimite { get; set; }

        [Required]
        public State statut { get; set; }
    }
}