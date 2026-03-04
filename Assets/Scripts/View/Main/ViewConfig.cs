using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ViewIndex
{
    None,
    EmptyView,
    LoadingView,
    MapView,
    EventsView,
    QuestView,
    ShopView
}
public class ViewConfig 
{
    public static ViewIndex[] viewIndices = { 
        ViewIndex.EmptyView,
        ViewIndex.LoadingView,
        ViewIndex.MapView,
        ViewIndex.EventsView,
        ViewIndex.QuestView,
        ViewIndex.ShopView
    };
}

public class ViewParam
{

}

