using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ZombieParty.Models
{
    // S23 Labo 1 - PARTIE 2 : Modèle localisé via Resources/Models.ZombieType.(en|fr).resx
    public class ZombieType
    {
        public int Id { get; set; }

        // Utilise [Display(Name = "...")] (et non [DisplayName]) afin que ASP.NET Core
        // traduise automatiquement l'étiquette depuis le fichier .resx
        [Display(Name = "TypeName")]
        [StringLength(25, MinimumLength = 5, ErrorMessage = "ValidationStringMinMax")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string TypeName { get; set; }

        // ErrorMessage pointe vers la clé "ValidationRange" dans le .resx
        [Display(Name = "Point")]
        [Range(2, 5, ErrorMessage = "ValidationRange")]
        public int Point { get; set; }

        [Display(Name = "Zombies")]
        [ValidateNever]
        public virtual List<Zombie>? Zombies { get; set; }
    }
}
