using Microsoft.AspNetCore.Builder;

namespace ProjectName.SharedKernel.WebApi;

public class WebApp(WebApplication webApplication)
{
    private WebApplication WebApplication { get; } = webApplication;

    public async Task RunAsync()
    {
        await WebApplication.RunAsync();
    }

    public WebApplication GetApp()
    {
        return this.WebApplication;
    }
}
