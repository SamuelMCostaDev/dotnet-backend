using Microsoft.AspNetCore.Mvc;

namespace MeuBackend.Controllers;

[ApiController]
[Route("api/teste")]
public class TesteController : ControllerBase
{
    [HttpGet]
    public string Get()
    {
        return "controller funcionando";
    }
}