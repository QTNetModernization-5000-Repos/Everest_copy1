using System;
using AWS.Horizon.Fuji;
using AWS.Horizon.Matterhorn;

namespace AWS.Horizon.Everest
{
    public class Everest
    {
        public static bool Check(string str)
        {
            var fuji = new FujiLibrary();
            var matterhorn = new MatterhornLibrary();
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
}