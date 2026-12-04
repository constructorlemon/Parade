using UnityEngine;
using System.Collections;

public class DoorOpener : MonoBehaviour
{

    [SerializeField] Animator DoorAnimator;
    bool doorOpen = false;
    [SerializeField] bool hasKey = false;
    [SerializeField] string keyName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator CloseDoorAfterAWhile(float time) { 
        yield return new WaitForSeconds(time);
        DoorAnimator.SetBool("Open", false);
        Debug.Log("Closing door!");
        doorOpen = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!doorOpen && other.CompareTag("Player")) {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (!hasKey || inventory && inventory.HasKey(keyName))
            {
                DoorAnimator.SetBool("Open", true);
                doorOpen = true;
                Debug.Log("Opening door!");
            }
            else if (inventory)
            {
                Debug.Log("Could not open door " + gameObject.name + " due to missing key: " + keyName);
            }
            else {
                Debug.LogWarning("No inventory component found on player " + other.name);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (doorOpen && other.CompareTag("Player")) {
            StartCoroutine(CloseDoorAfterAWhile(3)); // keep door open for 3 seconds
        }
    }
}
