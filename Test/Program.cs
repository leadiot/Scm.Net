using Com.Scm.Config;
using System.Text.RegularExpressions;

public class Program
{
    public static void Main(string[] args)
    {
        var config = new EnvConfig();
        config.Prepare(@"D:\data");

        config.SaveDataFile("test", "11.txt", "123123");
        Console.WriteLine("OK");
    }

    public static bool IsServerId(string serverId)
    {
        return serverId != null && Regex.IsMatch(serverId, @"[\da-fA-F]{32}");
    }
}
