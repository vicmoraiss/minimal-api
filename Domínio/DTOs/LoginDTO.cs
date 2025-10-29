namespace MinimalAPI.DTOs
{
    public class LoginDTO
    {
        public string email { get; set; } = default!;
        public string senha { get; set; } = default!;
    }
}