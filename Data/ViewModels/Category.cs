using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace YumBlazor.Data.ViewModels
{
    public class Category
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Required(ErrorMessage ="le nom est obligatoire")]
        public string Name { get; set; } = string.Empty;


    }
}
