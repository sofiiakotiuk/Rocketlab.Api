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
        string fullPath= "";
        if (dto.parentId.HasValue)
        {
            var parent = await db.nodes.FindAsync(dto.parentId);
            if (parent==null)
            {
                return Results.NotFound($"Parent node with id {dto.parentId} does not exist");
            }
            fullPath = $"{parent.Path}/{dto.Name}";
        }
        else
        {
            fullPath = $"/{dto.Name}";
        }

        var newNode = new Node 
        {
            Name = dto.Name, 
            ParentId = dto.parentId,
            Path = fullPath,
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
    var node = await db.nodes.FindAsync(nodeId);

    if (node == null) return TypedResults.NotFound($"Parent node with Id {nodeId} is not found");

    var prop = new Property 
    { 
        Value = dto.Value, 
        Key = dto.Key, 
        ParentNodeId = nodeId,
        Path = $"{node.Path}[{dto.Key}]"
    };

        await db.properties.AddAsync(prop);
        await db.SaveChangesAsync();

        var response = new PropertyResponce(prop.Id, prop.Key, prop.Value, prop.ParentNodeId);
        return TypedResults.Created($"/nodes/{prop.Id}", response);
    }


    public static async Task<IResult> GetByPath(string path, RocketlabContext db)
    {
    var searchPath = path.StartsWith('/') ? path : $"/{path}";

    var allRelatedNodes = await db.nodes
        .Include(n => n.properties)
        .Where(n => n.Path == searchPath || n.Path!.StartsWith(searchPath + "/"))
        .ToListAsync();

    var targetNode = allRelatedNodes.FirstOrDefault(n => n.Path == searchPath);

    if (targetNode != null)
    {
        return TypedResults.Ok(MapToDto(targetNode));
    }

    var property = await db.properties
        .FirstOrDefaultAsync(p => p.Path == searchPath);

    if (property != null)
    {
        return TypedResults.Ok(new PropertyResponce(
            property.Id, 
            property.Key, 
            property.Value, 
            property.ParentNodeId));
    }

    return TypedResults.NotFound($"Path '{searchPath}' not found");
    }



    private static NodeResponce MapToDto(Node node)
    {
        return new NodeResponce(
            Id: node.Id,
            Name: node.Name,
            Path: node.Path ?? "/" + node.Name,
            Properties: (node.properties ?? new List<Property>())
                .Select(p => new PropertyResponce(p.Id, p.Key, p.Value, p.ParentNodeId))
                .ToList(),
            Children: (node.Children ?? new List<Node>())
                .Select(child => MapToDto(child)) 
                .ToList()
        );
    }
}