using Clipit.Data;
using Clipit.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NanoidDotNet;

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
        [ProducesResponseType(StatusCodes.Status200OK)]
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
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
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
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult> CreateNewUrl([FromBody] CreateUrlDTO urlData)
        {
            
            Url newUrl = new Url()
            {
                ShortCode = Nanoid.Generate(size:6),
                FullUrl = urlData.Url,
                ClickCount = 0
            };
            await _dbContext.UrlS.AddAsync(newUrl);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUrlById),new {Id = newUrl.Id},newUrl);
        }
        [HttpGet("{shortCode}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status302Found)]
        public async Task<ActionResult> RedirectToFullUrl([FromRoute] string shortCode)
        {
            Url? matchingUrlData = await _dbContext.UrlS.Where((u) => u.ShortCode == shortCode).FirstOrDefaultAsync();
            if(matchingUrlData == null)
            {
                return NotFound(new {IsSuccess = false, Message = "Url with given short code not found"});
            }
            matchingUrlData.ClickCount += 1;
            await _dbContext.SaveChangesAsync();
            return Redirect(matchingUrlData.FullUrl);
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult> DeleteUrlById([FromRoute] int id)
        {
            Url? matchingUrlData = await _dbContext.UrlS.Where((u) => u.Id == id).FirstOrDefaultAsync();
            if(matchingUrlData == null)
            {
                return NotFound(new {IsSuccess = false, Message = "Url with given id not found"});
            }
            _dbContext.Remove(matchingUrlData);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
