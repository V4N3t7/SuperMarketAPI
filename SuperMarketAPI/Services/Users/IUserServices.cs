using SuperMarketAPI.DTOs;

namespace SuperMarketAPI.Services.Users
{
    public interface IUserServices
    {
        Task<int> PostUser(UserRequest user);
        Task<List<UserResponse>> GetUsers();
        Task<UserResponse> GetUser(int userId);
        Task<int> PutUser(int userId, UserRequest user);
        Task<int> DeleteUser(int userId);
    }
}
