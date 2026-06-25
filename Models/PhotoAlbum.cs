using System.ComponentModel.DataAnnotations.Schema;

namespace DecorShop.Models
{
    public class PhotoAlbum
    {
        public int Id { get; set; }
        public string Image {  get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }
}
