using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Diagnostics;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;
using lab13;

namespace lab13
{
    static class CustomSerializer
    {
        public static void XMLSerializer(List<CandMade> candy)
        {
            XmlSerializer xml = new XmlSerializer(typeof(List<CandMade>));
            using (FileStream fs = new FileStream("Cands.xml", FileMode.OpenOrCreate))
            {
                xml.Serialize(fs, candy);
            }
            Console.WriteLine("Файл Cands.xml успешно создан.");
        }

        public static void BinSerializer(List<CandMade> candy)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = new FileStream("Cands.bin", FileMode.OpenOrCreate))
            {
                formatter.Serialize(fs, candy);
            }
            Console.WriteLine("Файл Cands.bin успешно создан.");
        }

        public static void JSONSerializer(List<CandMade> candy)
        {
            using (FileStream fs = new FileStream("Cands.json", FileMode.OpenOrCreate))
            {
                var json = Encoding.Default.GetBytes(JsonSerializer.Serialize(candy));
                fs.Write(json, 0, json.Length);
            }
            Console.WriteLine("Файл Cands.json успешно создан.");
        }
    }
}