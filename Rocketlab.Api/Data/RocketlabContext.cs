using Microsoft.EntityFrameworkCore;

public class RocketlabContext : DbContext
{
    public RocketlabContext (DbContextOptions options) : base(options)
    {        
    }

    public DbSet<Node> nodes {get;set;}
    public DbSet<Property> properties {get;set;}

    protected override void OnModelCreating(ModelBuilder model)
    {
       model.Entity<Node>().HasMany(p=> p.Children).WithOne(p=>p.ParentNode).HasForeignKey(p=> p.ParentId);
       model.Entity<Property>().HasOne(n=>n.ParentNode).WithMany(p=>p.properties).HasForeignKey(p=>p.ParentNodeId);
       
    }
}