using System.Globalization;
using System.Text;
using BenchmarkDotNet.Running;

// Use the same culture everywhere so "/" and AM/PM always print the same way.
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Run the benchmark instead of the console app:
//   dotnet run -c Release -- benchmark
if (args.Length > 0 && args[0].Equals("benchmark", StringComparison.OrdinalIgnoreCase))
{
    BenchmarkRunner.Run<StringBenchmark>();
    return;
}

// Part 1: Starter Data

string[] sessionNames =
{
    "C# Basics",
    "Arrays",
    "Functions",
    "Date and Time",
    "Exception Handling"
};

DateTime[] sessionDates =
{
    new DateTime(2026, 9, 10, 18, 0, 0),
    new DateTime(2026, 9, 13, 18, 0, 0),
    new DateTime(2026, 9, 17, 18, 0, 0),
    new DateTime(2026, 9, 20, 18, 0, 0),
    new DateTime(2026, 9, 24, 18, 0, 0)
};

int[] sessionDurations =
{
    180,
    240,
    180,
    240,
    180
};

// Part 31: Console Menu

bool running = true;

while (running)
{
    DisplayMenu();

    int option = ReadMenuOption();
    Console.WriteLine();

    switch (option)
    {
        case 1:
            DisplaySessions(sessionNames, sessionDates, sessionDurations);
            break;
        case 2:
            SearchSession(sessionNames, sessionDates, sessionDurations);
            break;
        case 3:
            SortSessionNames(sessionNames);
            break;
        case 4:
            ReverseSessionNames(sessionNames);
            break;
        case 5:
            FindSessionIndex(sessionNames);
            break;
        case 6:
            CheckSessionExists(sessionNames);
            break;
        case 7:
            ShowDurationStatistics(sessionDurations);
            break;
        case 8:
            ShowSessionDateDetails(sessionNames, sessionDates, sessionDurations);
            break;
        case 9:
            ShowPastAndUpcoming(sessionNames, sessionDates);
            break;
        case 10:
            FindNextSession(sessionNames, sessionDates);
            break;
        case 11:
            CompareSessionDates(sessionNames, sessionDates);
            break;
        case 12:
            ReadAndShowCustomDate();
            break;
        case 13:
            SelectSessionByIndex(sessionNames);
            break;
        case 14:
            ValidateDurationOperation();
            break;
        case 15:
            Console.Write(BuildReportUsingString(sessionNames, sessionDates, sessionDurations));
            break;
        case 16:
            Console.Write(BuildReportUsingStringBuilder(sessionNames, sessionDates, sessionDurations));
            break;
        case 17:
            FindSessionByCondition(sessionNames);
            break;
        case 18:
            FindSessionIndexByCondition(sessionNames);
            break;
        case 19:
            CopyAndModifyArray(sessionNames);
            break;
        case 20:
            RefDemo();
            break;
        case 21:
            OutDemo(sessionNames, sessionDurations);
            break;
        case 22:
            ReferenceTypeDemo(sessionNames);
            break;
        case 23:
            ParamsDemo(sessionDurations);
            break;
        case 24:
            ShowDateFormats(sessionNames, sessionDates);
            break;
        case 0:
            running = false;
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid option. Choose a number from the menu.");
            break;
    }

    if (running)
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
        Console.WriteLine();
    }
}

// ===================================================================
// Menu and input helpers
// ===================================================================

void DisplayMenu()
{
    Console.WriteLine("===================================");
    Console.WriteLine("Academy Schedule Analyzer");
    Console.WriteLine("===================================");
    Console.WriteLine("1. Display all sessions");
    Console.WriteLine("2. Search for a session");
    Console.WriteLine("3. Sort session names");
    Console.WriteLine("4. Reverse session names");
    Console.WriteLine("5. Find session index");
    Console.WriteLine("6. Check if session exists");
    Console.WriteLine("7. Show duration statistics");
    Console.WriteLine("8. Show session date details");
    Console.WriteLine("9. Show past and upcoming sessions");
    Console.WriteLine("10. Find next session");
    Console.WriteLine("11. Compare two session dates");
    Console.WriteLine("12. Read and validate a custom date");
    Console.WriteLine("13. Select session by index");
    Console.WriteLine("14. Validate session duration");
    Console.WriteLine("15. Generate report using string");
    Console.WriteLine("16. Generate report using StringBuilder");
    Console.WriteLine("17. Find a session by keyword (Array.Find)");
    Console.WriteLine("18. Find a session index by keyword (Array.FindIndex)");
    Console.WriteLine("19. Copy an array and modify the copy");
    Console.WriteLine("20. ref demo");
    Console.WriteLine("21. out demo");
    Console.WriteLine("22. Reference type without ref demo");
    Console.WriteLine("23. params demo");
    Console.WriteLine("24. Date formatting");
    Console.WriteLine("0. Exit");
    Console.WriteLine("===================================");
}

// Part 15: int.Parse inside try, catch FormatException, keep asking.
int ReadMenuOption()
{
    while (true)
    {
        Console.Write("Choose an option: ");
        var line = Console.ReadLine();

        if (line is null)
        {
            // Input stream closed (Ctrl+Z / Ctrl+D): leave the program.
            return 0;
        }

        try
        {
            int value = int.Parse(line);
            return value;
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid menu option. Enter a number.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("That number is too large. Enter a valid menu number.");
        }
    }
}

string ReadInput(string prompt)
{
    Console.Write(prompt);
    var line = Console.ReadLine();

    if (line is null)
    {
        Console.WriteLine();
        Environment.Exit(0);
    }

    return line.Trim();
}

int AskSessionIndex(string[] names, string prompt)
{
    string searchName = ReadInput(prompt);
    return Array.IndexOf(names, searchName);
}

// ===================================================================
// Part 2: Display all sessions
// ===================================================================

void DisplaySessions(string[] names, DateTime[] dates, int[] durations)
{
    for (int i = 0; i < names.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {names[i]}");
        Console.WriteLine($"Date: {dates[i]:dd MMMM yyyy}");
        Console.WriteLine($"Start Time: {dates[i]:hh:mm tt}");
        Console.WriteLine($"Duration: {durations[i]} minutes");
        Console.WriteLine();
    }
}

// ===================================================================
// Part 3: Search for a session
// ===================================================================

void SearchSession(string[] names, DateTime[] dates, int[] durations)
{
    int index = AskSessionIndex(names, "Enter session name: ");

    if (index != -1)
    {
        Console.WriteLine("Session Found!");
        Console.WriteLine($"Name: {names[index]}");
        Console.WriteLine($"Date: {dates[index]:dd MMMM yyyy}");
        Console.WriteLine($"Start Time: {dates[index]:hh:mm tt}");
        Console.WriteLine($"Duration: {durations[index]} minutes");
    }
    else
    {
        Console.WriteLine("Session not found.");
    }
}

// ===================================================================
// Part 4: Array methods practice
// ===================================================================

// 4.1
void SortSessionNames(string[] names)
{
    string[] sortedNames = new string[names.Length];
    Array.Copy(names, sortedNames, names.Length);
    Array.Sort(sortedNames);

    Console.WriteLine("Sorted Session Names:");
    foreach (string name in sortedNames)
    {
        Console.WriteLine(name);
    }
}

// 4.2
void ReverseSessionNames(string[] names)
{
    string[] reversedNames = new string[names.Length];
    Array.Copy(names, reversedNames, names.Length);
    Array.Reverse(reversedNames);

    Console.WriteLine("Reversed Session Names:");
    foreach (string name in reversedNames)
    {
        Console.WriteLine(name);
    }
}

// 4.3
void FindSessionIndex(string[] names)
{
    int index = AskSessionIndex(names, "Enter session name: ");

    if (index != -1)
    {
        Console.WriteLine($"Index: {index}");
    }
    else
    {
        Console.WriteLine("Session not found.");
    }
}

// 4.4
void CheckSessionExists(string[] names)
{
    string searchName = ReadInput("Enter session name: ");

    bool exists = Array.Exists(names, name => name == searchName);

    if (exists)
    {
        Console.WriteLine("Session exists.");
    }
    else
    {
        Console.WriteLine("Session does not exist.");
    }
}

// 4.5
void FindSessionByCondition(string[] names)
{
    string keyword = ReadInput("Enter part of a session name: ");

    string? result = Array.Find(names, name => name.Contains(keyword, StringComparison.OrdinalIgnoreCase));

    if (result != null)
    {
        Console.WriteLine($"Found: {result}");
    }
    else
    {
        Console.WriteLine("No session matches that condition.");
    }
}

// 4.6
void FindSessionIndexByCondition(string[] names)
{
    string keyword = ReadInput("Enter part of a session name: ");

    int index = Array.FindIndex(names, name => name.Contains(keyword, StringComparison.OrdinalIgnoreCase));

    if (index != -1)
    {
        Console.WriteLine($"Index: {index}");
    }
    else
    {
        Console.WriteLine("No session matches that condition.");
    }
}

// 4.7
void CopyAndModifyArray(string[] names)
{
    string[] copiedNames = new string[names.Length];
    Array.Copy(names, copiedNames, names.Length);

    copiedNames[0] = "Modified Session";

    Console.WriteLine("Original Array:");
    foreach (string name in names)
    {
        Console.WriteLine(name);
    }

    Console.WriteLine();
    Console.WriteLine("Copied Array:");
    foreach (string name in copiedNames)
    {
        Console.WriteLine(name);
    }

    Console.WriteLine();
    Console.WriteLine("The original array did not change because the copy is a separate array.");
}

// ===================================================================
// Part 5: Duration analysis
// ===================================================================

int GetTotalDuration(int[] durations)
{
    int total = 0;

    foreach (int duration in durations)
    {
        total += duration;
    }

    return total;
}

double GetAverageDuration(int[] durations)
{
    if (durations.Length == 0)
    {
        return 0;
    }

    return (double)GetTotalDuration(durations) / durations.Length;
}

int GetShortestDuration(int[] durations)
{
    int shortest = durations[0];

    foreach (int duration in durations)
    {
        if (duration < shortest)
        {
            shortest = duration;
        }
    }

    return shortest;
}

int GetLongestDuration(int[] durations)
{
    int longest = durations[0];

    foreach (int duration in durations)
    {
        if (duration > longest)
        {
            longest = duration;
        }
    }

    return longest;
}

void CopySortAndDisplayDurations(int[] durations)
{
    int[] sortedDurations = new int[durations.Length];
    Array.Copy(durations, sortedDurations, durations.Length);
    Array.Sort(sortedDurations);

    Console.WriteLine("Sorted Durations:");
    foreach (int duration in sortedDurations)
    {
        Console.WriteLine(duration);
    }
}

void ShowDurationStatistics(int[] durations)
{
    Console.WriteLine($"Total Duration: {GetTotalDuration(durations)} minutes");
    Console.WriteLine($"Average Duration: {GetAverageDuration(durations):0.##} minutes");
    Console.WriteLine($"Shortest Duration: {GetShortestDuration(durations)} minutes");
    Console.WriteLine($"Longest Duration: {GetLongestDuration(durations)} minutes");
    Console.WriteLine();
    CopySortAndDisplayDurations(durations);
}

// ===================================================================
// Part 9: Session date details
// ===================================================================

DateTime GetSessionEndTime(DateTime startTime, int duration)
{
    return startTime.AddMinutes(duration);
}

void DisplaySessionDetails(string[] names, DateTime[] dates, int[] durations, int index)
{
    Console.WriteLine($"Session: {names[index]}");
    Console.WriteLine($"Date: {dates[index]:dd MMMM yyyy}");
    Console.WriteLine($"Day: {dates[index].DayOfWeek}");
    Console.WriteLine($"Year: {dates[index].Year}");
    Console.WriteLine($"Month: {dates[index].Month}");
    Console.WriteLine($"Day Number: {dates[index].Day}");
    Console.WriteLine($"Start Time: {dates[index]:hh:mm tt}");
    Console.WriteLine($"Duration: {durations[index]} minutes");

    DateTime endTime = GetSessionEndTime(dates[index], durations[index]);

    Console.WriteLine($"End Time: {endTime:hh:mm tt}");
}

void ShowSessionDateDetails(string[] names, DateTime[] dates, int[] durations)
{
    int index = AskSessionIndex(names, "Enter session name: ");

    if (index == -1)
    {
        Console.WriteLine("Session not found.");
        return;
    }

    DisplaySessionDetails(names, dates, durations, index);
}

// ===================================================================
// Part 10: Date difference
// ===================================================================

void CompareSessionDates(string[] names, DateTime[] dates)
{
    int firstIndex = AskSessionIndex(names, "First Session: ");
    int secondIndex = AskSessionIndex(names, "Second Session: ");

    if (firstIndex == -1 || secondIndex == -1)
    {
        Console.WriteLine("One or both sessions were not found.");
        return;
    }

    // Subtracting two DateTime values produces a TimeSpan.
    // Duration() makes it positive so the order of the names does not matter.
    TimeSpan difference = (dates[secondIndex] - dates[firstIndex]).Duration();

    Console.WriteLine("Difference:");
    Console.WriteLine($"{difference.TotalDays} days");
    Console.WriteLine($"{difference.TotalHours} hours");
}

// ===================================================================
// Part 11: Past and upcoming sessions
// ===================================================================

string GetSessionStatus(DateTime sessionDate, DateTime now)
{
    if (sessionDate < now)
    {
        return "Past";
    }

    return "Upcoming";
}

void ShowPastAndUpcoming(string[] names, DateTime[] dates)
{
    DateTime now = DateTime.Now;

    for (int i = 0; i < names.Length; i++)
    {
        Console.WriteLine($"{names[i]} {GetSessionStatus(dates[i], now)}");
    }
}

// ===================================================================
// Part 12: Find the next session
// ===================================================================

void FindNextSession(string[] names, DateTime[] dates)
{
    DateTime now = DateTime.Now;
    int nextIndex = -1;

    // Keep track of the nearest upcoming date while iterating.
    for (int i = 0; i < dates.Length; i++)
    {
        if (dates[i] > now && (nextIndex == -1 || dates[i] < dates[nextIndex]))
        {
            nextIndex = i;
        }
    }

    if (nextIndex == -1)
    {
        Console.WriteLine("No upcoming sessions.");
        return;
    }

    TimeSpan remaining = dates[nextIndex] - now;

    Console.WriteLine("Next Session:");
    Console.WriteLine(names[nextIndex]);
    Console.WriteLine($"{dates[nextIndex]:dd MMMM yyyy}");
    Console.WriteLine($"{dates[nextIndex]:hh:mm tt}");
    Console.WriteLine();
    Console.WriteLine("Time Remaining:");
    Console.WriteLine($"{remaining.Days} days");
    Console.WriteLine($"{remaining.Hours} hours");
}

// ===================================================================
// Part 13: Date formatting
// ===================================================================

void ShowDateFormats(string[] names, DateTime[] dates)
{
    int index = AskSessionIndex(names, "Enter session name: ");

    if (index == -1)
    {
        Console.WriteLine("Session not found.");
        return;
    }

    DateTime date = dates[index];

    Console.WriteLine(date.ToString("yyyy-MM-dd"));
    Console.WriteLine(date.ToString("dd/MM/yyyy"));
    Console.WriteLine(date.ToString("dd MMMM yyyy"));
    Console.WriteLine(date.ToString("dddd, dd MMMM yyyy"));
    Console.WriteLine(date.ToString("hh:mm tt"));
}

// ===================================================================
// Part 14: Read and validate a date
// ===================================================================

DateTime ReadSessionDate()
{
    DateTime result;
    bool isValid;

    do
    {
        string input = ReadInput("Enter date (yyyy-MM-dd HH:mm): ");

        isValid = DateTime.TryParseExact(
            input,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out result);

        if (!isValid)
        {
            Console.WriteLine("Invalid date. Use exactly: yyyy-MM-dd HH:mm (example: 2026-10-15 18:30)");
        }
    }
    while (!isValid);

    return result;
}

void ReadAndShowCustomDate()
{
    DateTime customDate = ReadSessionDate();

    Console.WriteLine($"Valid date: {customDate:dddd, dd MMMM yyyy} at {customDate:hh:mm tt}");
}

// ===================================================================
// Part 16: IndexOutOfRangeException
// ===================================================================

void SelectSessionByIndex(string[] names)
{
    string input = ReadInput("Enter session index: ");

    if (!int.TryParse(input, out int enteredIndex))
    {
        Console.WriteLine("Please enter a whole number.");
        return;
    }

    try
    {
        Console.WriteLine($"Session: {names[enteredIndex]}");
    }
    catch (IndexOutOfRangeException)
    {
        Console.WriteLine("The selected session index is out of range.");
    }
}

// ===================================================================
// Part 17 + 18: throw and finally
// ===================================================================

void ValidateDuration(int duration)
{
    if (duration <= 0)
    {
        throw new ArgumentException("Duration must be greater than zero.");
    }
}

void ValidateDurationOperation()
{
    try
    {
        string input = ReadInput("Enter duration: ");
        int duration = int.Parse(input);

        ValidateDuration(duration);

        Console.WriteLine("Duration accepted.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a whole number.");
    }
    catch (OverflowException)
    {
        Console.WriteLine("That number is too large.");
    }
    finally
    {
        Console.WriteLine("Input operation finished.");
    }
}

// ===================================================================
// Part 19: Report using string concatenation
// ===================================================================

string BuildReportUsingString(string[] names, DateTime[] dates, int[] durations)
{
    string result = "";

    for (int i = 0; i < names.Length; i++)
    {
        result += $"{names[i]} - {dates[i]:dd/MM/yyyy hh:mm tt} - {durations[i]} minutes" + Environment.NewLine;
    }

    return result;
}

// ===================================================================
// Part 20: Same report using StringBuilder
// ===================================================================

string BuildReportUsingStringBuilder(string[] names, DateTime[] dates, int[] durations)
{
    StringBuilder builder = new StringBuilder();

    for (int i = 0; i < names.Length; i++)
    {
        builder.AppendLine($"{names[i]} - {dates[i]:dd/MM/yyyy hh:mm tt} - {durations[i]} minutes");
    }

    return builder.ToString();
}

// ===================================================================
// Part 7: ref, out, and reference-type parameters
// ===================================================================

// 7.1 ref
void IncreaseDuration(ref int duration)
{
    duration += 30;
}

void RefDemo()
{
    int selectedDuration = 180;

    Console.WriteLine($"Before ref: {selectedDuration}");
    IncreaseDuration(ref selectedDuration);
    Console.WriteLine($"After ref: {selectedDuration}");
}

// 7.2 out
bool TryGetSessionInfo(string[] names, int[] durations, string sessionName, out int index, out int duration)
{
    index = Array.IndexOf(names, sessionName);

    if (index == -1)
    {
        duration = 0;
        return false;
    }

    duration = durations[index];
    return true;
}

void OutDemo(string[] names, int[] durations)
{
    string sessionName = ReadInput("Enter session: ");

    if (TryGetSessionInfo(names, durations, sessionName, out int sessionIndex, out int sessionDuration))
    {
        Console.WriteLine($"Index: {sessionIndex}");
        Console.WriteLine($"Duration: {sessionDuration} minutes");
    }
    else
    {
        Console.WriteLine("Session not found.");
    }
}

// 7.3 reference type passed WITHOUT ref
void ChangeFirstElement(string[] values)
{
    values[0] = "Changed Inside Function";
}

void ReferenceTypeDemo(string[] names)
{
    // Work on a copy so the real schedule data is not damaged by the demo.
    string[] demoArray = new string[names.Length];
    Array.Copy(names, demoArray, names.Length);

    Console.WriteLine("Before calling the function:");
    foreach (string name in demoArray)
    {
        Console.WriteLine(name);
    }

    ChangeFirstElement(demoArray);

    Console.WriteLine();
    Console.WriteLine("After calling the function:");
    foreach (string name in demoArray)
    {
        Console.WriteLine(name);
    }

    Console.WriteLine();
    Console.WriteLine("The element changed even though ref was not used,");
    Console.WriteLine("because the function received a reference to the same array object.");
}

// ===================================================================
// Part 8: params
// ===================================================================

int CalculateTotalDuration(params int[] durations)
{
    int total = 0;

    foreach (int duration in durations)
    {
        total += duration;
    }

    return total;
}

void ParamsDemo(int[] durations)
{
    Console.WriteLine($"CalculateTotalDuration(120, 180) = {CalculateTotalDuration(120, 180)}");
    Console.WriteLine($"CalculateTotalDuration(120, 180, 240) = {CalculateTotalDuration(120, 180, 240)}");
    Console.WriteLine($"CalculateTotalDuration(60, 90, 120, 180, 240) = {CalculateTotalDuration(60, 90, 120, 180, 240)}");
    Console.WriteLine($"CalculateTotalDuration(sessionDurations array) = {CalculateTotalDuration(durations)}");
}
