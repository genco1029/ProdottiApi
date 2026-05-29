using Microsoft.Extensions.Options;
using ProdottiApi.Models;

namespace ProdottiApi;

public class RuntimeChecker
{
    private readonly ApiSettings _apiSettings;
    //public RuntimeChecker(IOptions<ApiSettings> options) => _apiSettings = options.Value;
    public RuntimeChecker(IOptionsMonitor<ApiSettings> options)
    {
        Console.WriteLine("Hello!");
        options.OnChange(setting =>
        {
            Console.WriteLine($"Test {setting}");
        });
    }
}
