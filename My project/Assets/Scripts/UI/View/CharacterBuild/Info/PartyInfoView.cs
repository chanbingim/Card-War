using System;
using UnityEngine;
using UnityEngine.UI;
using GamePlay.Enum;

public sealed class PartyInfoView : MonoBehaviour
{
    public struct PartyInfoDesc
    {
        public int      ChracterID;
    }

    public event Action<EFormation>          m_OnClicked;
    public int  CharacterId { get; private set; } = -1;
    public bool bIsEnable { get; private set; }

    [SerializeField] private Image      m_PartyAddIcon;

    [SerializeField] private Text       m_NameTxt;
    [SerializeField] private Text       m_HPTxt;
    [SerializeField] private Text       m_AttackTxt;

    private   SpineView    m_SpineViewer;
    EFormation eFormation = EFormation.END;

    public void Init()
    {
        m_SpineViewer = GetComponentInChildren<SpineView>();
        Button button = GetComponentInChildren<Button>();

        button.onClick.AddListener(OnClicked);
    } 

    private void OnDestroy()
    {
        Button button = GetComponentInChildren<Button>();
        button.onClick.RemoveListener(OnClicked);
    }

    public void BindFormationType(EFormation Type) => eFormation = Type;

    public void OnChangeValue(int CharacterID)
    {
        this.CharacterId = CharacterID;
        if(CharacterID == -1)
        {
            VisibleChildText(false);
            m_PartyAddIcon.gameObject.SetActive(true);

            if (m_SpineViewer == null)
                return;

            m_SpineViewer.gameObject.SetActive(false);
            bIsEnable = false;
        }
        else
        {
            var DataMgr = DataManager.instance;
            if (DataMgr == null)
                return;

            var CharacterData = DataMgr.GetCharacterById(CharacterID);
            if (CharacterData.Item1 == null)
                return;

            VisibleChildText(true);
            bIsEnable = true;

            m_PartyAddIcon.gameObject.SetActive(false);
            m_SpineViewer.gameObject.SetActive(true);
            m_SpineViewer.Init(CharacterData.Item1);

            m_NameTxt.text = CharacterData.Item2.NameKo;
            m_HPTxt.text = CharacterData.Item2.MaxHp.ToString();
            m_AttackTxt.text = CharacterData.Item2.Attack.ToString();
        }
    }

    private void VisibleChildText(bool Value)
    {
        m_NameTxt.enabled = Value;
        m_HPTxt.enabled = Value;
        m_AttackTxt.enabled = Value;
    }


    private void OnClicked()
    {
        m_OnClicked.Invoke(eFormation);
    }
}
