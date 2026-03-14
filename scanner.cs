using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Scanner
{
    static HashSet<string> keywords = new HashSet<string>()
    {
        "int","float","if","else","return","while","for","main"
    };

    static HashSet<char> specialCharacters = new HashSet<char>()
    {
        '(', ')', '{', '}', ';', ',', '+', '-', '*', '/', '=', '<', '>'
    };

    static void Main()
    {
        Console.WriteLine("Enter code (finish with empty line):");

        string code = "";
        string line;

        while ((line = Console.ReadLine()) != "")
        {
            code += line + "\n";
        }

        // Remove comments
        code = Regex.Replace(code, @"//.*", "");
        code = Regex.Replace(code, @"/\*.*?\*/", "", RegexOptions.Singleline);

        // Tokenize
        string pattern = @"[A-Za-z_]\w*|\d+(\.\d+)?|==|<=|>=|!=|[(){};,+\-*/=<>]";

        var matches = Regex.Matches(code, pattern);

        foreach (Match match in matches)
        {
            string token = match.Value;

            if (keywords.Contains(token))
            {
                Console.WriteLine($"<KEYWORD, {token}>");
            }
            else if (Regex.IsMatch(token, @"^\d+(\.\d+)?$"))
            {
                Console.WriteLine($"<NUMBER, {token}>");
            }
            else if (specialCharacters.Contains(token[0]))
            {
                Console.WriteLine($"<SPECIAL CHARACTER, {token}>");
            }
            else
            {
                Console.WriteLine($"<IDENTIFIER, {token}>");
            }
        }
    }
}