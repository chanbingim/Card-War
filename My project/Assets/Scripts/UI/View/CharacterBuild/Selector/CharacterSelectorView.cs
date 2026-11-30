using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public sealed class CharacterSelectorView : MonoBehaviour
{
    public event Action<int>    OnSelectCharacter;

    [SerializeField] private Text TitleTxt;
    [SerializeField] private List<CharacterSelectorInfoView> _CharacterInfoView;

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);

    private void Awake()
    {
        var KeyList = DataManager.instance.GetAllCharacterID();

        foreach (var item in _CharacterInfoView)
        {
            item.OnClickedCharacter += OnChangeItem;
        }
    }

    private void OnEnable()
    {
        int Count = 0;
        var KeyList = DataManager.instance.GetAllCharacterID();

        foreach (var item in _CharacterInfoView)
        {
            if (Count < KeyList.Count)
            {
                item.gameObject.SetActive(true);
                item.Init(KeyList[Count]);
            }
            else
                item.gameObject.SetActive(false);

            Count++;
        }
    }

    private void OnDestroy()
    {
        foreach (var item in _CharacterInfoView)
        {
            item.OnClickedCharacter -= OnChangeItem;
        }
    }

    private void OnChangeItem(int DataID)
    {
        if (DataID == -1)
            return;

        OnSelectCharacter?.Invoke(DataID);
        Close();
    }
}
