using System;
using System.Collections.Generic;
using System.IO;
using CarRentalApp;
using System.Xml;
using Newtonsoft.Json;

public class JsonHandler
{
    private static string filePath = "users.json";

    public static List<User> LoadUsers()
    {
        if (!File.Exists(filePath))
            return new List<User>();

        string jsonData = File.ReadAllText(filePath);
        return JsonConvert.DeserializeObject<List<User>>(jsonData) ?? new List<User>();
    }

    public static void SaveUsers(List<User> users)
    {
        string jsonData = JsonConvert.SerializeObject(users, (Newtonsoft.Json.Formatting)System.Xml.Formatting.Indented);
        File.WriteAllText(filePath, jsonData);
    }

    public static void RegisterUser(User newUser)
    {
        List<User> users = LoadUsers();
        users.Add(newUser);
        SaveUsers(users);
    }

    public static User AuthenticateUser(string username, string password)
    {
        List<User> users = LoadUsers();
        return users.Find(user => user.Username == username && user.Password == password);
    }
}
