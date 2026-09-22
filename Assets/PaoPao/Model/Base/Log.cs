using System;
using System.IO;
using UnityEngine;

namespace PaoPao
{
    public static class Log
    {
        public static bool logDebug = true;

        private static string logDirectory = "Logs";
        private static StreamWriter infoWriter;
        private static StreamWriter errorWriter;
        private static int currentHour = -1;

        private static void EnsureCurrentHourWriter()
        {
            int hour = DateTime.Now.Hour;
            if (hour == currentHour && infoWriter != null) return;

            CloseCurrentWriters();

            string timestamp = DateTime.Now.ToString("yyyyMMddHH");
            string directory = Path.Combine(Environment.CurrentDirectory, logDirectory);
            Directory.CreateDirectory(directory);

            string infoPath = Path.Combine(directory, $"{Application.identifier}.{timestamp}.Info.log");
            string errorPath = Path.Combine(directory, $"{Application.identifier}.{timestamp}.Error.log");

            infoWriter = new StreamWriter(infoPath, true);
            errorWriter = new StreamWriter(errorPath, true);
            currentHour = hour;
        }

        private static void CloseCurrentWriters()
        {
            if (infoWriter != null)
            {
                infoWriter.Flush();
                infoWriter.Close();
                infoWriter = null;
            }
            if (errorWriter != null)
            {
                errorWriter.Flush();
                errorWriter.Close();
                errorWriter = null;
            }
        }

        public static void RedirectToFile()
        {
            Application.logMessageReceived += HandleLog;
        }

        private static void HandleLog(string logString, string stackTrace, LogType type)
        {
            try
            {
                EnsureCurrentHourWriter();
                switch (type)
                {
                    case LogType.Error:
                    case LogType.Exception:
                        errorWriter.WriteLine(logString);
                        errorWriter.WriteLine(stackTrace);
                        errorWriter.Flush();
                        break;
                    default:
                        infoWriter.WriteLine(logString);
                        infoWriter.Flush();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write log: {ex.Message}");
            }
        }

        public static void Cleanup()
        {
            Application.logMessageReceived -= HandleLog;
            CloseCurrentWriters();
        }
        static DateTime GetCurrentTime()
        {
            return System.DateTime.Now;
        }

        private static string Output(object message)
        {
            if (message == null) return "null";
            return message.GetType() == typeof(string) ? (string)message : Dumper.DumpAsString(message);
        }
        public static void Debug(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message));
        }
        public static void Debug(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message) + " " + Output(message2));
        }
        public static void Debug(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3));
        }
        public static void Debug(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4));
        }
        public static void Debug(object message, object message2, object message3, object message4, object message5)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + " " + Output(message5));
        }
        public static void Debug(object message, object message2, object message3, object message4, object message5, object message6)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + " " + Output(message5) + " " + Output(message6));
        }
        public static void Debug(object message, object message2, object message3, object message4, object message5, object message6, object message7)
        {
            if (logDebug)
                UnityEngine.Debug.Log(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + " " + Output(message5) + " " + Output(message6) + " " + Output(message7));
        }

        public static void Info(object message)
        {
            UnityEngine.Debug.LogWarning(GetCurrentTime() + " " + Output(message));
        }
        public static void Info(object message, object message2)
        {
            UnityEngine.Debug.LogWarning(GetCurrentTime() + " " + Output(message) + " " + Output(message2));
        }
        public static void Info(object message, object message2, object message3)
        {
            UnityEngine.Debug.LogWarning(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3));
        }
        public static void Info(object message, object message2, object message3, object message4)
        {
            UnityEngine.Debug.LogWarning(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4));
        }
        public static void Error(object message)
        {
            UnityEngine.Debug.LogError(GetCurrentTime() + " " + Output(message));
        }
        public static void Error(object message, object message2)
        {
            UnityEngine.Debug.LogError(GetCurrentTime() + " " + Output(message) + " " + Output(message2));
        }
        public static void Error(object message, object message2, object message3)
        {
            UnityEngine.Debug.LogError(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3));
        }
        public static void Error(object message, object message2, object message3, object message4)
        {
            UnityEngine.Debug.LogError(GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4));
        }
        /// <summary>
        /// Blue
        /// </summary>
        /// <param name="message"></param>
        public static void Blue(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Blue>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Blue(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Blue>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Blue(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Blue>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Blue(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Blue>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }
        /// <summary>
        /// Red
        /// </summary>
        /// <param name="message"></param>
        public static void Red(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Red>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Red(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Red>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Red(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Red>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Red(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Red>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message3) + "</color>");
        }

        /// <summary>
        /// Magenta
        /// </summary>
        /// <param name="message"></param>
        public static void Magenta(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Magenta>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Magenta(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Magenta>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Magenta(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Magenta>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Magenta(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Magenta>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }

        /// <summary>
        /// Orange
        /// </summary>
        /// <param name="message"></param>
        public static void Orange(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Orange>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Orange(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Orange>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Orange(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Orange>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Orange(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Orange>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }

        /// <summary>
        /// Yellow
        /// </summary>
        /// <param name="message"></param>
        public static void Yellow(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Yellow>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Yellow(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Yellow>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Yellow(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Yellow>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Yellow(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Yellow>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }

        /// <summary>
        /// Green
        /// </summary>
        /// <param name="message"></param>
        public static void Green(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Green>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Green(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Green>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Green(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Green>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Green(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Green>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }

        /// <summary>
        /// Pink
        /// </summary>
        /// <param name="message"></param>
        public static void Pink(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Pink>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Pink(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Pink>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Pink(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Pink>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }

        public static void Pink(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Pink>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }

        /// <summary>
        /// Cyan
        /// </summary>
        /// <param name="message"></param>
        public static void Cyan(object message)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Cyan>" + GetCurrentTime() + " " + Output(message) + "</color>");
        }
        public static void Cyan(object message, object message2)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Cyan>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + "</color>");
        }
        public static void Cyan(object message, object message2, object message3)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Cyan>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + "</color>");
        }
        public static void Cyan(object message, object message2, object message3, object message4)
        {
            if (logDebug)
                UnityEngine.Debug.Log("<color=Cyan>" + GetCurrentTime() + " " + Output(message) + " " + Output(message2) + " " + Output(message3) + " " + Output(message4) + "</color>");
        }
    }
}