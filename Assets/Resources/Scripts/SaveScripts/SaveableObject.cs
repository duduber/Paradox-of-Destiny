using UnityEngine;
using System;

public class SaveableObject : MonoBehaviour
{
    public string objectID;

    void Awake()
    {
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = Guid.NewGuid().ToString();
        }
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = Guid.NewGuid().ToString();
        }
    }
#endif
}
