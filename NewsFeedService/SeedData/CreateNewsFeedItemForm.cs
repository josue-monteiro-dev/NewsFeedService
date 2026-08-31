using Newtonsoft.Json;

namespace NewsFeedService.WebAPI.SeedData
{
    public class CreateNewsFeedItemForm
    {
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;

        [JsonProperty("authorName")]
        public string AuthorName { get; set; } = string.Empty;

        [JsonProperty("body")]
        public string Body { get; set; } = string.Empty;

        [JsonProperty("dateCreated")]
        public DateTime DateCreated { get; set; }

        [JsonProperty("allowComments")]
        public bool AllowComments { get; set; }
    }
}
