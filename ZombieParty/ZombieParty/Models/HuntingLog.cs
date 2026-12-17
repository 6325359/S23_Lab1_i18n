using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ZombieParty.Models
{
    // S23 Labo 1 - PARTIE 2 : Modèle localisé via Resources/Models.HuntingLog.(en|fr).resx
    public class HuntingLog
    {
        public int Id { get; set; }

        [Display(Name = "Title")]
        [StringLength(25, MinimumLength = 5, ErrorMessage = "ValidationStringMinMax")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string Title { get; set; }

        [Display(Name = "Description")]
        [StringLength(255, ErrorMessage = "ValidationStringMax")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string Description { get; set; }

        [Display(Name = "AdventureDate")]
        public DateTime AdventureDate { get; set; }

        [Display(Name = "Zombies")]
        [ValidateNever]
        public virtual List<Zombie> Zombies { get; set; }
    }
}
