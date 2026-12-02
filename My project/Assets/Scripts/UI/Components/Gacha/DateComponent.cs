using System;
using UnityEngine;

using UnityEngine.UI;
using static GachaSystem;
public class DateComponent : MonoBehaviour
{
    [SerializeField] private Text _Text = null;
    [SerializeField] private Slider _Slider = null;

    private void Awake()
    {
        EventBus.Subscribe<PickUpCountEvent>(ChangePickupSlider);
    }

    private void OnDestory()
    {
        EventBus.Unsubscribe<PickUpCountEvent>(ChangePickupSlider);
    }


    public void SettingData(string StartDate, string enddDate)
    {
        if (_Text == null)
            return;

        DateTimeOffset sDate = DateTimeOffset.Parse(StartDate);
        DateTimeOffset eDate = DateTimeOffset.Parse(enddDate);

        _Text.text = $"{sDate.Year}/{sDate.Month}/{sDate.Day} Á¡°ËÈÄ~ " +
                     $"{eDate.Year}/{eDate.Month}/{eDate.Day} {eDate.Hour} : {eDate.Minute}";
    }

    private void ChangePickupSlider(PickUpCountEvent data)
    {
        if (_Slider == null)
            return;

        float ratio = Mathf.Clamp01(data.PickUpCount / (float)data.MaxPickUpCount);
        _Slider.value = ratio;
    }
}
