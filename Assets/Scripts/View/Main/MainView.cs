using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainView : MonoBehaviour
{
    public ViewIndex viewIndex;
    [SerializeField]
    private MainViewAnimation viewAnimation;


    public void ShowView(ViewParam param, Action callback)
    {
        viewAnimation.OnShowAnim(() =>
        {

            OnShowView();
            Setup(param);
            callback?.Invoke();
        });
    }

    public virtual void OnShowView()
    {

    }
    public virtual void Setup(ViewParam param)
    {
        
    }
    public void HideView(Action callback)
    {
        viewAnimation.OnHideAnim(() =>
        {
            OnHideView();
            callback?.Invoke();
        });

    }
    public virtual void OnHideView()
    {

    }

    public void OnMapView()
    {
        ViewManager.instance.OnSwitchView(ViewIndex.MapView);
    }

    public void OnQuestView()
    {
        ViewManager.instance.OnSwitchView(ViewIndex.QuestView);
    }

    public void OnShopView()
    {
        ViewManager.instance.OnSwitchView(ViewIndex.ShopView);
    }

    public void OnEventsView()
    {
        ViewManager.instance.OnSwitchView(ViewIndex.EventsView);
    }
}
