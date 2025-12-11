using System.ComponentModel.DataAnnotations;
using WebApplication3.Enums;
namespace WebApplication3.Models
{
    public class Todo
    {

        public string libelle { get; set; }

        public string description { get; set; }

        public string datelimite { get; set; }

        public State statut { get; set; }
        public Guid Id { get; set; }


        // NOUVEAU : Constructeur pour générer automatiquement l'ID
        public Todo()
        {
            Id = Guid.NewGuid();
        }
    }
}