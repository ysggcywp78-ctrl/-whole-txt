using System;
using System.Collections.Generic;

interface ITextPlugin
{
    string Process(string input);
}

class ToUpperPlugin : ITextPlugin
{
    public string Process(string input) => input.ToUpper();
}

class SpaceRemoverPlugin : ITextPlugin
{
    public string Process(string input) => input.Replace(" ", "");
}

class ReversePlugin : ITextPlugin
{
    public string Process(string input)
    {
        char[] c = input.ToCharArray();
        Array.Reverse(c);
        return new string(c);
    }
}

class TextProcessor
{
    public string Process(string input, List<ITextPlugin> plugins)
    {
        foreach (var p in plugins)
            input = p.Process(input);
        return input;
    }
}

class Program
{
    static void Main()
    {
        var processor = new TextProcessor();

        var plugins = new List<ITextPlugin>
        {
            new ToUpperPlugin(),
            new SpaceRemoverPlugin(),
            new ReversePlugin()
        };

        string input = "Hello World from C sharp";
        string result = processor.Process(input, plugins);

        Console.WriteLine("Вход : " + input);
        Console.WriteLine("Выход: " + result);
    }
}