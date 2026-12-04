using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;
namespace Shop.Tests;
public class ApiTests
{
    [Fact] public async Task PublicReads_And_AnonymousWrite()
    {
        string path=Path.Combine(Path.GetTempPath(),$"shop-{Guid.NewGuid():N}.db");
        try
        {
            using var factory=new WebApplicationFactory<Program>().WithWebHostBuilder(builder=>{
                builder.UseEnvironment("Development");
                DirectoryInfo? dir=new DirectoryInfo(AppContext.BaseDirectory);
                while(dir is not null && !File.Exists(Path.Combine(dir.FullName,"DotnetJourney.slnx")))dir=dir.Parent;
                if(dir is not null)builder.UseContentRoot(Path.Combine(dir.FullName,"src","Shop.Api"));
                builder.ConfigureAppConfiguration((_,c)=>c.AddInMemoryCollection(new Dictionary<string,string?>{
                    ["ConnectionStrings:Shop"]=$"Data Source={path};Pooling=False",
                    ["Demo:EnsureCreated"]="true"
                }));
            });
            using var client=factory.CreateClient();
            Assert.Equal(HttpStatusCode.OK,(await client.GetAsync("/products")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound,(await client.GetAsync("/products/999")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized,(await client.PostAsJsonAsync("/products",new {name="Kitap",priceInKurus=12000,stock=10})).StatusCode);
        }
        finally {if(File.Exists(path))File.Delete(path);}
    }
}
