using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static PlayerData;

public class BuyPopup : UIBase
{
    [SerializeField] private List<Button> _SelectButton;

    [Header("Scroll 데이터 연결")]
    [SerializeField] private RecycleScrollItem Reuseable_Item;
    [SerializeField] private RectTransform Content;
    [SerializeField] private ScrollRect scrollRect;

    private RecycleScrollView<RewardProductData> ItemListScroll;
    private ECurrency _SelectType = ECurrency.END;

    private void Start()
    {
        for (int i = 0; i < _SelectButton.Count; i++)
        {
            int index = i;
            _SelectButton[i].gameObject.GetComponentInChildren<Text>().text = ((ECurrency)i).ToString();
            _SelectButton[i].onClick.AddListener(() =>
            {
                ButtonSelectEvent((ECurrency)index);
            });

            ItemListScroll = new RecycleScrollView<RewardProductData>();

            ItemListScroll._Reuseable_Item = Reuseable_Item;
            ItemListScroll._Content = Content;
            ItemListScroll._ScrollRect = scrollRect;
            ItemListScroll.Init(null);
        }
    }

    public override void Open(System.Object data = null)
    {
        base.Open(data);

        if (_SelectType == ECurrency.END)
            ButtonSelectEvent(ECurrency.Gold);
        else
        {
            if (data != null)
                ButtonSelectEvent((ECurrency)data);
        }
    }

    public async void ButtonSelectEvent(ECurrency type)
    {
        if (_SelectType == type)
            return;

        _SelectType = type;

        // 여기서 캐싱해둔 Data에 접근해서 확인
        var ItemList = await PayMentManager.Instance.RequestItemList(_SelectType);
        ItemListScroll.ChangeDatas(ItemList);
    }
}