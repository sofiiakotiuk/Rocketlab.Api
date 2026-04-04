using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Rocketlab.Api.DTOs;
using Rocketlab.Api.Endpoints;

namespace RocketlabTest;

public class UnitTest1
{

        private RocketlabContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<RocketlabContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new RocketlabContext(options);
    }

// CreateNode tests
    [Fact]
    public async Task CreateNode_ShouldCreate_WhenParentExists()
    {
        var db = GetDbContext();
        var parent = new Node {Name="root", ParentId=null};
        await db.nodes.AddAsync(parent);
        await db.SaveChangesAsync();

        var dto = new CreateNodeDTO("child", parent.Id);
        var result = await NodeEndpoints.CreateNode(dto, db);
        Assert.IsType<Created<NodeResponce>>(result);
        Assert.Equal(2, db.nodes.Count());
        
    }

    [Fact]
    public async Task CreateNode_ShouldReturn404_WhenParentNotFound()
    {
        var db = GetDbContext();
        var dto = new CreateNodeDTO ("child", 999);
        var result = await NodeEndpoints.CreateNode(dto, db);

        Assert.IsType<NotFound<string>>(result);   
    
    }


    [Fact]
    public async Task CreateNode_ShouldAllowParent_ParentIsNull()
    {
        var db = GetDbContext();
        var dto = new CreateNodeDTO ("root", null);
        var result = await NodeEndpoints.CreateNode(dto, db);

        Assert.IsType<Created<NodeResponce>>(result);
        Assert.Equal(1, db.nodes.Count());

    }
//Create property test
    [Fact]
    public async Task AddProperty_ShouldAdd_WhenNodeExists()
    {
        var db =GetDbContext();
        var parent = new Node {Name = "root", ParentId = null};
        await db.nodes.AddAsync (parent);
        await db.SaveChangesAsync();

        var dto = new AddPropertyDTO (100, "thrust");
        var result = await NodeEndpoints.AddProperty(parent.Id, dto, db);

        var prop = await db.properties.FirstAsync();
        
        Assert.Equal(parent.Id, prop.ParentNodeId);
        Assert.Equal("thrust", prop.Key);
        Assert.Equal(1,db.properties.Count());
    }
    [Fact]
    public async Task AddProperty_ShouldReturn404_WhenNodeNotFound()
    {
        var db = GetDbContext();
        var dto = new AddPropertyDTO(100, "thrust");

        var result = await NodeEndpoints.AddProperty(999, dto, db);
        
        Assert.IsType<NotFound<string>>(result);
    }

    //getByPath tests

    [Fact]
    public async Task GetSubtreeByPath_ShouldReturnTree()
    {
        var db = GetDbContext();
        var root = new Node {Name = "root", ParentId = null};
        var child = new Node {Name = "engine", ParentNode = root};
        root.Children.Add(child);

        DataExtensions.BuildPath(root);

        await db.nodes.AddRangeAsync(root, child);
        await db.SaveChangesAsync();

        var result = await NodeEndpoints.GetByPath("/root", db);
        var okResult = Assert.IsType<Ok<NodeResponce>>(result);
        
        Assert.Single(okResult.Value!.Children); 
        Assert.Equal("engine", okResult.Value.Children[0].Name);   
         }

    [Fact]
    public async Task GetSubtreeByPath_ShouldReturn404_WhenInvalidPath()
    {
        var db = GetDbContext();

        var result = await NodeEndpoints.GetByPath("invalid/path", db);

        Assert.IsType<NotFound<string>>(result);
    }
    }
