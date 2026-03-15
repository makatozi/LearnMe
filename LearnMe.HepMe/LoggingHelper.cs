using LearnMe.DefineMe.Execution_Trace;
using System;
using System.IO;

namespace LearnMe.HepMe
{
    public class LoggingHelper
    {
        static string filePath = "d:\\temp\\mylog.txt";

        /*
        PSEUDOCODE / PLAN:
        1. Determine the directory portion of `filePath` using `Path.GetDirectoryName`.
        2. If the directory string is not null/empty and the directory does not exist:
            - Call `Directory.CreateDirectory(directory)` to create it.
        3. Open a StreamWriter in append mode (`new StreamWriter(filePath, true)`).
           - This will create the file if it does not exist.
        4. Write a log line containing:
           - A newline (to separate entries),
           - A timestamp formatted as "yyyy/MM/dd H:mm:ss",
           - A separator and the provided message.
        5. Wrap IO in a try/catch and swallow exceptions to avoid throwing from a logger.
        6. Dispose the StreamWriter via `using`.
        */

        public static void LogMessage(string p_message)
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var outputFile = new StreamWriter(filePath, true))
                {
                    // Write an empty line then the timestamped message
                    outputFile.WriteLine();
                    outputFile.WriteLine(string.Format("{0} :: {1}", DateTime.Now.ToString("yyyy/MM/dd H:mm:ss"), p_message));
                }
            }
            catch
            {
                // Swallow exceptions to prevent logging failures from affecting application flow.
            }
        }
    }
}
