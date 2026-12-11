using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace YumBlazor.Data
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="le nom est obligatoire")]
        public string Name { get; set; } = string.Empty;


    }
}
