
using DG.Tweening;
using Spine;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class TurnActionSlot : RecycleScrollItem
{
    [Header("UI ¿¬°á")]
    public float        _DurAnimtime;

    [SerializeField] private Image          _Image;             //Icon Image
    [SerializeField] private Image          _ActionIcon;        //Battle Image
    [SerializeField] private RectTransform  _RectTransform;

    private CharacterAction _Data = null;

    public void SetData(CharacterAction data, Vector2 Pos, bool IsAnimPlay)
    {
        _Data = data;
        try
        {
            var DataMgr = DataManager.instance;
            if (DataMgr == null)
            {
                throw new System.Exception("[Trun Action Slot] Not Find DataManager");
            }

            if (data.ActType == EACTION_TYPE.USE_CARD)
            {
                var Data = _Data as CardAction;
                _Image.sprite = Data.CardData.CardData.Icon;

            }
            else if (data.ActType == EACTION_TYPE.ATTACK)
            {
                var Data = _Data as BattleAction;

                var AddressableMgr = AddressableManager.instance;
                if (AddressableMgr == null)
                {
                    throw new System.Exception("[Trun Action Slot] Not Find Addressable");
                }

                var AssetRef = Data.ActObject.Data.SourceAsset.CharacterIcon;
                var atlas = AddressableMgr.Get<SpriteAtlas>(GAME_CONST.Const.CharacterIconAddress);
               
                _Image.sprite = atlas.GetSprite(AssetRef.SubObjectName);
                _ActionIcon.gameObject.SetActive(true);
            }

            if (IsAnimPlay)
            {
                _RectTransform.DOKill();
                _RectTransform.DOAnchorPos(Pos, 0.5f);
            }
            else
                _RectTransform.anchoredPosition = Pos;
        }
        catch (System.Exception msg)
        {
            Debug.LogException(msg);
        }
    }

    private void OnDisable()
    {
        _RectTransform.DOKill();
        transform.DOKill();
    }

    protected void OnDestroy()
    {
        _RectTransform.DOKill();
    }
}
