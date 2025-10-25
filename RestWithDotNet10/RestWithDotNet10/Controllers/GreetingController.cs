using Microsoft.AspNetCore.Mvc;
using RestWithDotNet10.Model;

namespace RestWithDotNet10.Controllers;

[ApiController]
[Route("[controller]")]
public class GreetingController : ControllerBase
{
    private static long _counter = 0;
    private static readonly string _template = "Hello, {0}!";

    [HttpGet]
    public Greeting Get([FromQuery] string name = "World")
    {
        var id = Interlocked.Increment(ref _counter);
        var content = string.Format(_template, name);

        return new Greeting(
            Id: 1,
            Content: content
        );
    }
}
