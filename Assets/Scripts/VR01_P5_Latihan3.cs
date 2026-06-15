using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VR01_P5_Latihan3 : MonoBehaviour
{
    public int MaxAmmo, CurrentAmmo;
    public TextMeshProUGUI TextAmmo;
    public Button ButtonShoot, ButtonReaload;

    void Start()
    {
        CurrentAmmo = MaxAmmo;
        UpdateAmmoText();

        ButtonShoot.onClick.AddListener(Shoot);
        ButtonReaload.onClick.AddListener(Reload);
    }

    public void Shoot()
    {
        CurrentAmmo = CurrentAmmo - 1;
        UpdateAmmoText();

        if (CurrentAmmo == 0)
        {
            ButtonShoot.interactable = false;
        }
    }

    public void Reload()
    {
        CurrentAmmo = MaxAmmo;
        UpdateAmmoText();

        ButtonShoot.interactable = true;
    }

    void UpdateAmmoText()
    {
        TextAmmo.text = CurrentAmmo + "/" + MaxAmmo;

        if (CurrentAmmo <= 3)
        {
            TextAmmo.color = Color.red;
        }
        else if (CurrentAmmo <= 7)
        {
            TextAmmo.color = Color.yellow;
        }
        else
        {
            TextAmmo.color = Color.white;
        }
    }
}