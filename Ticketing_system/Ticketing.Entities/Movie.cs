using System;

namespace Ticketing.Entities
{
    /// <summary>A movie in the cinema catalog.</summary>
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int? DurationMinutes { get; set; }
        public decimal? Rating { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string Synopsis { get; set; }
        public string PosterPath { get; set; }
        public string Status { get; set; }        // "NowPlaying" | "ComingSoon"
        public bool IsVisible { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
