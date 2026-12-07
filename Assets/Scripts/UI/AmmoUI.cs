using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private PlayerAttack pa;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private GameObject reloadBar;
    [SerializeField] private Image reloadFill;

    void Update()
    {
        ammoText.text = $"{pa.CurrentAmmo} / {pa.MaxAmmo}";
        
        // shows reload bar if player reloading
        reloadBar.SetActive(pa.IsReloading);
        
        // sets proper fill amount for the reload bar
        if (pa.IsReloading)
            reloadFill.fillAmount = pa.ReloadProgress;
    }
}
