using Cysharp.Threading.Tasks.Triggers;
using GAME_CONST;
using GamePlay.Enum;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static PartyInfoView;

public sealed class CharacterBuildPartyView : MonoBehaviour
{
    [SerializeField] private Text                   PartyCountTxt;
    [SerializeField] private List<PartyInfoView>    PartyInfos;
    [SerializeField] private CharacterSelectorView  Selector;

    private EFormation selectedSlot;

    private void Awake()
    {
        foreach(var InfoView in PartyInfos)
        {
            InfoView.m_OnClicked += Open;
        }

        SettingPartyData();
        var GameClientMgr = GameClientManager.instance;
        if (GameClientMgr == null)
            return;

        EFormation Type = EFormation.Back_Upper;
        foreach (var view in PartyInfos)
        {
            view.BindFormationType(Type);
            view.Init();
            Type++;
        }

        GameClientMgr._playerData.OnCharacterParty += OnChangePartyData;
        Selector.OnSelectCharacter += OnSelectCahracterID;
        Selector.Close();
    }

    private void OnDestroy()
    {
        foreach (var InfoView in PartyInfos)
        {
            InfoView.m_OnClicked -= Open;
        }

        var GameClientMgr = GameClientManager.instance;
        if (GameClientMgr == null)
            return;

        GameClientMgr._playerData.OnCharacterParty -= OnChangePartyData;
        Selector.OnSelectCharacter -= OnSelectCahracterID;
    }

    private void OnEnable()
    {
        var ClientMgr = GameClientManager.instance;
        if (ClientMgr == null)
            return;

        OnChangePartyData(ClientMgr._playerData.PlayerParty);
    }

    private void Open(EFormation eFormation)
    {
        selectedSlot = eFormation;
        Selector.Open();
    }

    private void OnChangePartyData(IReadOnlyList<int> characterPartys)
    {
        for (int i = 0; i < PartyInfos.Count; i++)
        {
            PartyInfos[i].OnChangeValue(characterPartys[i]);
        }

        SettingPartyData();
    }

    private void OnSelectCahracterID(int ID)
    {
        var GameClientMgr = GameClientManager.instance;
        if (GameClientMgr == null)
            return;

        GameClientMgr._playerData.RquestADDPartData(selectedSlot, ID);
    }

    private void SettingPartyData()
    {
        int Count = 0;
        foreach (var InfoView in PartyInfos)
        {
            if(InfoView.bIsEnable)
                Count++;
        }

        PartyCountTxt.text = $"PARTY   {Count} / {Const.MaxPartyCount}";
    }
}
