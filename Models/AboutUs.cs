using Microsoft.VisualBasic;

namespace DecorShop.Models
{
    public class AboutUs
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }

        public string AboutMeSubTitle { get; set; }

        public string NameOnThePic { get; set; }
        public string ShortDescriptionOnThePic { get; set; }
        
        public string Specialization { get; set; }
        public string DateOfBirth { get; set; }
        public string Education { get; set; }
        public string Hobby { get; set; }
    }
}
