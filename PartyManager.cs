using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance;

    [SerializeField] private List<Slot> partySlots = new List<Slot>();
    [SerializeField] private CharacterInfoUI characterInfoUI;

    private List<Slot> selectedSlots = new List<Slot>();

    private UIManager uIManager;

    public CharacterInfoUI CharacterInfoUI => characterInfoUI;

    

    private void Start()
    {

        SceneManager.activeSceneChanged += OnSceneChanged;  // activeSceneChanged = 씬매니지먼트 라이브러리의 메서드 
                                                            // activeSceneChanged 매서드를 통해서 현재 활성화 된 씬을 바꿔준다
                                                            // activeSceneChanged를 이벤트에 넣어줌으로써 
        uIManager.SetNextButtonState(selectedSlots.Count == 4);
        CharacterLists.playableCharacterSOs.Clear();
    }

    //OnDestory 사용시 항상 주의
    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
        // SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
        // SceneManager.LoadScene("GameScene", LoadSceneMode.Additive); 
    }

    private void OnSceneChanged(Scene oldScene, Scene newScene)
    {
        StartCoroutine(WaitThenSetup());
    }

    IEnumerator WaitThenSetup()
    {
        // 최소 한 프레임 대기
        yield return null;

        //Debug.Log("한 프레임 대기 후 SlotReSetup 호출");
        SlotReSetup();
    }

    public void SlotReSetup()
    {

        //이건 DontDestroyOnLoad에서 외부 오브젝트를 찾아야 하기 때문에, 리소스를 심하게 먹는다.
        // GetActiveScene = 현재 활성화 된 씬 이름
        // GetSceneByName = 현재 활성된 씬을 가져옴
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("minsudevelop"))
        {
            //Debug.Log("조건문 1을 통과함");
            SearchForCharInfoUI();
            partySlots.Clear();
            //파티 슬롯을 재설정해야 한다. 올때마다.
            for (int i = 0; i < 4; i++)
            {
                Transform nodeSceneSlot = SearchForObject("NodePartySlots").transform.GetChild(i);
                partySlots.Add(nodeSceneSlot.GetComponent<Slot>());

                nodeSceneSlot.GetComponent<Slot>().SetSlot(CharacterLists.playableCharacterSOs[i]);
               
            }

            uIManager = GetComponentInChildren<UIManager>();
        }

        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("PartyScene"))
        {
            //파티씬으로 다시 돌아온다는것은 게임 초기화임. 어짜피 초기화되니깐...
            //Debug.Log("조건문 2를 통과함");
            SearchForCharInfoUI();
            partySlots.Clear();
            for (int i = 0; i < 4; i++)
            {
                Transform nodeSceneSlot = SearchForObject("PartyFrames").transform.GetChild(i);
                partySlots.Add(nodeSceneSlot.GetComponent<Slot>());
            }
            uIManager = GetComponentInChildren<UIManager>();
        }

        
    }

    private void SearchForCharInfoUI()
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        //비활성화된 인포 찾기이기 때문에 비활성화인지 체크
        List<GameObject> targetUIs = allObjects
            .Where(obj => obj.name == "CharacterInfoUI" && !obj.activeInHierarchy)
            .ToList();
        characterInfoUI = targetUIs[0].GetComponent<CharacterInfoUI>();
        
        /*
        foreach (var obj in allObjects)
        {
            Debug.Log($"캐릭터 UI 검색 결과 : {obj.name}");
        }
        */
    }

    public GameObject SearchForObject(string objectName)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        //범용적으로 쓰일 거고, 중복되지 않은 활성화 된 하나의 오브젝트를 가져옴.
        List<GameObject> targetUIs = allObjects
            .Where(obj => obj.name == objectName && obj.activeInHierarchy)
            .ToList();
        /*
        foreach(var obj in allObjects)
        {
            Debug.Log($"오브젝트 검색 결과 : {obj.name}");
        }
        */

        return targetUIs[0];
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            SceneManager.activeSceneChanged -= OnSceneChanged;
            Destroy(gameObject);
        }
        uIManager = GetComponentInChildren<UIManager>();
    }

    public bool AddToParty(Slot characterSlot)
    {
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("minsudevelop")) return false;

        if (selectedSlots.Contains(characterSlot))
        {
            return false;
        }

        // 첫 번째 빈 슬롯 찾기
        for (int i = 0; i < partySlots.Count; i++)
        {
            if (partySlots[i].StoredCharacter == null) // 빈 슬롯이면 추가
            {
                PlayableCharacterSO cloneCharacterSO = (PlayableCharacterSO)characterSlot.StoredCharacter.Clone();
                partySlots[i].SetSlot(cloneCharacterSO);
                CharacterLists.playableCharacterSOs.Add(cloneCharacterSO);
                selectedSlots.Add(characterSlot);
                uIManager.SetNextButtonState(selectedSlots.Count == 4);
                return true;

            }
        }


        return false;
    }

    // 파티 슬롯 비우기
    public bool RemoveFromParty(Slot characterSlot)
    {
        if (SceneManager.GetActiveScene() == SceneManager.GetSceneByName("minsudevelop")) return false;

        if (!selectedSlots.Contains(characterSlot))
        {
            return false; // 선택되지 않은 캐릭터는 제거 불가능
        }

        selectedSlots.Remove(characterSlot);

        PlayableCharacterSO playableCharacterSO = CharacterLists.playableCharacterSOs.Find(character => character.CharacterId == characterSlot.StoredCharacter.CharacterId);

        CharacterLists.playableCharacterSOs.Remove(playableCharacterSO);
        // 슬롯 비우기
        for (int i = 0; i < partySlots.Count; i++)
        {
            if (partySlots[i].CharacterSprite == characterSlot.CharacterSprite)
            {
                partySlots[i].ClearSlot();
                break;
            }
        }

        // 빈 슬롯 앞으로 이동
        ShiftSlotsForward();

        uIManager.SetNextButtonState(selectedSlots.Count == 4);


        return true; // 제거 성공
    }

    private void ShiftSlotsForward()
    {
        List<PlayableCharacterSO> tempList = new List<PlayableCharacterSO>();

        // 현재 들어 있는 캐릭터 스프라이트 저장
        foreach (Slot slot in partySlots)
        {
            if (slot.StoredCharacter != null)
            {
                tempList.Add(slot.StoredCharacter);
            }
        }

        // 슬롯 초기화
        foreach (Slot slot in partySlots)
        {
            slot.ClearSlot();
        }

        // 저장된 순서대로 다시 채우기 (앞에서부터 채워짐)
        for (int i = 0; i < tempList.Count; i++)
        {
            partySlots[i].SetSlot(tempList[i]);
            CharacterLists.playableCharacterSOs[i] = tempList[i];
        }
    }




    public void SwapSlots(Slot slotA, Slot slotB)
    {
        if (slotA == slotB)
        {
            return;
        }

        //Debug.Log("PartyManager SwapSlots()");

        PlayableCharacterSO tempSprite = slotA.StoredCharacter;
        slotA.SetSlot(slotB.StoredCharacter);
        slotB.SetSlot(tempSprite);
        if (slotB.StoredCharacter != null)
        {
            PlayableCharacterSO a = CharacterLists.playableCharacterSOs.Find(character => character.CharacterId == slotA.StoredCharacter.CharacterId);

            PlayableCharacterSO b = CharacterLists.playableCharacterSOs.Find(character => character.CharacterId == slotB.StoredCharacter.CharacterId);

            int aIndex = CharacterLists.playableCharacterSOs.IndexOf(a);
            int bIndex = CharacterLists.playableCharacterSOs.IndexOf(b);

            CharacterLists.playableCharacterSOs[aIndex] = b;
            CharacterLists.playableCharacterSOs[bIndex] = a;
        }

        ShiftSlotsForward();

    }
}
