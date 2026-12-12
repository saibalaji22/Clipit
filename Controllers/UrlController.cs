using Clipit.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clipit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlsController: ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<UrlDTO>> GetAllUrls()
        {
            //fetches all urls from db
            //map it to dto
            //returns it to client 
            return Ok();
        }
        [HttpPost]
        public ActionResult CreateNewUrl([FromBody] CreateUrlDTO urlData)
        {
            return NoContent();
        }
    }
}
