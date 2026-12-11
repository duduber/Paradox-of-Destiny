using UnityEngine;
using System;

public class SaveableID : MonoBehaviour
{
    public string id;

    void Awake()
    {
        if (string.IsNullOrEmpty(id))
            id = Guid.NewGuid().ToString();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (string.IsNullOrEmpty(id))
            id = Guid.NewGuid().ToString();
    }
#endif
}
