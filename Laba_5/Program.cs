using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
  static void Main()
  {
    string directoryPath;
    string filePattern;

    directoryPath = @"C:\YourDirectory";
    filePattern = "*.txt";

    Dictionary<string, List<string>> errorWords;
    errorWords = new Dictionary<string, List<string>>
    {
      { "привет", new List<string> { "првиет", "пирвет", "превет", "привт" } },
      { "пока", new List<string> { "пка", "поко", "пака" } },
      { "магазин", new List<string> { "магазн", "магазинн", "магазен" } },
      { "здравствуйте", new List<string> { "здраствуйте", "здравствуте", "здрасти" } },
      { "спасибо", new List<string> { "спасиба", "спасибоо", "спасиб" } }
    };

    string[] files;
    files = Directory.GetFiles(directoryPath, filePattern, SearchOption.TopDirectoryOnly);

    foreach (string filePath in files)
    {
      Console.WriteLine($"Обработка файла: {filePath}");
      ProcessFile(filePath, errorWords);
    }

    Console.WriteLine("Обработка завершена!");
  }

  static void ProcessFile(string filePath, Dictionary<string, List<string>> errorWords)
  {
    try
    {
      string content;
      string fixedContent;
      string finalContent;

      content = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
      fixedContent = FixErrors(content, errorWords);
      finalContent = FixPhoneNumbers(fixedContent);

      if (content != finalContent)
      {
        File.WriteAllText(filePath, finalContent, System.Text.Encoding.UTF8);
        Console.WriteLine($"Файл обновлен");
      }
      else
      {
        Console.WriteLine($"Изменений не требуется");
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Ошибка при обработке: {ex.Message}");
    }
  }

  static string FixErrors(string text, Dictionary<string, List<string>> errorWords)
  {
    string result;
    string correctWord;
    string pattern;

    result = text;
    List<string> errors;

    foreach (KeyValuePair<string, List<string>> pair in errorWords)
    {
      errors = pair.Value;
      correctWord = pair.Key;
      pattern = @"\b(" + string.Join("|", errors) + @")\b";

      result = Regex.Replace(result, pattern, correctWord, RegexOptions.IgnoreCase);
    }

    return result;
  }

  static string FixPhoneNumbers(string text)
  {
    string phonePattern;
    string replacement;
    string result;

    phonePattern = @"\((\d{3})\)\s*(\d{3})-(\d{2})-(\d{2})";
    replacement = "+380 $1 $2 $3 $4";
    result = Regex.Replace(text, phonePattern, replacement);

    return result;
  }
}