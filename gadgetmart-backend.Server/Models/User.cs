using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gadgetmart_backend.Server.Models
{
    public class User : IdentityUser
    {
        [MaxLength(50)]
        public string Name { get; set; }

        //[MaxLength(50)]
        //public string Password { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Column(TypeName = "datetime")]
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        [Column(TypeName = "datetime")]
        public DateTime Lastlogin { get; set; } = DateTime.Now;

        public bool IsAdmin { get; set; } = false;
    }
}
