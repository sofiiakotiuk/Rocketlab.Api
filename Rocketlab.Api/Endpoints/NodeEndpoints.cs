using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Rocketlab.Api.DTOs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Rocketlab.Api.Endpoints;

public static class NodeEndpoints
{
    public static void MapEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/nodes");

        group.MapPost("/", CreateNode);
        group.MapPost("/{nodeId:int}", AddProperty);
        group.MapGet("/{*path}", GetByPath);
    }


    public static async Task<IResult> CreateNode(
        CreateNodeDTO dto, 
        RocketlabContext db)
    {
        if (dto.parentId.HasValue)
        {
            var parentExists = await db.nodes.AnyAsync(n => n.Id == dto.parentId);
            if (!parentExists)
            {
                return Results.NotFound($"Parent node with id {dto.parentId} does not exist");
            }
        }

        var newNode = new Node 
        {
            Name = dto.Name, 
            ParentId = dto.parentId,
            properties = new List<Property>(),
            Children = new List<Node>()
        };

        await db.nodes.AddAsync(newNode);
        await db.SaveChangesAsync();

        return TypedResults.Created($"/nodes/{newNode.Id}", MapToDto(newNode));
    }

    public static async Task<IResult> AddProperty(
        int nodeId, 
        AddPropertyDTO dto, 
        RocketlabContext db)
    {
        var nodeExists = await db.nodes.AnyAsync(n => n.Id == nodeId);
        if (!nodeExists) 
        {
            return TypedResults.NotFound("Node for adding property is not found");
        }

        var prop = new Property 
        { 
            Value = dto.Value, 
            Key = dto.Key, 
            ParentNodeId = nodeId 
        };

        await db.properties.AddAsync(prop);
        await db.SaveChangesAsync();

        var response = new PropertyResponce(prop.Id, prop.Key, prop.Value, prop.ParentNodeId);
        return TypedResults.Created($"/nodes/{prop.Id}", response);
    }

    public static async Task<IResult> GetByPath(
        string path, 
        RocketlabContext db)
    {
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries); 
        Node? current = null;

        foreach (var part in parts)
        {
            int? currentId = current?.Id;
            current = await db.nodes
                .Include(n => n.properties)
                .Include(n => n.Children)
                .FirstOrDefaultAsync(n => n.Name == part && n.ParentId == currentId);

            if (current == null) return TypedResults.NotFound("Path not found");
        }

        if (current == null) return TypedResults.NotFound("Path is empty");

        await LoadChildrenRecursive(current, db);
        
        return TypedResults.Ok(MapToDto(current));
    }


    private static async Task LoadChildrenRecursive(Node node, RocketlabContext db)
    {
        await db.Entry(node).Collection(n => n.Children).LoadAsync();
        await db.Entry(node).Collection(n => n.properties).LoadAsync();

        foreach (var child in node.Children)
        {
            await LoadChildrenRecursive(child, db);
        }
    }

    private static NodeResponce MapToDto(Node node)
    {
        return new NodeResponce(
            Id: node.Id,
            Name: node.Name,
            Properties: (node.properties ?? new List<Property>())
                .Select(p => new PropertyResponce(p.Id, p.Key, p.Value, p.ParentNodeId))
                .ToList(),
            Children: (node.Children ?? new List<Node>())
                .Select(child => MapToDto(child)) 
                .ToList()
        );
    }
}