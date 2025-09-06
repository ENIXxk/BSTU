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
    public static class CustomDeserializer
    {
        public static List<CandMade> JSONDeserializer()
        {
            using (FileStream fs = File.OpenRead("Cands.json"))
            {
                byte[] array = new byte[fs.Length];
                fs.Read(array, 0, array.Length);
                string circle = Encoding.Default.GetString(array);
                return JsonSerializer.Deserialize<List<CandMade>>(circle);
            }
        }
        public static List<CandMade> XMLDeserializer()
        {
            XmlSerializer xml = new XmlSerializer(typeof(List<CandMade>));
            using (FileStream fs = File.OpenRead("Cands.xml"))
            {
                return xml.Deserialize(fs) as List<CandMade>;

            }
        }
        public static List<CandMade> BinDeserializer()
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream fs = File.OpenRead("Cands.bin"))
            {
                return formatter.Deserialize(fs) as List<CandMade>;
            }
        }
    }
}