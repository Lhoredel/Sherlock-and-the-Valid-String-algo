using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'isValid' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts STRING s as parameter.
     */

    public static string isValid(string s)
    {
        Dictionary<char, int> freq = new Dictionary<char, int>();
    foreach (char c in s)
    {
        freq[c] = freq.GetValueOrDefault(c, 0) + 1;
    }

    Dictionary<int, int> freqCount = new Dictionary<int, int>();
    foreach (int count in freq.Values)
    {
        freqCount[count] = freqCount.GetValueOrDefault(count, 0) + 1;
    }
    
    
    if (freqCount.Count == 1)
        return "YES";
    
   
    if (freqCount.Count > 2)
        return "NO";
    
   
    var pairs = freqCount.ToList();
    int freq1 = pairs[0].Key;
    int count1 = pairs[0].Value;
    int freq2 = pairs[1].Key;
    int count2 = pairs[1].Value;
    

    if ((count1 == 1 && (freq1 == 1 || freq1 == freq2 + 1)) ||
        (count2 == 1 && (freq2 == 1 || freq2 == freq1 + 1)))
    {
        return "YES";
    }
    
    return "NO";
}

    }


class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string s = Console.ReadLine();

        string result = Result.isValid(s);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
