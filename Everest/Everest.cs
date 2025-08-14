using System;
using System.Reflection;
class Everest{

    public static bool Check(string str)
    {
        dynamic fuji = Assembly.Load("AWS.Horizon.Fuji").CreateInstance("AWS.Horizon.Fuji.FujiLibrary");
        dynamic matterhorn = Assembly.Load("AWS.Horizon.Matterhorn").CreateInstance("AWS.Horizon.Matterhorn.MatterhornLibrary");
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