using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Latihan5 : MonoBehaviour
{
    public TextMeshProUGUI TeksHP;
    public Button ButtonDamage, ButtonHeal;
    public Image GambarOverlay;

    private int currentHP;
    public int DamageAmount, HealAmount, MaxHP;

    public float Timer = 3f;
    private float currentTimer;
    bool isTakingDamage;

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        currentHP = MaxHP;
        TeksHP.text = "HP: " + currentHP;

        ResetGambar();

        ButtonDamage.onClick.AddListener(TakeDamage);
        ButtonHeal.onClick.AddListener(Heal);
    }

    public void TakeDamage()
    {
        currentHP = currentHP - DamageAmount;

        if (currentHP < 0)
        {
            currentHP = 0;
        }

        TeksHP.text = "HP: " + currentHP;
        GambarOverlay.color = new Color(1f, 0, 0, 0.5f);

        currentTimer = Timer;
        isTakingDamage = true;
    }

    public void Heal()
    {
        currentHP = currentHP + HealAmount;

        if (currentHP > MaxHP)
        {
            currentHP = MaxHP;
        }

        TeksHP.text = "HP: " + currentHP;
        GambarOverlay.color = new Color(0, 1f, 0, 0.5f);

        currentTimer = Timer;
        isTakingDamage = true;
    }

    public void ResetGambar()
    {
        GambarOverlay.color = new Color(1f, 1f, 1f, 0);
    }

    private void Update()
    {
        if (isTakingDamage)
        {
            currentTimer = currentTimer - Time.deltaTime;

            if (currentTimer <= 0)
            {
                ResetGambar();
                isTakingDamage = false;
            }
        }
    }
}