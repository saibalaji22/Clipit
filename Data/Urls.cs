using System;

namespace Clipit.Data;

public class Url
{
    public int Id{get; set;}
    public string ShortCode{get; set;} = string.Empty;
    public string FullUrl{get; set;} = string.Empty;
    public int ClickCount{get; set;}
    public DateTime CreatedAt{get; set;} = DateTime.UtcNow;
    
}
