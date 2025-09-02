using BlazorTest.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : Controller
{
    [HttpGet]
    public ActionResult<IEnumerable<Client>> GetClients()
    {
        
    }

}