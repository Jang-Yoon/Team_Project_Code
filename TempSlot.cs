using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TempSlot : MonoBehaviour
{
    public static TempSlot Instance;

    [SerializeField] private Image characterImage;
    [SerializeField] private PlayableCharacterSO playableCharacterSO;

    [SerializeField] private Slot originalSlot;

    public Slot OriginalSlot { get => originalSlot; set => originalSlot = value; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        SetAlpha(0);
    }

    public void SetCharacter(PlayableCharacterSO playableCharacterSO)
    {
        this.playableCharacterSO = playableCharacterSO;
        characterImage.sprite = playableCharacterSO.CharacterImage;
        SetAlpha(1);
        
    }

    public void ClearTempSlot()
    {
        characterImage.sprite = null;
        originalSlot = null;
        SetAlpha(0);
        
    }

    public void SetAlpha(float alpha)
    {
        Color color = characterImage.color;
        color.a = alpha;
        characterImage.color = color;
    }
}
