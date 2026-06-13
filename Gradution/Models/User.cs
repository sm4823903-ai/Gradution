namespace Gradution.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
        public ICollection<Unit> Units { get; set; } =new List<Unit>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();

    }
}
