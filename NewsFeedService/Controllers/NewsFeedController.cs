using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using NewsFeedService.WebAPI.Data;
using NewsFeedService.WebAPI.Services;

namespace NewsFeedService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsFeedController : ControllerBase
    {
        private const string CacheKey = "all_news";
        private readonly INewsFeedService _newsFeedService;
        private readonly IMemoryCache _memoryCache;

        public NewsFeedController(INewsFeedService newsFeedService, IMemoryCache memoryCache)
        {
            _newsFeedService = newsFeedService;
            _memoryCache = memoryCache;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = (await _newsFeedService.Get(new[] { id }, null)).FirstOrDefault();
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Filters filters)
        {
            bool noFilters = (filters.AuthorNames == null || !filters.AuthorNames.Any())
                          && (filters.Body == null || !filters.Body.Any())
                          && (filters.Title == null || !filters.Title.Any());

            if (noFilters && _memoryCache.TryGetValue(CacheKey, out IEnumerable<NewsFeedItem>? cachedItems))
            {
                return Ok(cachedItems);
            }

            var newsItems = await _newsFeedService.Get(null, filters);

            if (noFilters)
            {
                _memoryCache.Set(CacheKey, newsItems);
            }

            return Ok(newsItems);
        }

        [HttpPost]
        public async Task<IActionResult> Add(NewsFeedItem newsFeedItem)
        {
            await _newsFeedService.Add(newsFeedItem);
            _memoryCache.Remove(CacheKey);
            return Ok(newsFeedItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = (await _newsFeedService.Get(new[] { id }, null)).FirstOrDefault();
            if (item == null)
            {
                return NotFound();
            }
            await _newsFeedService.Delete(item);
            _memoryCache.Remove(CacheKey);
            return NoContent();
        }
    }
}
