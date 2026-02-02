using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CRUD_Application.Models
{
    public class SignupViewModel
    {
       public string LoginName { get; set; }
       public string UserName { get; set; }
         public string UserPass { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Country { get; set; }
        public IFormFile? ImageFile { get; set; }
     

    }
}
