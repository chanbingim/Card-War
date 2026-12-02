using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GachaSystem;
using static UnityEditor.Progress;

// 가챠 함수를 만든다.
// 함수는 Random 또는 특정 확률알고리즘을 통해서 가챠 목록의 데이터에서 뽑아온다.
public class GachaSystem : MonoBehaviour, IInitialize
{
    // 가챠 데이터
    #region GachData
    [System.Serializable]
    public class GachaData
    {
        public int      iID;
        public bool     bIsPickUp;
        public float    fWeight;
    }

    [System.Serializable]
    public class Banner
    {
        public string startsAtUtc;
        public string endsAtUtc;
    }

    [System.Serializable]
    public class GachaDataList
    {
        public Banner       banners;
        public GachaData[]  groups;
    }

    [System.Serializable]
    public class PickUpCountEvent
    {
        public int PickUpCount;
        public int MaxPickUpCount;

        public PickUpCountEvent(int pickUpCount, int maxPickUpCount)
        {
            PickUpCount = pickUpCount;
            MaxPickUpCount = maxPickUpCount;
        }
    }

    #endregion

    [SerializeField] private float              PickUpWeight;
    [SerializeField] private string             _PickUpAssetURL;
    [SerializeField] private List<TextAsset>    _OldPickUpData;
    [SerializeField] private int                _ceilingCount = 100;
    #region Banner
    public event Action<Banner> OnChangeBanner;

    public Banner               _SelectPickUpData { get; private set; }
    List<Banner>                _banners = new();
    #endregion

    private float               _TotalPickWeight = 0.0f;
    private int                 _CurrentPickUpCount = 0;
    private Dictionary<Banner, List<GachaData>>   _PickUpList = new();

    public void ChangeBanner(int index)
    {
        if (0 > index || _banners.Count <= index)
            return;

        _SelectPickUpData = _banners[index];

        _PickUpList[_SelectPickUpData].Sort((a, b) => a.fWeight.CompareTo(b.fWeight));
        OnChangeBanner?.Invoke(_SelectPickUpData);
    }

    public int RequestGachaResult()
    {
        // 여기서 캐릭터 데이터 검증
        var ClientData = GameClientManager.instance;
        if (ClientData == null)
        {
            Debug.Log("[GachaSystem] Not Find Client Data");
            return -1;
        }

        if(_SelectPickUpData == null)
        {
            Debug.Log("[GachaSystem] Not Select PickupList");
            return -1;
        }

        int ItemID = GetGachaResult();
        if (ItemID != 0)
        {
            ClientData._playerData.ADDCollection(ItemID);
            EventBus.Publish<PickUpCountEvent>(new PickUpCountEvent(_CurrentPickUpCount, _ceilingCount));
        }

        return ItemID;
    }

    private int GetGachaResult()
    {
        var list = _PickUpList[_SelectPickUpData];

        // 천장 도달
        if (_CurrentPickUpCount >= _ceilingCount)
        {
            List<int> pickUpLists = _PickUpList.SelectMany(item => item.Value)
                    .Where(data => data.bIsPickUp)
                    .Select(data => data.iID)
                    .ToList();

            if (pickUpLists.Count == 0)
                return 0;

            _CurrentPickUpCount = 0;
            return pickUpLists[UnityEngine.Random.Range(0, pickUpLists.Count)];
        }

        float randomWeight = Utility.GetRandomFloat(0, _TotalPickWeight);
        float accumulator = 0f;

        foreach (var item in list)
        {
            if (item.bIsPickUp)
                accumulator += item.fWeight * PickUpWeight;
            else
                accumulator += item.fWeight;

            if (randomWeight < accumulator)
            {
                if (item.bIsPickUp)
                    _CurrentPickUpCount = 0;
                else
                    _CurrentPickUpCount++;

                return item.iID;
            }
        }

        return 0;
    }

    #region Default
    static public GachaSystem instance { get; private set; }
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public UniTask Initialize()
    {
        var task = UniTask.WhenAll(LoadPickupList());
        ChangeBanner(0);

        return task;
    }

    private UniTask LoadPickupList()
    {
        TextAsset[] jsonFiles = Resources.LoadAll<TextAsset>("Data/Json");
        if (jsonFiles == null)
            return UniTask.CompletedTask;

        foreach (var json in jsonFiles)
        {
            var DataList = JsonUtility.FromJson<GachaDataList>(json.text);
            if (DataList == null)
            {
                Debug.Log("[GachaSystem] Not Find Json Gacha Data");
                return UniTask.CompletedTask;
            }

            if (DataList.groups == null)
                continue;

            List<GachaData> newList = new(DataList.groups);
            foreach (var item in DataList.groups)
            {
                float weight = item.fWeight;

                if (item.bIsPickUp)
                    weight *= PickUpWeight;

                _TotalPickWeight += weight;
            }

            _banners.Add(DataList.banners);
            _PickUpList.Add(_banners.Last(), newList);
        }
       
        return UniTask.CompletedTask;
    }

    #endregion
}
