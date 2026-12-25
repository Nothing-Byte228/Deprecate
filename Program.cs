namespace Deprecate;

public static class Program
{
    private static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine($"Usage: {AppDomain.CurrentDomain.FriendlyName} <add|remove|list|find> [path]");
            return;
        }

        var command = args[0].ToLowerInvariant();

        switch (command)
        {
            case "add":
                if (args.Length < 2)
                {
                    Console.WriteLine("Specify a project path: Deprecate add <path>");
                    return;
                }
                FileManager.DeprecateProject(args[1]);
                break;

            case "remove":
                if (args.Length < 2)
                {
                    Console.WriteLine("Specify a project path: Deprecate remove <path>");
                    return;
                }
                FileManager.UndeprecateProject(args[1]);
                break;

            case "list":
                FileManager.ListDeprecatedProjects();
                break;
            
            case "find":
                if (args.Length < 2)
                {
                    Console.WriteLine("Specify a project path: Deprecate find <path>");
                    return;
                }
                FileManager.FindDeprecatedProject(args[1]);
                break;

            default:
                Console.WriteLine($"Unknown command: {args[0]}");
                break;
        }
    }
}