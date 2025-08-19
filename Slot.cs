using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class Slot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private PlayableCharacterSO storedCharacter;
    [SerializeField] private Image frameImage; // 슬롯 테두리 이미지 (프레임)
    [SerializeField] private Image characterImage;
    [SerializeField] private bool isPartySlot = false; // 파티 슬롯인지 여부

    private Color defaultFrameColor; // 원래 프레임 색상
    private Color highlightColor = new Color(0.7f, 0.6670f, 0.6670f, 1f);

    private bool isSelected = false; // 선택 여부 (보유 슬롯에서만 사용)

    public Sprite CharacterSprite { get; set; }
    public PlayableCharacterSO StoredCharacter { get => storedCharacter; set => storedCharacter = value; }

    private void Start()
    {
        if (frameImage != null) defaultFrameColor = frameImage.color; // 기본 색상 저장
    }

    public void SetSlot(PlayableCharacterSO playableCharacterSO)
    {
        storedCharacter = playableCharacterSO;
        CharacterSprite = playableCharacterSO != null ? playableCharacterSO.CharacterImage : null;
        characterImage.sprite = playableCharacterSO != null ? playableCharacterSO.CharacterImage : null;

        if (playableCharacterSO != null) characterImage.color = new Color(1, 1, 1, 1); // 다시 불투명하게 설정
        else characterImage.color = new Color(1, 1, 1, 0); // 슬롯이 비었으면 투명하게 유지
    }

    private void SetAlpha(float alpha) // 드래그 시 캐릭터 숨김 처리
    {
        Color color = characterImage.color;
        color.a = alpha;
        characterImage.color = color;
    }

    private void SetGrayscale(bool grayscale) // 선택된 캐릭터는 회색으로 표시
    {
        Color color = characterImage.color;
        color.r = grayscale ? 0.5f : 1f;
        color.g = grayscale ? 0.5f : 1f;
        color.b = grayscale ? 0.5f : 1f;
        characterImage.color = color;
        
    }

    public void ClearSlot()
    {
        CharacterSprite = null;
        characterImage.sprite = null;
        storedCharacter = null;
        characterImage.color = new Color(1, 1, 1, 0); // 투명하게 설정
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (storedCharacter == null) return;
        if (eventData.button == PointerEventData.InputButton.Left) // 좌클릭 : 캐릭터 선택 / 해제
        {
            if (!isPartySlot) // 왼쪽 슬롯(보유 캐릭터 슬롯)
            {
                if (!isSelected) // 선택되지 않은 상태
                {
                    if (PartyManager.Instance.AddToParty(this))
                    {
                        isSelected = true;
                        SetGrayscale(true); // 스프라이트를 흑백으로 변경
                    }
                }
                else // 이미 선택된 상태 (해제)
                {
                    if (PartyManager.Instance.RemoveFromParty(this))
                    {
                        isSelected = false;
                        SetGrayscale(false); // 스프라이트 원래대로 복원
                    }
                }
            }
        }
        if(eventData.button == PointerEventData.InputButton.Right) // 우클릭 : 캐릭터 정보창 표시
        {
            if (storedCharacter == null) return;
            
            PartyManager.Instance.CharacterInfoUI.SetInfos(storedCharacter);
        }
    }

    public void OnBeginDrag(PointerEventData eventData) // 드래그 시작 시 TempSlot에 복사
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (!isPartySlot || CharacterSprite == null) return; // 파티 슬롯이 아니면 드래그 불가

        TempSlot.Instance.SetCharacter(storedCharacter);
        TempSlot.Instance.OriginalSlot = this;
        TempSlot.Instance.transform.position = eventData.position;
        SetAlpha(0);

        if (frameImage != null)
        {
            frameImage.color = highlightColor; // 프레임 강조
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isPartySlot || CharacterSprite == null) return;


        TempSlot.Instance.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isPartySlot || CharacterSprite == null) return;

        TempSlot.Instance.ClearTempSlot();
        SetAlpha(1);

        if (frameImage != null)
        {
            frameImage.color = defaultFrameColor; // 원래 색상 복원
        }
    }

    public void OnDrop(PointerEventData eventData) // 파티 슬롯 간 캐릭터 위치 교체
    {
        if (!isPartySlot || TempSlot.Instance.OriginalSlot == null) return;

        PartyManager.Instance.SwapSlots(this, TempSlot.Instance.OriginalSlot);
    }
}
