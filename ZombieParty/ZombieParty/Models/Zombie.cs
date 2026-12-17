using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ZombieParty.Models
{
    // S23 Labo 1 - PARTIE 2 : Modèle localisé via Resources/Models.Zombie.(en|fr).resx
    public class Zombie
    {
        public int Id { get; set; }

        // [Required] ajouté pour traduire aussi l'erreur lorsque le champ est vide
        // (en .NET 8 avec Nullable=enable, un string non nullable est déjà requis par défaut)
        [Display(Name = "Name")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "ValidationStringMinMax")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string Name { get; set; }

        [Display(Name = "ShortDesc")]
        [StringLength(255, ErrorMessage = "ValidationStringMax")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string ShortDesc { get; set; }

        [Display(Name = "Point")]
        [Range(1, 20, ErrorMessage = "ValidationRange")]
        public int Point { get; set; }

        [Display(Name = "Force")]
        public int Force { get; set; }

        [Display(Name = "Image")]
        [ValidateNever]
        public string Image { get; set; }

        // FACULTATIF on peut formellement identifier le champ lien
        // sinon le champ de foreignKey sera auto généré dans la BD
        // Clé "ZombieType" utilisée aussi sur ZombieTypeId car les formulaires Create/Edit
        // lient leur <label asp-for="@Model.Zombie.ZombieTypeId">
        [Display(Name = "ZombieType")]
        [ForeignKey("ZombieType")]
        public int ZombieTypeId { get; set; }

        [Display(Name = "ZombieType")]
        [ValidateNever]
        public virtual ZombieType? ZombieType { get; set; }

        [Display(Name = "HuntingLogs")]
        [ValidateNever]
        public virtual List<HuntingLog> HuntingLogs { get; set; }
    }
}
