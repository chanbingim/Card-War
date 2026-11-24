using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurnHistoryScrollView : RecycleScrollView<CharacterAction>
{
    public Transform    _AnimTransform = null;

    private void OnCardActionAdd(ActionRecordedEvent data)
    {
        // 새 기록이 추가될 때 화면이 첫 인덱스를 보고 있으면 애니메이션 예약
        if (_prevStartIndex <= 0)
        {
            _datas = BattleManager.instance.GetAllHistory();
            AnimationRefreshView();
        }
        else
            ChangeDatas(BattleManager.instance.GetAllHistory(), false);
    }

    protected void AnimationRefreshView()
    {
        if (_datas == null || _pooledItems.Count == 0)
            return;

        float scrollY = _Content.anchoredPosition.y;
        int startIndex = Mathf.FloorToInt(scrollY / (_itemHeight + _spacing));
        
        float startSize = (_itemHeight + _spacing) * 0.5f;
        _prevStartIndex = startIndex;

        Vector2 OldPos = _AnimTransform.position;
        for (int i = 0; i < _pooledItems.Count; i++)
        {
            int dataIndex = startIndex + i;

            // i == 0이면 풀의 마지막 오브젝트를 선택
            int poolIndex = _pooledItems.Count - 1 - i;
            var go = _pooledItems[poolIndex] as TurnActionSlot;

            if (go == null)
                continue;

            if (dataIndex < 0 || dataIndex >= _datas.Count)
            {
                go.gameObject.SetActive(false);
                continue;
            }

            go.gameObject.SetActive(true);
            float anchoredY = -dataIndex * (_itemHeight + _spacing) - startSize;
           
            CharacterAction action = _datas[(_datas.Count - 1) - dataIndex];
            go.rectTransform.anchoredPosition = OldPos;

            Vector2 targetPosition = new Vector2(0, anchoredY) + _Offset;
            go.SetData(action, targetPosition, true);

            OldPos = targetPosition;
        }
    }

    public override void Init(IReadOnlyList<CharacterAction> datas)
    {
        base.Init(datas);
        EventBus.Subscribe<ActionRecordedEvent>(OnCardActionAdd);
    }

    public void Release()
    {
        EventBus.Unsubscribe<ActionRecordedEvent>(OnCardActionAdd);
    }
}
