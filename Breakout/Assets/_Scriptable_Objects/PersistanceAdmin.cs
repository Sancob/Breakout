using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PersistanceAdmin : MonoBehaviour
{
    public List<PersistentScore> ObjectsToSave;

    public void OnEnable()
    {
       for (int i = 0; i < ObjectsToSave.Count; i++)
       {
            var so = ObjectsToSave[i];
            so.Cargar();
       }
    }

    public void OnDisable()
    {
        for (int i = 0; i < ObjectsToSave.Count; i++)
        {
            var so = ObjectsToSave[i];
            so.Guardar();
        }
    }
}
