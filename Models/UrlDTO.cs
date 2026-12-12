using System;
using System.ComponentModel.DataAnnotations;


namespace Clipit.Models
{
    public class UrlDTO
    {
        public int Id{get; set;}
        [Required]
        public string? ShortCode {get; set;}
        [Required]
        public string? FullUrl{get; set;}
        public DateTime CreatedAt{get; set;} = DateTime.UtcNow;
        public int ClickCount{get; set;}
    }

    //the request user will send to add new url entry
    public class CreateUrlDTO
    {
        [Required]
        public string? Url{get; set;}
    }
}