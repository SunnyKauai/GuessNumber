using System;

namespace GuessNumber
{
    public class GN
    {
        //声明字段并初始化部分实例字段 实例化Ramdom类用于抽取随机数
        int target;
        int score = 0;
        int highScore = int.MaxValue;
        int min = 1;
        int max = 100;
        public bool InGame = true;
        bool isWin = false;
        bool first = true;
        Random random = new();

        public GN()
        {
            Logger.Info("创建GN对象");
        }

        //游戏数据初始化
        public void Initialize()
        {
            Logger.Info("初始化游戏数据");
            min = 1;
            max = 100; 
            score = 0;
            isWin = false;
            target = random.Next(min, max + 1);
            Logger.Info($"目标被设置为{target}");
        }
        //游戏进程
        public void GameProcess()
        {

            Logger.Info("进入游戏进程");

            if (first)
            {
                //开场白
                Console.WriteLine("欢迎来到猜数游戏，该游戏需要你猜出程序随机生成的一个在{0}~{1}区间内的整数", min, max);
                Console.WriteLine("该游戏具有记分功能，会记录你本次挑战的次数以及历次挑战的最低次数");
                Console.WriteLine("该游戏还具有动态范围，使你能够更简单地进行游戏\n");
                first = false;
            }
            string? input;
            bool success;

            Console.WriteLine("接下来游戏开始，请输入{0}~{1}之间的整数：", min, max);

            while (!isWin)
            {
                input = Console.ReadLine();
                success = CheckInput(input, out int guess);
                if (success)
                {
                    Logger.Info($"用户输入{guess}");
                    isWin = CompareNumber(guess);
                }
                if (isWin) 
                {
                    Logger.Info("用户胜利");
                    GameQuit(); 
                }
            }
        }
        //检查游戏进程中用户输入是否合法
        private bool CheckInput(string? input, out int output)
        {

            bool success = int.TryParse(input, out output);
            if (!success || output < min || output > max)
            {
                Logger.Error("用户无效输入");
                Console.WriteLine("无效输入，请输入{0}~{1}之间的整数：", min, max);
                return false;
            }
            else
            {
                return true;
            }
        }
        //检查游戏进程中用户输入是否猜对
        private bool CompareNumber(int input)
        {
            if (input < target)
            {
                score++;
                min = input + 1;
                Console.WriteLine("猜小了，当前次数{0}，请输入{1}~{2}之间的整数：", score, min, max);
                return false;
            }
            else if (input > target)
            {
                score++;
                max = input - 1;
                Console.WriteLine("猜大了，当前次数{0}，请输入{1}~{2}之间的整数：", score, min, max);
                return false;
            }
            else
            {
                score++;
                if (score < highScore) { highScore = score; }
                Console.WriteLine("恭喜你，猜对了！您的本轮猜测次数为：{0} 您的历史最佳次数为：{1} ", score, highScore);
                return true;
            }
        }
        //退出进程
        private void GameQuit()
        {
            Logger.Info("进入退出进程");
            string? input;
            bool quit = false;
            bool success = false;

            while (!success)
            {
                Console.WriteLine("是否继续游戏(y/n)：");
                input = Console.ReadLine();
                success = CheckInputQuit(input, out quit);
            }
            if (quit) { InGame = false; }
        }
        //检查退出进程中用户输入
        private bool CheckInputQuit(string? input, out bool exit)
        {
            if (input == "y" || input == "Y")
            {
                Logger.Info("用户继续游戏");
                exit = false;
                return true;
            }
            else if (input == "n" || input == "N")
            {
                Logger.Info("用户退出游戏");
                exit = true;
                return true;
            }
            else
            {
                Logger.Error("用户无效输入");
                Console.Write("输入无效，请再输入一次，");
                exit = false;
                return false;
            }
        }
    }
}

