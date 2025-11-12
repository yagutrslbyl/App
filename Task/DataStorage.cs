using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Task; 

public static class DataStorage
{
    private static string filePath = "classrooms.json";

   
    public static void SaveData(List<Classroom> classrooms)
    {
        string json = JsonSerializer.Serialize(classrooms, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }

   
    public static List<Classroom> LoadData()
    {
        if (!File.Exists(filePath))
            return new List<Classroom>();

        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<Classroom>>(json);
    }
}
