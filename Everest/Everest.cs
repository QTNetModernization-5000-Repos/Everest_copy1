using System;
using AWS.Horizon;

class Everest
{
    public static bool Check(string str)
    {
        var fuji = new Fuji.FujiLibrary();
        var matterhorn = new Matterhorn.MatterhornLibrary();
        return fuji.Check(str) || matterhorn.Check(str) || str == "everest";
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}