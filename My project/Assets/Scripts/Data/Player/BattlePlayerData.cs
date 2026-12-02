using GAME_CONST;
using GamePlay.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using TurnCardGame.Data;
using UnityEngine;

public class BattlePlayerData : TurnParticipantBase
{
    public event Action<BattlePlayerData>   _OnGameOver;

    public  List<int>               Decks;
    public  List<UI_CardData>       Hands;
    public  List<int>               Skills;
    public  List<Character>         PlayerParty { get; protected set; } = new List<Character>();

    private GameObject              TransformParent;
    private int                     DeadCount = 0;

    #region Constructor  (»ý¼ºÀÚ)
    public BattlePlayerData()
    {
        Name = $"Sample Test Player {PlayerTurnIndex}";

        Decks = new List<int>(GAME_CONST.Const.MAX_DECK);
        Hands = new List<UI_CardData>(GAME_CONST.Const.MAX_HAND);
        Skills = new List<int>(GAME_CONST.Const.MAX_SKILL);

        TransformParent = new GameObject(Name + "_Party");
        IsLocal = false;

        ADDSamplePlayerData();
        EventBus.Subscribe<ChangeTurnActEvent>(ChangeAttackAble);
    }

    public BattlePlayerData(PlayerData playerData, bool IsLocalPlayer = false)
    {
        Name = playerData.Name;

        Decks = new List<int>(Const.MAX_DECK);
        foreach (var Entry in playerData.Decks)
        {
            Decks.AddRange(Enumerable.Repeat(Entry.CardID, Entry.Count));
        }

        Skills = new List<int>(playerData.Skills);
        Hands = new List<UI_CardData>(GAME_CONST.Const.MAX_HAND);
        IsLocal = IsLocalPlayer;
        TransformParent = new GameObject(Name + "_Party");

      /*  var stage = BattleManager.instance.GetCurrentStage();
        var AddressableMgr = AddressableManager.instance;
        if (AddressableMgr == null)
            return;

        var Fomation = AddressableMgr.Get<FormationSO>("Formation/ThreeFormation");
        int Count = 0;
       
        foreach (var id in playerData.PlayerParty)
        {
            Request_ADDParty(id, stage.GetEnemyWorldPosition(Fomation.LocalPosition[Count++]));
        }*/

        ADDSamplePlayerData();
        EventBus.Subscribe<ChangeTurnActEvent>(ChangeAttackAble);
    }

    public BattlePlayerData(StageAISO AIData)
    {
        Name = AIData._Name;

        Decks = new List<int>(Const.MAX_DECK);
        foreach (var Entry in AIData._Decks)
        {
            Decks.AddRange(Enumerable.Repeat(Entry.CardID, Entry.Count));
        }
      
        Skills = new List<int>(AIData._Skills);
        Hands = new List<UI_CardData>(GAME_CONST.Const.MAX_HAND);
       
        var stage = BattleManager.instance.GetCurrentStage();
        var AddressableMgr = AddressableManager.instance;
        if (AddressableMgr == null)
            return;

        var Fomation = AddressableMgr.Get<FormationSO>("Formation/ThreeFormation");
        int Count = 0;
        TransformParent = new GameObject(Name + "_Party");
        foreach (var id in AIData._Monsters)
        {
            Request_ADDParty(id, stage.GetEnemyWorldPosition(Fomation.LocalPosition[Count++]));
        }
        
        EventBus.Subscribe<ChangeTurnActEvent>(ChangeAttackAble);
    }
    #endregion

    public bool IsAlive()
    {
        return DeadCount <= PlayerParty.Count ? true : false;
    }

    public void SettingPartyOwner(int ownerID)
    {
        foreach(var character in PlayerParty)
        {
            character.SetOwner(ownerID);
        }
    }

    public void Request_ADDParty(int ID, Vector3 WorldPosition = default)
    {
        var character = Factory.CharacterCreateFactory.Create(
         PlayerTurnIndex,
         ID,
         TransformParent.transform,
         WorldPosition,
         IsLocal);

        if (character == null)
            return;

        character.OnDead += PartyCharacterDead;
        PlayerParty.Add(character);
    }

    public UI_CardData DrawCard()
    {
        int ID = 0;

        if (Decks.Count > 0)
        {
            ID = Decks[0];
            Decks.RemoveAt(0);

            if (Hands.Count < GAME_CONST.Const.MAX_HAND)
            {
                Hands.Add(new UI_CardData(ID));
            }
            else
                return new UI_CardData(ID);
        }

        if (ID <= 0)
            return null;

        return Hands.Last();
    }

    public void UseCard(UseCardEvent card)
    {
        var BattleMgr = BattleManager.instance;
        ETurnType TrunType = BattleMgr.GetTurnType();

        if (TrunType == ETurnType.USE_CARDTRUN)
        {
            if(card.IsAll)
            {
                foreach(var Target in PlayerParty)
                {
                    foreach (var Key in card.UseCard.VFXKeys)
                    {
                        PoolFactory.GetPoolEffect(Key, card.Target.transform);
                    }

                    Target.ApplyCardEffect(card.UseCard);
                }
            }
            else
            {
                foreach (var Key in card.UseCard.VFXKeys)
                {
                    PoolFactory.GetPoolEffect(Key, card.Target.transform);
                }

                card.Target.ApplyCardEffect(card.UseCard);
            }

            var CardAct = new CardAction(PlayerTurnIndex, card.Target, card.CardController._Data, EACTION_TYPE.USE_CARD);
            EventBus.Publish<CardActionEvent>(new CardActionEvent(CardAct));
            Hands.Remove(card.CardController._Data);
        }
    }

    public void Request_RemoveParty(Character character)
    {
        if (PlayerParty.Count <= 0)
            return;

        character.OnDead -= PartyCharacterDead;
        if (PlayerParty.Contains(character))
            PlayerParty.Remove(character);
    }

    public void Release()
    {
        foreach (var character in PlayerParty)
        {
            character.OnDead -= PartyCharacterDead;
        }
    }

    public override void TurnBegin()
    {
        base.TurnBegin();
    }

    public override void TurnRunning()
    {
        if (IsActive == false)
            return;
    }

    public override void TurnEnd()
    {
        foreach(var Character in PlayerParty)
            Character.TurnEndLogic();

        base.TurnEnd();
    }

    private void PartyCharacterDead()
    {
        DeadCount++;

        if(DeadCount >= PlayerParty.Count)
        {
            _OnGameOver?.Invoke(this);
        }
    }

    private void OnDisable()
    {

    }

    private void ChangeAttackAble(ChangeTurnActEvent turnStartEvent)
    {
        bool Active = turnStartEvent.eTurnType == ETurnType.ATTACK_ACTIONTURN ? 
                        true : false;

        foreach (var Character in PlayerParty)
        {
            Character.SetAttackAble(Active);
            foreach (var character in PlayerParty)
                character.SetAttackAble(true);
        }
    }

    private void ADDSamplePlayerData()
    {
        for (int i = 1; i <= GAME_CONST.Const.MAX_DECK; i++)
            Decks.Add(i % 4 + 1001);

        var stage = BattleManager.instance.GetCurrentStage();
        var AddressableMgr = AddressableManager.instance;
        if (AddressableMgr == null)
            return;

        var Fomation = AddressableMgr.Get<FormationSO>("Formation/ThreeFormation");
        if (Fomation != null)
        {
            if(IsLocal)
            {
                Request_ADDParty(1, stage.GetPlayerWorldPosition(Fomation.LocalPosition[0]));
                Request_ADDParty(2, stage.GetPlayerWorldPosition(Fomation.LocalPosition[1]));
            }
        }
    }
}
