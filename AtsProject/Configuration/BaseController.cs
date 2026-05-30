using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AtsProject.Configuration
{

    [Authorize]
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
    }
}
