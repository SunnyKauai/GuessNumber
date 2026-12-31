using System;

namespace GuessNumber
{
    class Program
    {
        //程序主方法
        static void Main()
        {
            GN program = new();
            //游戏主循环
            while (program.InGame)
            {
                program.Initialize();
                program.GameProcess();
            }
        }
    }
}
