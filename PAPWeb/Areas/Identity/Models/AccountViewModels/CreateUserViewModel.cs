using PAP.Resources;
using System.ComponentModel.DataAnnotations;

namespace PAP.Web.Areas.Identity.Models.AccountViewModels
{
    public class CreateUserViewModel
    {
        [Required]
        [Display(Name = "EmailOrUsernameShort", ResourceType = typeof(Resource))]
        public string Email { get; set; } = default!;
    }
}