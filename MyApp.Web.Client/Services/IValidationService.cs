namespace MyApp.Services
{
    public interface IValidationService
    {
        bool IsPasswordStrong(string password);
        List<string> GetPasswordErrors(string password);
    }
}
