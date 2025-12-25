using Microsoft.AspNetCore.Mvc;

namespace AIN.API.Controllers
{
    [Route("errors/{code}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    public class ErrorsController : ControllerBase
    {
        public ActionResult Error(int code)
        {
            return code switch
            {
                400 => BadRequest("BadRequest"),
                401 => Unauthorized("Unauthorized"),
                404 => NotFound("NotFound"),
                500 => StatusCode(500, "InternalServerError"),
                _   => StatusCode(code, "UnExpectedError")
            };
        }
    }
}
