namespace Service.DTOs.Account
{
    public class UserDto
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FUllName { get; set; }
        public string[] Roles { get; set; } = [];
    }
}