
using System.ComponentModel.DataAnnotations;

public class Node
{
    public int Id { get; set; }
    public required string Name { get; set; } //??

    public List<Node>Children{get;set;} = new ();
    public List<Property> properties {get;set;} = new();

    public int? ParentId { get; set; }
    public Node? ParentNode {get;set;}

    public string? Path {get;set;}
}