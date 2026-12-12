using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public abstract class PersistentScore : ScriptableObject
{
    public void Guardar(string FileName = null)
    {
        var bf = new BinaryFormatter();
        var file = File.Create(ObtainPath(FileName));
        var json = JsonUtility.ToJson(this);

        bf.Serialize(file, json);
        file.Close();
    }

    public virtual void Cargar(string fileName = null)
    {
        if(File.Exists(ObtainPath(fileName)))
        {
            var bf = new BinaryFormatter();
            var file = File.Open(ObtainPath(fileName), FileMode.Open);
            JsonUtility.FromJsonOverwrite((string)bf.Deserialize(file), this);
            file.Close();
        }
    }

    public string ObtainPath(string fileName = null)
    {
        var fullFileName = string.IsNullOrEmpty(fileName) ? name : fileName;
        return string.Format("{0}/{1}.ebac", Application.persistentDataPath, fullFileName);
    }
}
