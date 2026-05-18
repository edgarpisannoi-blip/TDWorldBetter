using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TowerUpgradeUI : MonoBehaviour
{
    public Tower tower;
    public Button upgradeButton;
    public TextMeshProUGUI priceText;

    private bool justOpened = true;

    private void Awake()
    {
        upgradeButton.onClick.AddListener(tryUpgrade);
    }

    private void tryUpgrade()
    {
        if (CoinManager.instance.coins < tower.upgradeStages[tower.upgradeStage].price)
        {
            return;
        }

        tower.Upgrade();

        Destroy(gameObject);
    }

    private void Update()
    {
        if (justOpened)
        {
            justOpened = false;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        if (tower.upgradeStage >= tower.upgradeStages.Length)
        {
            Destroy(gameObject);
        }
    }
}