using System;

namespace AB.FileCopier.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Type testclass = typeof(ABFileCopierTest);
            NUnit.ConsoleRunner.Runner.Main(new string[] {
                testclass.Assembly.Location, "/basepath="+"../../../" + testclass.Assembly.ManifestModule.Name.Substring(0, testclass.Assembly.ManifestModule.Name.Length - 4) + "/bin/Debug"
            });
            Console.ReadKey();
        }
    }
}
