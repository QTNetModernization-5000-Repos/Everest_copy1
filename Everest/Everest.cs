using System;
using Fuji;
using AWS.Horizon.Matterhorn;

class Everest
{
    public static bool Check(string str)
    {
        FujiLibrary fuji = new FujiLibrary();
        AWS.Horizon.Matterhorn.Matterhorn matterhorn = new AWS.Horizon.Matterhorn.Matterhorn();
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