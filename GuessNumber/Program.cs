using System;

namespace GuessNumber
{
    class Program
    {
        //程序主方法
        static void Main()
        {
            Logger.Info("程序开始");
            GN program = new();
            //游戏主循环
            while (program.InGame)
            {
                program.Initialize();
                program.GameProcess();
            }
            Logger.Close();
        }
    }
}
