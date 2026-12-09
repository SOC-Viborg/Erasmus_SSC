namespace Erasmus_SSC.Models
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<UserFile> UserFiles { get; set; } = new();
    }
}
