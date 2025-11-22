using UnityEngine;

namespace DialogueGraph
{
    public interface IConverter
    {
        public void SerializeData(string path, object data);
        public T DeserializeFile<T>(TextAsset file) where T : class;
    }
}