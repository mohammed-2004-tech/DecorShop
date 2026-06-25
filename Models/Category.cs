using System.Collections.Generic;

namespace DecorShop.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public ICollection<PhotoAlbum> PhotoAlbums { get; set; }
    }
}
