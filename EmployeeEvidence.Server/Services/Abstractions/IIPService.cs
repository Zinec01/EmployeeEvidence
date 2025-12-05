namespace EmployeeEvidence.Server.Services.Abstractions
{
    public interface IIPService
    {
        Task<string> GetIPCountryCode(string ipAddress);
    }
}
