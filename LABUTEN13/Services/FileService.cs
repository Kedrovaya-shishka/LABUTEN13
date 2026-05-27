using LABUTEN13.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LABUTEN13.Services
{
    public static class FileService
    {
        private static string path = "LABUTEN13.json";

        public static void Save(List<Product> products)
        {
            var json = JsonSerializer.Serialize(products, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }

        public static List<Product> Load()
        {
            if (!File.Exists(path))
                return new List<Product>();

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }
    }
}
