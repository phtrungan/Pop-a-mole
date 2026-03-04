using UnityEngine;

public class EventsView : MainView
{
    public override void Setup(ViewParam param)
    {

    }

    public void PlayMap()
    {
        LoadSceneManager.instance.LoadSceneByName("Event246", () =>
        {
            ViewManager.instance.OnSwitchView(ViewIndex.EmptyView);
        });
    }
}
