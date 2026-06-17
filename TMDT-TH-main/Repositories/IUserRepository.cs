using webbandoan.Models;

namespace webbandoan.Repositories
{
    /// <summary>
    /// Interface riêng cho User - Kế thừa IRepository và thêm các hàm truy vấn đặc thù cho người dùng.
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> AuthenticateAsync(string username, string password);
        Task<bool> UsernameExistsAsync(string username);
    }
}
