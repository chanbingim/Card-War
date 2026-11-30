using Spine;
using Spine.Unity;
using TurnCardGame.Data;
using UnityEngine;

public sealed class SpineView : MonoBehaviour
{
    private SkeletonAnimation SkeletonAnimation;

    private void Awake()
    {
        SkeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    public void Init(CharacterData data)
    {
        var AddressableMgr = AddressableManager.instance;
        if (AddressableMgr == null)
        {
            Debug.Log("[Anim Component] Not Find AddressableManager");
            return;
        }

        if (data.SkeletonDataKey != null)
        {
            string Key = data.SkeletonDataKey + "_Front";
            var skeletonDataAsset = AddressableMgr.Get<SkeletonDataAsset>(Key);

            SkeletonAnimation.skeletonDataAsset = skeletonDataAsset;
            SkeletonAnimation.AnimationName = "Idle";
        }
    }
}
