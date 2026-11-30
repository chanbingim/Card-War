using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class BuyButtonComponent : RecycleScrollItem
{
    [SerializeField] private Image  _ItemIcon;
    [SerializeField] private Text   _ItemCount;
    [SerializeField] private Text   _BuyMondey;

    private Button          ItemBuyBut = null;
    private StringBuilder   CategoryID;

    public void Awake()
    {
        ItemBuyBut = GetComponent<Button>();
        if(ItemBuyBut != null)
        {
            ItemBuyBut.onClick.AddListener(() => { ClickedEvent(); });
        }
    }

    public override void Init(System.Object data, Vector2 Pos)
    {
        transform.position = Pos;
        if (data == null)
            return;

        RewardProductData product = (RewardProductData)data;
        var AddressableMgr = AddressableManager.instance;
        if (AddressableMgr == null)
            Debug.LogWarning("[BuyButtonComponent] Not Create Addressable Manager");

        CategoryID = new StringBuilder(product.catalogId);

        /*var sprite = AddressableMgr.Get<Sprite>(AddressableKey);

           if (sprite == null)
               return;

           _ItemIcon.sprite = sprite;*/


        _BuyMondey.text = $"USD *  {product.Price}";
    }

    public void ClickedEvent()
    {
        var PayMgrInstance = PayMentManager.Instance;
        if(PayMgrInstance == null)
        {
            Debug.Log("[Buy Button Component] Not Find PayMgrInstace");
            return;
        }

        PayMgrInstance.Buy(CategoryID.ToString());
    }
}
