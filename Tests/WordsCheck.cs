using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PierBuilder;

// The translation of whole sentences, with the same samples as Tests/Words.mjs has for the panel.
static class WordsCheck
{
    static string Near(string path){
        for(var at=new DirectoryInfo(AppContext.BaseDirectory);at!=null;at=at.Parent){
            var file=Path.Combine(at.FullName,path);
            if(File.Exists(file))return File.ReadAllText(file);
        }
        throw new Exception("No "+path);
    }
    internal static void Run(){
        var samples=JsonSerializer.Deserialize<string[][]>(Near("Tests/words.json"));
        foreach(var pair in samples)if(Words.Of(pair[0])!=pair[0])throw new Exception("Russian changed: "+pair[0]);
        Words.Load(JsonSerializer.Deserialize<Dictionary<string,string>>(Near("lang/en.json")));
        try{
            foreach(var pair in samples)for(int again=0;again<2;again++)
                if(Words.Of(pair[0])!=pair[1])throw new Exception(pair[0]+" -> "+Words.Of(pair[0])+", not "+pair[1]);
            if(Words.Of(null)!=null||Words.Of("")!="")throw new Exception("An empty text changed");
        }finally{Words.Load(null);}
        if(Words.Of("Парк")!="Парк")throw new Exception("Russian did not come back");
        Console.WriteLine("PASS "+samples.Length+" sentences in English");
    }
}
