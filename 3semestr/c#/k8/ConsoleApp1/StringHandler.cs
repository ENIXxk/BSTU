using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

public class StringHandler {
    public static string RmPunct(string str)
    {
        StringBuilder result = new StringBuilder();
        foreach (char c in str)
        {
            if (!char.IsPunctuation(c))
                result.Append(c);
        }
        return result.ToString();
    }
    public static string AddPreSymb(string str)
    {
        return "***" + str;
    }
    public static string AddPostSymb(string str)
    {
        return str + "***";
    }
    public static string StrToUpp(string str)
    {
        return str.ToUpper();
       
    }
    public static string RmSpaces(string str) {
       string result = (Regex.Replace(str, " ", String.Empty));
        Console.WriteLine(result);
        return result;
    }
}