using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CA2_College_Lecture_Management_System.Models;
using CA2_College_Lecture_Management_System.Services;

// ===== LectureSubject.cs =====
namespace CA2_College_Lecture_Management_System.Models
{
    // Base class: common data and behaviour for every lecture subject.
    public class LectureSubject
    {
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public string LecturerName { get; set; }
        public int LectureHours { get; set; }

        // One shared count for the class, not a separate count per object.
        public static int SubjectCount { get; private set; }

        public LectureSubject(string subjectCode, string subjectName,
            string lecturerName, int lectureHours)
        {
            SubjectCode = subjectCode;
            SubjectName = subjectName;
            LecturerName = lecturerName;
            LectureHours = lectureHours;
            SubjectCount++;
        }

        public static void SetSubjectCount(int count)
        {
            SubjectCount = count;
        }

        public virtual string GetSubjectType()
        {
            return "General";
        }

        public virtual string GetDescription()
        {
            return $"{SubjectCode} - {SubjectName}";
        }
    }
}

// ===== ProgrammingLecture.cs =====
namespace CA2_College_Lecture_Management_System.Models
{
    public class ProgrammingLecture : LectureSubject
    {
        public ProgrammingLecture(string subjectCode, string subjectName,
            string lecturerName, int lectureHours)
            : base(subjectCode, subjectName, lecturerName, lectureHours)
        {
        }

        public override string GetSubjectType() => "Programming";

        public override string GetDescription()
        {
            return $"{base.GetDescription()} | Focus: software development and programming.";
        }
    }
}

// ===== DatabaseLecture.cs =====
namespace CA2_College_Lecture_Management_System.Models
{
    public class DatabaseLecture : LectureSubject
    {
        public DatabaseLecture(string subjectCode, string subjectName,
            string lecturerName, int lectureHours)
            : base(subjectCode, subjectName, lecturerName, lectureHours)
        {
        }

        public override string GetSubjectType() => "Database";

        public override string GetDescription()
        {
            return $"{base.GetDescription()} | Focus: database design and data management.";
        }
    }
}

// ===== NetworkingLecture.cs =====
namespace CA2_College_Lecture_Management_System.Models
{
    public class NetworkingLecture : LectureSubject
    {
        public NetworkingLecture(string subjectCode, string subjectName,
            string lecturerName, int lectureHours)
            : base(subjectCode, subjectName, lecturerName, lectureHours)
        {
        }

        public override string GetSubjectType() => "Networking";

        public override string GetDescription()
        {
            return $"{base.GetDescription()} | Focus: computer networks and communication.";
        }
    }
}

// ===== LectureSubjectData.cs =====
namespace CA2_College_Lecture_Management_System.Models
{
    // Data-transfer class used for JSON serialisation and deserialisation.
    public class LectureSubjectData
    {
        public string Type { get; set; } = "";
        public string SubjectCode { get; set; } = "";
        public string SubjectName { get; set; } = "";
        public string LecturerName { get; set; } = "";
        public int LectureHours { get; set; }
    }
}

// ===== LectureManager.Core.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        private readonly List<LectureSubject> subjects = new();
        private const string DataFile = "lecture_subjects.json";

        public void Run()
        {
            LoadSubjects();

            bool running = true;
            while (running)
            {
                Console.Clear();
                DisplayHeader();
                DisplayMenu();

                Console.Write("Select an option (1-6): ");
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": AddSubject(); break;
                    case "2": ViewSubject(); break;
                    case "3": ListSubjects(); break;
                    case "4": EditSubject(); break;
                    case "5": DeleteSubject(); break;
                    case "6":
                        SaveSubjects();
                        running = false;
                        Console.WriteLine("\nData saved. Goodbye!");
                        break;
                    default:
                        ShowMessage("Invalid menu selection. Please choose a number from 1 to 6.");
                        break;
                }
            }
        }
    }
}

// ===== LectureManager.Menu.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        private void DisplayHeader()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          COLLEGE LECTURE MANAGEMENT SYSTEM");
            Console.WriteLine("==================================================");
            Console.WriteLine($"Subjects stored: {subjects.Count}");
            Console.WriteLine($"Static SubjectCount: {CA2_College_Lecture_Management_System.Models.LectureSubject.SubjectCount}");
            Console.WriteLine();
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("1. Add lecture subject");
            Console.WriteLine("2. View lecture subject");
            Console.WriteLine("3. List all lecture subjects");
            Console.WriteLine("4. Edit lecture subject");
            Console.WriteLine("5. Delete lecture subject");
            Console.WriteLine("6. Save and exit");
            Console.WriteLine();
        }
    }
}

// ===== LectureManager.Add.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // CREATE
        private void AddSubject()
        {
            Console.Clear();
            Console.WriteLine("--------------- ADD LECTURE SUBJECT ---------------");

            string code = ReadRequiredText("Subject code: ");
            if (FindSubject(code) is not null)
            {
                ShowMessage("A subject with this code already exists.");
                return;
            }

            string name = ReadRequiredText("Subject name: ");
            string lecturer = ReadRequiredText("Lecturer name: ");
            int hours = ReadPositiveInteger("Number of lecture hours: ");
            string type = ReadSubjectType();

            LectureSubject subject = CreateSubject(type, code, name, lecturer, hours);
            subjects.Add(subject);
            SaveSubjects();

            Console.WriteLine("\nSubject added successfully.");
            Pause();
        }

        private static LectureSubject CreateSubject(string type, string code,
            string name, string lecturer, int hours)
        {
            return type switch
            {
                "1" => new ProgrammingLecture(code, name, lecturer, hours),
                "2" => new DatabaseLecture(code, name, lecturer, hours),
                "3" => new NetworkingLecture(code, name, lecturer, hours),
                _ => throw new ArgumentException("Unknown lecture subject type.")
            };
        }
    }
}

// ===== LectureManager.View.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // READ - one selected subject
        private void ViewSubject()
        {
            Console.Clear();
            Console.WriteLine("--------------- VIEW LECTURE SUBJECT ---------------");

            string code = ReadRequiredText("Enter subject code: ");
            CA2_College_Lecture_Management_System.Models.LectureSubject? subject = FindSubject(code);

            if (subject is null)
            {
                ShowMessage("Lecture subject not found.");
                return;
            }

            DisplaySubject(subject);
            Pause();
        }
    }
}

// ===== LectureManager.List.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // READ - all subjects
        private void ListSubjects()
        {
            Console.Clear();
            Console.WriteLine("--------------- ALL LECTURE SUBJECTS ---------------");

            if (subjects.Count == 0)
            {
                Console.WriteLine("No lecture subjects are currently stored.");
                Pause();
                return;
            }

            foreach (LectureSubject subject in subjects)
            {
                DisplaySubject(subject);
                Console.WriteLine("----------------------------------------------------");
            }

            Pause();
        }
    }
}

// ===== LectureManager.Edit.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // UPDATE
        private void EditSubject()
        {
            Console.Clear();
            Console.WriteLine("--------------- EDIT LECTURE SUBJECT ---------------");

            string code = ReadRequiredText("Enter subject code to edit: ");
            Models.LectureSubject? subject = FindSubject(code);

            if (subject is null)
            {
                ShowMessage("Lecture subject not found.");
                return;
            }

            Console.WriteLine("\nPress ENTER to keep the current value.");

            Console.Write($"Subject name ({subject.SubjectName}): ");
            string name = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(name))
                subject.SubjectName = name.Trim();

            Console.Write($"Lecturer name ({subject.LecturerName}): ");
            string lecturer = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(lecturer))
                subject.LecturerName = lecturer.Trim();

            while (true)
            {
                Console.Write($"Lecture hours ({subject.LectureHours}): ");
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                    break;

                if (int.TryParse(input, out int hours) && hours > 0)
                {
                    subject.LectureHours = hours;
                    break;
                }

                Console.WriteLine("Enter a positive whole number, or press ENTER to keep the current value.");
            }

            SaveSubjects();
            Console.WriteLine("\nSubject updated successfully.");
            Pause();
        }
    }
}

// ===== LectureManager.Delete.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // DELETE
        private void DeleteSubject()
        {
            Console.Clear();
            Console.WriteLine("--------------- DELETE LECTURE SUBJECT ---------------");

            string code = ReadRequiredText("Enter subject code to delete: ");
            LectureSubject? subject = FindSubject(code);

            if (subject is null)
            {
                ShowMessage("Lecture subject not found.");
                return;
            }

            DisplaySubject(subject);

            Console.Write("\nAre you sure you want to delete this subject? (Y/N): ");
            string confirmation = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (confirmation == "Y")
            {
                subjects.Remove(subject);
                LectureSubject.SetSubjectCount(subjects.Count);

                SaveSubjects();

                Console.WriteLine("\nSubject deleted successfully.");
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
            }

            Pause();
        }
    }
}

// ===== LectureManager.Helpers.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // Find a subject using its code (case-insensitive).
        private LectureSubject? FindSubject(string code)
        {
            return subjects.FirstOrDefault(subject =>
                subject.SubjectCode.Equals(
                    code.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Read a required text value.
        private static string ReadRequiredText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Console.ReadLine()?.Trim() ?? "";

                if (!string.IsNullOrWhiteSpace(value))
                    return value;

                Console.WriteLine("This field is required. Please try again.");
            }
        }

        // Read a positive whole number.
        private static int ReadPositiveInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int number) && number > 0)
                    return number;

                Console.WriteLine("Please enter a valid positive whole number.");
            }
        }

        // Ask the user to select a lecture subject type.
        private static string ReadSubjectType()
        {
            while (true)
            {
                Console.WriteLine("\nSelect lecture subject type:");
                Console.WriteLine("1. Programming");
                Console.WriteLine("2. Database");
                Console.WriteLine("3. Networking");
                Console.Write("Choose an option (1-3): ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "1" || choice == "2" || choice == "3")
                    return choice;

                Console.WriteLine("Invalid selection. Please choose 1, 2 or 3.");
            }
        }

        // Display the details of one lecture subject.
        private static void DisplaySubject(LectureSubject subject)
        {
            Console.WriteLine($"Subject type: {subject.GetSubjectType()}");
            Console.WriteLine($"Subject code: {subject.SubjectCode}");
            Console.WriteLine($"Subject name: {subject.SubjectName}");
            Console.WriteLine($"Lecturer: {subject.LecturerName}");
            Console.WriteLine($"Lecture hours: {subject.LectureHours}");
            Console.WriteLine($"Description: {subject.GetDescription()}");
        }

        // Display a message and wait for the user.
        private static void ShowMessage(string message)
        {
            Console.WriteLine($"\n{message}");
            Pause();
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }
    }
}
// ===== LectureManager.Save.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // Save all lecture subjects to a JSON file.
        private void SaveSubjects()
        {
            try
            {
                // Convert lecture subjects into data objects.
                List<LectureSubjectData> data = subjects.Select(subject =>
                    new LectureSubjectData
                    {
                        Type = subject.GetSubjectType(),
                        SubjectCode = subject.SubjectCode,
                        SubjectName = subject.SubjectName,
                        LecturerName = subject.LecturerName,
                        LectureHours = subject.LectureHours
                    }).ToList();

                // Convert the data into formatted JSON.
                string json = JsonSerializer.Serialize(
                    data,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                // Create or update the JSON file.
                File.WriteAllText(DataFile, json);

                Console.WriteLine("Data saved successfully.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine(
                    "Error: Permission denied when saving data.");
            }
            catch (IOException ex)
            {
                Console.WriteLine(
                    $"Error saving the file: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine(
                    $"Error converting data to JSON: {ex.Message}");
            }
        }
    }
}
// ===== LectureManager.Load.cs =====
namespace CA2_College_Lecture_Management_System.Services
{
    public partial class LectureManager
    {
        // Load lecture subjects from the JSON file.
        private void LoadSubjects()
        {
            if (!File.Exists(DataFile))
            {
                subjects.Clear();
                LectureSubject.SetSubjectCount(0);

                Console.WriteLine("No previous data found. Starting with an empty list.");
                return;
            }

            try
            {
                string json = File.ReadAllText(DataFile);

                List<LectureSubjectData> data =
                    JsonSerializer.Deserialize<List<LectureSubjectData>>(json)
                    ?? new List<LectureSubjectData>();

                subjects.Clear();

                foreach (LectureSubjectData item in data)
                {
                    if (string.IsNullOrWhiteSpace(item.SubjectCode) ||
                        string.IsNullOrWhiteSpace(item.SubjectName) ||
                        string.IsNullOrWhiteSpace(item.LecturerName) ||
                        item.LectureHours <= 0)
                    {
                        continue;
                    }

                    if (FindSubject(item.SubjectCode) != null)
                    {
                        continue;
                    }

                    LectureSubject? subject = item.Type switch
                    {
                        "Programming" => new ProgrammingLecture(
                            item.SubjectCode, item.SubjectName,
                            item.LecturerName, item.LectureHours),

                        "Database" => new DatabaseLecture(
                            item.SubjectCode, item.SubjectName,
                            item.LecturerName, item.LectureHours),

                        "Networking" => new NetworkingLecture(
                            item.SubjectCode, item.SubjectName,
                            item.LecturerName, item.LectureHours),

                        _ => null
                    };

                    if (subject != null)
                    {
                        subjects.Add(subject);
                    }
                }

                LectureSubject.SetSubjectCount(subjects.Count);

                Console.WriteLine(
                    $"{subjects.Count} subject(s) loaded successfully.");
            }
            catch (JsonException)
            {
                subjects.Clear();
                LectureSubject.SetSubjectCount(0);

                Console.WriteLine("Error: The data file contains invalid JSON.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Error: Permission denied when reading the data file.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error reading the data file: {ex.Message}");
            }
        }
    }
}
namespace CA2_College_Lecture_Management_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            LectureManager manager = new LectureManager();

            manager.Run();
        }
    }
}