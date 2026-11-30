using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class CharacterSelectorInfoView : MonoBehaviour
{
    public event Action<int> OnClickedCharacter;

    [SerializeField] Text Name;
    [SerializeField] Text Available;

    private int CharacterID = -1;

    private void Awake()
    {
        var Button = GetComponentInChildren<Button>();
        Button.onClick.AddListener(OnClick);
    }

    public void Init(int ID)
    {
        CharacterID = ID;
     
        // 여기서 데이터 세팅
        var DataMgr = DataManager.instance;
        if (DataMgr == null)
            return;

        var CharacterData = DataMgr.GetCharacterById(CharacterID);
        if (CharacterData.Item1 == null)
            return;

        Name.text = CharacterData.Item2.NameKo;
    }

    private void OnDestroy()
    {
        var Button = GetComponentInChildren<Button>();
        Button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        OnClickedCharacter?.Invoke(CharacterID);
    }
}
