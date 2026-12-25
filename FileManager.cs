using System.Text;

namespace Deprecate;

public static class FileManager
{
    public static void Initialize()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, ".deprecatedList");
        if (!File.Exists(filePath)) File.WriteAllText(filePath, string.Empty);
    }
    public static void DeprecateProject(string path)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, ".deprecatedList");
        if (!Path.Exists(path))
        {
            Console.WriteLine("Specified path does not exist.");
            return;
        }
        File.AppendAllText(filePath, $"{path.Trim()}\n");
    }

    public static void UndeprecateProject(string path)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, ".deprecatedList");
        if (!Path.Exists(path))
        {
            Console.WriteLine("Specified path does not exist.");
            return;
        }
        var fileData = File.ReadAllText(filePath, Encoding.UTF8);
        var cleaned = fileData.Replace(path, string.Empty);
        File.WriteAllText(filePath, cleaned);
    }

    public static void ListDeprecatedProjects()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, ".deprecatedList");
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Your projects are not yet deprecated.");
            return;
        }

        var projectsList = File.ReadAllText(filePath, Encoding.UTF8).Split("\n");
        var count = 0;

        foreach (var project in projectsList)
        {
            var trimmed = project.Trim();
            if (trimmed == string.Empty) continue;

            Console.WriteLine($"Found deprecated project: {trimmed}");
            count++;
        }

        Console.WriteLine(count > 0
            ? $"Total deprecated projects: {count}."
            : "Your projects are not yet deprecated.");
    }

    public static void FindDeprecatedProject(string path)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, ".deprecatedList");
        if (!Path.Exists(path))
        {
            Console.WriteLine("Specified path does not exist.");
            return;
        }

        var projectsList = File.ReadAllText(filePath, Encoding.UTF8).Split("\n");
        
        foreach (var project in projectsList)
        {
            var trimmed = project.Trim();
            if (trimmed == string.Empty) continue;

            if (trimmed == path)
            {
                Console.WriteLine("Your project is deprecated.");
                return;
            };
        }
        Console.WriteLine("Your project is not deprecated.");
    }
}