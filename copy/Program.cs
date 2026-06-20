using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FaydaRegistrationLab
{
    public record Resident(string FIN, string FullName, string City);

    class Program
    {
        static async Task Main()
        {
            // --- Configuration & Initialization ---
            string logPath = "daily_activity.txt";
            string csvPath = "residents_queue.csv";
            string jsonPath = "system_config.json";
            string secureBin = "biometric_data.dat";

            Console.Title = "FAYDA NATIONAL ID SYSTEM v2025";
            Console.Clear();

            // Engaging Boot Sequence
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(">> INITIALIZING FAYDA TERMINAL...");
            await Task.Delay(1000);
            Console.WriteLine(">> CONNECTING TO NIDP CENTRAL DATABASE... OK");
            await Task.Delay(500);
            Console.ResetColor();

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n" + new string('=', 50));
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("   MAIN MENU - ENROLLMENT STATION AA-01");
                Console.ResetColor();
                Console.WriteLine(new string('=', 50));
                Console.WriteLine("1. [Log]      Audit Station Activity (Static)");
                Console.WriteLine("2. [Register] Batch Process Names (Line-by-Line)");
                Console.WriteLine("3. [Sync]     Cloud Server Synchronize (Async)");
                Console.WriteLine("4. [Queue]    Manage Resident Registry (CSV)");
                Console.WriteLine("5. [Config]   Update Station Metadata (JSON)");
                Console.WriteLine("6. [Registry] High-Speed Stream Processing");
                Console.WriteLine("7. [Secure]   Biometric Byte Manipulation (Seek)");
                Console.WriteLine("8. [Admin]    Cleanup & Shred Records (Lifecycle)");
                Console.WriteLine("9. [Exit]     Logout System");
                Console.Write("\nSelect Officer Action [1-9]: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": // STATIC METHODS
                            File.AppendAllText(logPath, $"[{DateTime.Now}] Officer Action: Audit\n");
                            Console.WriteLine("Log Updated. Current Activity:");
                            Console.WriteLine(File.ReadAllText(logPath));
                            break;

                        case "2": // LINE BY LINE
                            string[] batch = { "Mulu Kahsay", "Dawit Isaak", "Hanna Belay" };
                            File.WriteAllLines("temp_batch.txt", batch);
                            foreach (var name in File.ReadLines("temp_batch.txt"))
                                Console.WriteLine($">> Processing Enrollment: {name}...");
                            break;

                        case "3": // ASYNCHRONOUS
                            Console.WriteLine("Sending encrypted packets to National Server...");
                            await File.WriteAllTextAsync(logPath, "SYNC_COMPLETE_" + DateTime.Now);
                            string status = await File.ReadAllTextAsync(logPath);
                            Console.WriteLine($"[Cloud Update]: {status}");
                            break;

                        case "4": // CSV OPERATIONS
                            File.WriteAllLines(csvPath, new[] { "FIN,Name,City", "123,Abebe,Addis", "456,Sara,Dire" });
                            var csvRows = File.ReadLines(csvPath).Skip(1).Select(line => line.Split(','));
                            Console.WriteLine("--- CURRENT QUEUE ---");
                            foreach (var row in csvRows) Console.WriteLine($"ID: {row[0]} | Resident: {row[1]}");
                            break;

                        case "5": // JSON OPERATIONS
                            var config = new { Station = "Bole-01", Version = "2.5.0", Encryption = "AES256" };
                            File.WriteAllText(jsonPath, JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
                            Console.WriteLine("Configuration saved to JSON. Reloading...");
                            var decoded = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(jsonPath));
                            Console.WriteLine($"Confirmed Station: {decoded.GetProperty("Station")}");
                            break;

                        case "6": // STREAMREADER / WRITER
                            using (var sw = new StreamWriter(logPath, true)) sw.WriteLine("Stream Entry: " + DateTime.Now);
                            using (var sr = new StreamReader(logPath))
                                Console.WriteLine($"Last Streamed Entry: {sr.ReadLine()}");
                            break;

                        case "7": // FILESTREAM (Manual Byte Control)
                            using (FileStream fs = new FileStream(secureBin, FileMode.OpenOrCreate))
                            {
                                byte[] rawData = Encoding.UTF8.GetBytes("BIOMETRIC_HASH_SECURE");
                                fs.Write(rawData, 0, rawData.Length);
                                fs.Seek(10, SeekOrigin.Begin); // Jump to index 10
                                Console.WriteLine($"Pointer moved to Byte {fs.Position}. Ready for binary injection.");
                            }
                            break;

                        case "8": // LIFECYCLE
                            if (File.Exists(csvPath))
                            {
                                File.Copy(csvPath, "backup.csv", true);
                                File.Move("backup.csv", "vault.csv", true);
                                File.Delete("vault.csv");
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("SENSITIVE DATA SHREDDED SUCCESSFULLY.");
                                Console.ResetColor();
                            }
                            break;

                        case "9": // EXIT
                            isRunning = false;
                            Console.WriteLine("Logging out... Goodbye Officer.");
                            break;

                        default:
                            Console.WriteLine("Invalid Command.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SYSTEM ERROR]: {ex.Message}");
                }

                if (isRunning)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nPress ENTER to return to menu...");
                    Console.ResetColor();
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }
    }
}