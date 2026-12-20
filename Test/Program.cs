using Com.Scm.Utils;
using System.Text.RegularExpressions;

public class Program
{
    public static void Main(string[] args)
    {
        var bytes = Guid.NewGuid().ToByteArray();
        var t = TextUtils.ToHexString(bytes);
        Console.WriteLine(t);
        var b = IsServerId(t);
        Console.WriteLine(b);
    }

    public static bool IsServerId(string serverId)
    {
        return serverId != null && Regex.IsMatch(serverId, @"[\da-fA-F]{32}");
    }
}
