namespace Account.Core.Entities
{
    public class AccountEntity
    {

        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }
        public RoleTypes Role { get; set; }
        public DateTime CreatedDate { get; set; }
        

    }
}
