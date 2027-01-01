using System;

namespace GuessNumber
{
    public static class Logger
    {
        private static StreamWriter sw;
        static Logger()
        {
            sw = new StreamWriter("latest.log");
            sw.WriteLine("[{0}]Info:日志文件创建", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sw.Flush();
        }

        public static void Info(string message)
        {
            sw.WriteLine("[{0}]Info:{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") ,message);
            sw.Flush();
        }

        public static void Error(string message)
        {
            sw.WriteLine("[{0}]Error:{1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), message);
            sw.Flush();
        }

        public static void Close() 
        {
            sw.Flush();
            sw.Close();
        }

    }
}
