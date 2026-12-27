using System;
using System.Collections.Generic;
using System.IO;

class ReportFile
{
    public static List<string> Build(IEnumerable<string> lines)
    {
        List<string> report = new List<string>();
        int number = 0;
        foreach (string line in lines)
        {
            number++;
            try
            {
                report.Add(RowFormatter.FormatRow(line));
            }
            catch (FormatException e)
            {
                report.Add($"Строка {number}: {e.Message}");
            }
        }
        return report;
    }

    public static bool Save(string path, IEnumerable<string> report)
    {
        try
        {
            File.WriteAllLines(path, report);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }
}