using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface ILoginRepository
    {
        Task<ResponseModel> Login(string UserName, string Password);
    }
}
