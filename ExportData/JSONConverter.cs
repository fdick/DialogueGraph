using UnityEngine;

namespace DialogueGraph
{
    public class JSONConverter : IConverter
    {
        public void SerializeData(string path, object data)
        {
            
        }

        public T DeserializeFile<T>(TextAsset file) where T : class
        {
            return null;
        }
    }
}