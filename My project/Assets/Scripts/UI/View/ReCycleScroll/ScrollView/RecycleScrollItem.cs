using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class RecycleScrollItem : MonoBehaviour
{
    public RectTransform rectTransform { get; private set; }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public virtual void Init(System.Object data, Vector2 Pos)
    {
        rectTransform.anchoredPosition = Pos;
    }

    public virtual void Release()
    {

    }



}
