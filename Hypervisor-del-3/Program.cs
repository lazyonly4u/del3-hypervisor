using System.Runtime.InteropServices;

string homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    Console.WriteLine("Din OS: Windows.");
    Console.WriteLine($"Din home directory er: {homeDir}");
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
{
    Console.WriteLine("Din OS: Linux.");
    Console.WriteLine($"Din home directory er: {homeDir}");
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
{
    Console.WriteLine("Din OS: MacOS.");
    Console.WriteLine($"Din home directory er: {homeDir}");
}
