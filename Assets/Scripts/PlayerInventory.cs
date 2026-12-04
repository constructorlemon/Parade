using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{

    private HashSet<string> keyInventory = new HashSet<string> ();
    [SerializeField] private CanvasManager PlayerUI;

    public bool HasKey(string keyName) {
        return keyInventory.Contains(keyName);
    }

    public void AddKey(string keyName, Material image = null) {
        if (HasKey(keyName)) {
            Debug.LogWarning("Trying to add a key: " + keyName + " already in inventory");
            return;
        }
        Debug.Log("Adding key: " + keyName + " from inventory");
        keyInventory.Add(keyName);
        PlayerUI.AddKey(keyName, image);
    }

    public void RemoveKey(string keyName) {
        if (!HasKey(keyName)) {
            Debug.LogWarning("Trying to remove a key: " + keyName + " not in inventory");
            return;
        }
        Debug.Log("Removing key: " + keyName + " from inventory");
        keyInventory.Remove(keyName);
        PlayerUI.RemoveKey(keyName);
    }
}
