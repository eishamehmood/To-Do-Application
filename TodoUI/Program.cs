using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TodoUI;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");



//code for the HTTP client
builder.Services.AddHttpClient();


builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7040") });


builder.Services.AddBlazoredLocalStorage();


await builder.Build().RunAsync();
