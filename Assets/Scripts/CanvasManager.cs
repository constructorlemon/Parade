using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class CanvasManager : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI health;
    [SerializeField] private TextMeshProUGUI armor;
    [SerializeField] private TextMeshProUGUI ammo;

    [SerializeField] Image healthIndicator;

    [SerializeField] List<Sprite> healthStates = new List<Sprite>();
    [SerializeField] List<Image> keyImages = new List<Image>();
    [SerializeField] Material defaultKeyImage;

    private Dictionary<string, Image> keyDisplays = new Dictionary<string, Image>();
    private List<string> addedkeys = new List<string>();

    private int currentHealthState = 0;
    private float maxHealth = 101f;
    public void Start()
    {
        if (healthStates.Count <= 0)
        {
            Debug.LogWarning("Missing health indicator faces!");
        }
        // disables key images at the start
        for (int i = 0; i < keyImages.Count; ++i)
        {
            keyImages[i].enabled = false;
        }
    }

    public void SetMaxHealth(int maxHealth)
    {
        this.maxHealth = maxHealth;
    }

    public void UpdateHealth(int healthValue)
    {
        health.text = healthValue + "%";
        // different health states
        int newHealthState;
        if (healthValue >= 100)
        {
            newHealthState = 0;
        }
        else
        {
            newHealthState = Mathf.Clamp(Mathf.FloorToInt((maxHealth - Mathf.Abs(healthValue)) / 100f * healthStates.Count), 0, healthStates.Count - 1);
            Debug.Log("Current Health State: " + newHealthState.ToString());
        }

        if (newHealthState != currentHealthState)
        {
            currentHealthState = newHealthState;
            Debug.Log("New health State: " + newHealthState.ToString());
            healthIndicator.sprite = healthStates[newHealthState];
        }

    }

    public void UpdateArmor(int armorValue)
    {
        armor.text = armorValue + "%";

    }

    public void UpdateAmmo(int ammoValue)
    {
        ammo.text = ammoValue.ToString();
    }

    public void AddKey(string keyValue, Material img)
    {
        if (keyDisplays.ContainsKey(keyValue))
        {
            Debug.LogWarning("Attempted to add already existing key " + keyValue + " to PlayerUI");
            return;
        }
        Image keyDisplay = null;
        if (keyImages.Count <= keyDisplays.Count)
        {
            Debug.LogWarning("Attempted to add a key " + keyValue + "but UI only supports " + keyImages.Count.ToString() + " keys. Replacing oldest...");
            string oldest = addedkeys[0];
            keyDisplay = keyDisplays[oldest];
            RemoveKey(addedkeys[0]);
        }
        Debug.Log("Adding key " + keyValue + "to the UI");
        addedkeys.Add(keyValue);
        if (keyDisplay == null) keyDisplay = keyImages[keyDisplays.Count];
        if (img != null) keyDisplay.material = img;
        else keyDisplay.material = defaultKeyImage;
        keyDisplays.Add(keyValue, keyDisplay);
        keyDisplay.enabled = true;
    }

    public void RemoveKey(string keyValue)
    {
        if (keyDisplays.ContainsKey(keyValue))
        {
            keyDisplays[keyValue].enabled = false;
            keyDisplays.Remove(keyValue);
            addedkeys.Remove(keyValue);
            return;
        }
        Debug.LogWarning("Attempted to remove nonexistant " + keyValue + " key from PlayerUI");
    }
}
