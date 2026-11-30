using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using DG.Tweening;
using UnityEngine;

public enum DamageFontStyle { Normal, Heavy, Critical }

public class DamageFont : MonoBehaviour
{
    struct FontData { public FontData(int texIdx) { Texindex = texIdx; } public int Texindex; }

    [SerializeField] int _ViewFontCount = 10;
    [SerializeField] Texture _DamageTexture = null;
    [SerializeField] Mesh _Mesh = null;
    [SerializeField] Material _material = null;
    [SerializeField] float _AnimationDuration = 0.72f;

    InstancingComponent _InstancingComponent;
    PoolAbleComponent _PoolAbleComponent;
    FontData[] _InstanceBuffer;
    Sequence _AnimationSequence;
    MaterialPropertyBlock _PropertyBlock;
    Vector3 _BaseScale;

    private void Awake()
    {
        _InstanceBuffer = new FontData[_ViewFontCount];
        _BaseScale = transform.localScale;
        _InstancingComponent = GetComponent<InstancingComponent>();
        _InstancingComponent?.Initailize(_Mesh, _material, _ViewFontCount, Marshal.SizeOf<FontData>());
        _PoolAbleComponent = GetComponent<PoolAbleComponent>();
        _PropertyBlock = new MaterialPropertyBlock();
        _PropertyBlock.SetTexture("_BaseMap", _DamageTexture);
        _InstancingComponent?.SetPropertyBlock(_PropertyBlock);
    }

    [ContextMenu("Debug/Show 1000 Damage")]
    public void DebugShow1000Damage()
    {
        if (!Application.isPlaying)
        {
            Debug.Log("Enter Play mode to preview the damage font.", this);
            return;
        }

        Initalize(1000, transform.parent, Vector3.up * 1.2f, DamageFontStyle.Normal);
    }

    public void Initalize(long damage, Transform parent, Vector3 offset, DamageFontStyle style = DamageFontStyle.Normal)
    {
        damage = Math.Max(0, damage);
        transform.localScale = _BaseScale;
        var digits = new List<int>();
        while(damage > 0)
        { 
            digits.Add((int)(damage % 10)); 
            damage /= 10; 
        }

        if (digits.Count > _ViewFontCount)
            digits.RemoveRange(0, digits.Count - _ViewFontCount);

        digits.Reverse();

        _AnimationSequence?.Kill();
        _AnimationSequence = null;
        if (parent != null)
        {
            transform.SetParent(parent, false);
            transform.localPosition = Vector3.zero;
        }

        for (int i = 0; i < digits.Count; i++) 
            _InstanceBuffer[i] = new FontData(digits[i]);

        _PropertyBlock.SetVector("_OffsetPos", offset);
        _PropertyBlock.SetFloat("_Count", digits.Count);
        _PropertyBlock.SetFloat("_ParentAlpha", 1f);
        _PropertyBlock.SetFloat("_SlashProgress", -1f);
        _PropertyBlock.SetFloat("_SlashStrength", 0f);
        _PropertyBlock.SetFloat("_RotationZ", 0f);
        _InstancingComponent.SetPropertyBlock(_PropertyBlock);
        _InstancingComponent.SetData(digits.Count, _InstanceBuffer);

        PlayAnimation(style);
    }

    private void LateUpdate()
    {
        if (_PropertyBlock == null || _InstancingComponent == null) return;
        _PropertyBlock.SetVector("_WorldPosition", transform.position);
        _PropertyBlock.SetVector("_Scale", transform.localScale);
        _InstancingComponent.SetPropertyBlock(_PropertyBlock);
        _InstancingComponent.OnDraw();
    }

    private void PlayAnimation(DamageFontStyle style)
    {
        float lifetime = Mathf.Max(.01f, _AnimationDuration);
        Vector3 targetPosition = transform.localPosition;
        Vector3 originalScale = transform.localScale;

        float startScale = style == DamageFontStyle.Critical ? .96f : style == DamageFontStyle.Heavy ? .93f : .9f;
        float impactScale = style == DamageFontStyle.Critical ? 1.14f : style == DamageFontStyle.Heavy ? 1.08f : 1.03f;
        float slashAngle = style == DamageFontStyle.Critical ? -32f : style == DamageFontStyle.Heavy ? -28f : -24f;
        Vector3 diagonalOffset = style == DamageFontStyle.Critical
            ? new Vector3(-.62f, -.4f, 0f)
            : style == DamageFontStyle.Heavy ? new Vector3(-.57f, -.37f, 0f) : new Vector3(-.52f, -.34f, 0f);
        float entryDuration = Mathf.Min(.13f, lifetime * .22f);
        float settleDuration = Mathf.Min(.09f, lifetime * .15f);
        float fadeOutStart = lifetime * .67f;
        float fadeOutDuration = lifetime - fadeOutStart;

        transform.localPosition = targetPosition + diagonalOffset;
        transform.localScale = originalScale * startScale;
        _PropertyBlock.SetFloat("_ParentAlpha", 0f);
        _PropertyBlock.SetFloat("_RotationZ", slashAngle);
        _PropertyBlock.SetFloat("_SlashProgress", -.2f);
        _PropertyBlock.SetFloat("_SlashStrength", 1f);

        _AnimationSequence = DOTween.Sequence().SetTarget(this);
        _AnimationSequence.Insert(0f, transform.DOLocalMove(targetPosition, entryDuration).SetEase(Ease.OutCubic));
        _AnimationSequence.Insert(0f, DOTween.To(() => slashAngle, angle => _PropertyBlock.SetFloat("_RotationZ", angle), 0f, entryDuration).SetEase(Ease.OutCubic));
        _AnimationSequence.Insert(0f, transform.DOScale(originalScale * impactScale, entryDuration).SetEase(Ease.OutCubic));
        _AnimationSequence.Insert(entryDuration, transform.DOScale(originalScale, settleDuration).SetEase(Ease.OutQuad));
        _AnimationSequence.Insert(0f, DOTween.To(() => 0f, alpha => _PropertyBlock.SetFloat("_ParentAlpha", alpha), 1f, entryDuration * .8f).SetEase(Ease.OutQuad));
        _AnimationSequence.Insert(0f, DOTween.To(() => -.2f, progress => _PropertyBlock.SetFloat("_SlashProgress", progress), 1.75f, .17f).SetEase(Ease.OutCubic));
        _AnimationSequence.Insert(.04f, DOTween.To(() => 1f, strength => _PropertyBlock.SetFloat("_SlashStrength", strength), 0f, .15f).SetEase(Ease.OutQuad));
        _AnimationSequence.Insert(fadeOutStart, DOTween.To(() => 1f, alpha => _PropertyBlock.SetFloat("_ParentAlpha", alpha), 0f, fadeOutDuration).SetEase(Ease.InQuad));
        _AnimationSequence.Insert(fadeOutStart, transform.DOLocalMove(targetPosition + Vector3.up * .14f, fadeOutDuration).SetEase(Ease.OutSine));
        _AnimationSequence.OnComplete(() =>
        {
            _AnimationSequence = null;
            transform.parent = null;
            _PoolAbleComponent?.ReturnToPool();
        });
    }

    private void OnDisable()
    {
        _AnimationSequence?.Kill();
        _AnimationSequence = null;
    }
}
