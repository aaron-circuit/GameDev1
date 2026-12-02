using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraLink : MonoBehaviour
{
    [SerializeField] private Transform syncedObject;
    [SerializeField] private Vector3 offset;

    // Update is called once per frame
    void Update()
    {
        if(syncedObject == null) return;
        transform.position = syncedObject.position + offset;
    }
}
