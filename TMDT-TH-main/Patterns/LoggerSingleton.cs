using System;

namespace webbandoan.Patterns
{
    public sealed class LoggerSingleton
    {
        private static LoggerSingleton? _instance = null;
        private static readonly object _lock = new object();

        
        private LoggerSingleton() { }

       
        public static LoggerSingleton Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new LoggerSingleton();
                    }
                    return _instance;
                }
            }
        }

        // 3. Hàm chức năng: Ghi log lịch sử hệ thống
        public void Log(string message)
        {
            string logMsg = $"[{DateTime.Now:dd/MM HH:mm:ss}] ➔ {message}";
            Console.WriteLine(logMsg);
            // Có thể mở rộng ghi vào file .txt tại đây
        }
    }
}