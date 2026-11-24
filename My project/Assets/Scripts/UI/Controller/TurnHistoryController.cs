using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TurnHistoryController : MonoBehaviour
{
    [SerializeField] private TurnHistoryScrollView ScrollView;

    [Header("Scroll 데이터 연결")]
    [SerializeField] private Transform          AnimTransform = null;
    [SerializeField] private RecycleScrollItem  Reuseable_Item;
    [SerializeField] private RectTransform      Content;
    [SerializeField] private ScrollRect         scrollRect;

    private void Start()
    {
        ScrollView = new TurnHistoryScrollView();
        ScrollView._AnimTransform = AnimTransform;
        ScrollView._Reuseable_Item = Reuseable_Item;
        ScrollView._Content = Content;
        ScrollView._ScrollRect = scrollRect;

        ScrollView.Init(BattleManager.instance.GetAllHistory());
    }
}
