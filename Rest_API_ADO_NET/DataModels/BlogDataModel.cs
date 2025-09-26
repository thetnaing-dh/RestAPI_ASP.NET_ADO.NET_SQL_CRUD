namespace Rest_API_ADO_NET.Models
{
    public class BlogDataModel
    {
        public int BlogId { get; set; }

        public string BlogTitle { get; set; } = string.Empty;

        public string BlogAuthor { get; set; } = string.Empty;

        public string BlogContent { get; set; } = string.Empty;

        public bool DeleteFlag { get; set; }

    }
}
