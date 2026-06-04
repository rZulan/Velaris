namespace Application.Common.Interfaces
{
    public interface IUserService
    {
        public Task<List<string>> GetUserPermissionsAsync(int userId);
    }
}
