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
        if (playerCurrent == null)
        {
            Debug.LogWarning($"{name}: PlayerCurrent가 연결되지 않아 혼 UI를 갱신할 수 없습니다.", this);
            return;
        }

        playerCurrent.OnSoulPointChanged += OnSoulPointChanged;
        OnSoulPointChanged();
    }

    private void OnDisable()
    {
        if (playerCurrent != null)
            playerCurrent.OnSoulPointChanged -= OnSoulPointChanged;
    }

    void OnSoulPointChanged()
    {
        if (soulText != null && playerCurrent != null)
            soulText.text = $"{playerCurrent.SoulPoints}";
    }
}
