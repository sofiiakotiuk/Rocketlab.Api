using System.ComponentModel.DataAnnotations;

namespace Rocketlab.Api.DTOs;

public record CreateNodeDTO(
    [Required][StringLength(100)]string Name, 
    [Required]int? parentId
    );

public record AddPropertyDTO(
    [Required]decimal Value,
    [Required][StringLength(100)]string Key
        );

public record NodeResponce (
    int Id,
    string Name,
    string Path, 
    List<NodeResponce>Children,
    List<PropertyResponce>Properties
);

public record PropertyResponce (
    int Id, 
    string Key,
    decimal Value, 
    int parentId
);