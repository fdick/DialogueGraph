using System.IO;
using System.Xml.Serialization;
using UnityEngine;

namespace DialogueGraph
{
    public class XMLConverter : IConverter
    {
        public void SerializeData(string path, object data)
        {
            if (data == null || path == string.Empty)
                return;

            XmlSerializer serializer = new XmlSerializer(data.GetType());

            using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                serializer.Serialize(stream, data);
            }
        }

        public T DeserializeFile<T>(TextAsset file) where T : class
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));

            using Stream stream = new MemoryStream(file.bytes);
            object data = serializer.Deserialize(stream);

            return data as T;
        }

        public T DeserializeFile<T>(string path) where T : class
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            object data;
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                data = serializer.Deserialize(stream);
            }

            return data as T;
        }
    }
}