using System;
using AWS.Horizon.Fuji;
using AWS.Horizon.Matterhorn;
class Everest{

    public static bool Check(string str)
    {
        AWS.Horizon.Fuji.FujiLibrary fuji = new AWS.Horizon.Fuji.FujiLibrary();
        AWS.Horizon.Matterhorn.MatterhornLibrary matterhorn = new AWS.Horizon.Matterhorn.MatterhornLibrary();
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