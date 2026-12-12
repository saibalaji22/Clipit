using System;
using Clipit.Data.Config;
using Microsoft.EntityFrameworkCore;

namespace Clipit.Data;


public class UrlsDBContext: DbContext
{
    public DbSet<Url> UrlS{get; set;}
    public UrlsDBContext(DbContextOptions<UrlsDBContext> options): base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration<Url>(new UrlConfig());
    }
}