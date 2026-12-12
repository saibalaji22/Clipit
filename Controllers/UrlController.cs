using Clipit.Data;
using Clipit.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clipit.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlsController: ControllerBase
    {
        private readonly UrlsDBContext _dbContext;
        public UrlsController(UrlsDBContext _dbContext)
        {
            this._dbContext = _dbContext;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UrlDTO>>> GetAllUrls()
        {
            //fetches all urls from db
            //map it to dto
            //returns it to client 
            List<UrlDTO> fetchUrlQuery = await _dbContext.UrlS.Select(
                (u) => new UrlDTO(){
                    Id = u.Id,
                    FullUrl = u.FullUrl, 
                    CreatedAt = u.CreatedAt,
                    ClickCount = u.ClickCount, 
                    ShortCode = u.ShortCode
                    }
                ).ToListAsync();
            return Ok(new {IsSuccess = true, urls = fetchUrlQuery});
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<UrlDTO>> GetUrlById([FromRoute]int id)
        {
            UrlDTO? matchingUrlQuery =  await _dbContext.UrlS.Where((u) => u.Id == id).Select(
                (u) => new UrlDTO()
                {
                    Id = u.Id,
                    FullUrl = u.FullUrl,
                    ClickCount = u.ClickCount,
                    CreatedAt = u.CreatedAt,
                    ShortCode = u.ShortCode
                }
            ).FirstOrDefaultAsync();
            if(matchingUrlQuery == null)
            {
                return NotFound(new {IsSuccess = false, Message = "Matchihg url not found"});
            }
            return Ok(new {IsSuccess = true, url = matchingUrlQuery});
        }
        [HttpPost]
        public async Task<ActionResult> CreateNewUrl([FromBody] CreateUrlDTO urlData)
        {
            
            Url newUrl = new Url()
            {
                ShortCode = "abcd",
                FullUrl = urlData.Url,
                ClickCount = 0
            };
            await _dbContext.UrlS.AddAsync(newUrl);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUrlById),new {Id = newUrl.Id},newUrl);
        }
    }
}
