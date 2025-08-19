using System.Collections.Generic;
using UnityEngine;

public class CharacterList : MonoBehaviour
{
    [SerializeField] private List<PlayableCharacterSO> characterDatabase = new List<PlayableCharacterSO>();

    public static CharacterList Instance;

    private Slot[] slots;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        //Debug.Log("CharacterList Awake()");
        slots = GetComponentsInChildren<Slot>();
        int count = Mathf.Min(slots.Length, characterDatabase.Count);
        for (int i = 0; i < count; i++)
        {
            if (i < characterDatabase.Count) slots[i].SetSlot(characterDatabase[i]);
        }

    }

}