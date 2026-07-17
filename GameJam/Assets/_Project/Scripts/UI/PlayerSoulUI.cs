using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class PlayerSoulUI : MonoBehaviour
{
    [SerializeField] private Text soulText;
    [SerializeField] private PlayerCurrent playerCurrent;

    private void OnEnable()
    {
        playerCurrent.OnSoulPointChanged += OnSoulPointChanged;
        OnSoulPointChanged();
    }

    private void OnDisable()
    {
        playerCurrent.OnSoulPointChanged -= OnSoulPointChanged;
    }

    void OnSoulPointChanged()
    {
        soulText.text = $"{playerCurrent.SoulPoints}";
    }
}
