using UnityEngine;
using UnityEngine.UI;

public class BuyButtonComponent : RecycleScrollItem
{
    [SerializeField] private Image  _ItemIcon;
    [SerializeField] private Text   _ItemCount;
    [SerializeField] private Text   _BuyMondey;

    public override void Init(System.Object data, Vector2 Pos)
    {
        transform.position = Pos;
        if (data == null)
            return;

        RewardProductData product = (RewardProductData)data;
        string AddressableKey = product.ProductId;
        var AddressableMgr = AddressableManager.instance;
        if (AddressableMgr == null)
            Debug.LogWarning("[BuyButtonComponent] Not Create Addressable Manager");

        /*var sprite = AddressableMgr.Get<Sprite>(AddressableKey);

           if (sprite == null)
               return;

           _ItemIcon.sprite = sprite;*/
        _BuyMondey.text = $"USD *  {product.Price}";
    }

    public void ClickedEvent()
    {

    }
}
