namespace LoveClock.Communication.Responses
{
    public class ResponseDedicationJson
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DedicatedName { get; set; } = string.Empty;
        public string LoveText { get; set; } = string.Empty;
        public DateTime DatingTime { get; set; }
        public string VideoLink { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}
