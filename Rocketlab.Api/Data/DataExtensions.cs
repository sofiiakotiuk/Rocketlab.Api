
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;

public static class DataExtensions
{
    public async static Task SeedData(this WebApplication app)
    {
       using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RocketlabContext>();
        if (await context.nodes.AnyAsync()) return;

        Node rocket = new Node{Name="rocket", ParentNode=null};
        rocket.properties.Add (new Property {Value = 18.000m, Key = "Height"});
        rocket.properties.Add (new Property {Value = 12000.000m, Key = "Mass"});

        Node stage1 = new Node {Name="stage1", ParentNode = rocket};
        Node stage2 = new Node {Name="stage2", ParentNode = rocket};

        rocket.Children.AddRange(stage1, stage2);

       var enginesData = new  (string Name, decimal Thrust, decimal ISP)[]
        {
          ("engine1", 9.493m, 12.156m),
          ("engine2", 9.413m, 11.632m),
          ("engine3", 9.899m, 12.551m),
          ("engine1", 1.622m, 15.110m)
        };
        
        int S1Engines = 3;

        for (int i =0; i<enginesData.Length; i++)
        {
            Node parentStage = i<S1Engines ? stage1 : stage2;

            var engine = new Node
            {
                Name = enginesData[i].Name,
                ParentNode = parentStage,
                properties = new List<Property>
                {
                    new Property {Value = enginesData[i].Thrust, Key = "Thrust"},
                    new Property {Value = enginesData[i].ISP, Key = "ISP"}
                }
            };
            parentStage.Children.Add(engine);
        }

    BuildPath (rocket);

    await context.nodes.AddAsync(rocket);
    await context.SaveChangesAsync();

   /*    var allNodes = await context.nodes
        .Include(n => n.Children)
        .Include(n => n.properties)
        .ToListAsync();

    foreach (var node in allNodes)
    {
        Console.WriteLine($"Node: {node.Name}, Properties: {node.properties.Count}, Children: {node.Children.Count}, Path: {node.Path}");
    }*/
    }

    public static void BuildPath(Node root)
    {
        var stack = new Stack<(Node node, Node? parent)>();
        stack.Push((root, null));

        while (stack.Count > 0)
        {
            
            var (current, parent) = stack.Pop();
            current.Path = parent==null? $"/{current.Name}" : $"{parent.Path}/{current.Name}";

            if (current.Children != null)
            {
                for (int i = current.Children.Count-1; i>=0; i--)
                {
                 stack.Push((current.Children[i], current));   
                }
            }

                if (current.properties != null)
            {
                foreach (var prop in current.properties)
                {
                    prop.Path = $"{current.Path}[{prop.Key}]"; 
                }
            }
        }
    }
}