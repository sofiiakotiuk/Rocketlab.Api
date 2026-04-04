using System.ComponentModel.DataAnnotations;

public class Property
{
    public int Id { get; set; }
    public decimal Value { get; set; }
    public required string Key { get; set; }
    public int ParentNodeId{get;set;}
    public Node? ParentNode{get;set;}
    public string? Path {get;set;}

}