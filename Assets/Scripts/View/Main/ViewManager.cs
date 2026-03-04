using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ViewManager : Singleton<ViewManager>
{
    /// <summary>
    /// Event switch view , index is Previous view, View is currentView
    /// </summary>
    public event Action<ViewIndex, MainView> OnSwitchViewEvent;
    public Transform anchorView;
    private Dictionary<ViewIndex, MainView> dicView = new Dictionary<ViewIndex, MainView>();
    public MainView currentView;
    public ViewIndex initViewIndex = ViewIndex.EmptyView;

    // Start is called before the first frame update

    public override void OnAwake()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        
        foreach (ViewIndex e in ViewConfig.viewIndices)
        {
            GameObject viewObject = Instantiate(Resources.Load("View/" + e.ToString(), typeof(GameObject))) as GameObject;
            viewObject.transform.SetParent(anchorView, false);
            MainView view = viewObject.GetComponent<MainView>();
            dicView.Add(view.viewIndex, view);
            viewObject.SetActive(false);
        }
        OnSwitchView(initViewIndex);
    }

    private void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        if (arg0.name == "Buffer")
        {
           OnSwitchView(ViewIndex.MapView);
        }
        
    }

    public void OnSwitchView(ViewIndex index,ViewParam param=null,Action<MainView> callback=null)
    {
        if (index == ViewIndex.None)
            return;
         if(currentView!=null)
        {
            currentView.HideView(() =>
            {
                ViewIndex pre = currentView.viewIndex;
                currentView.gameObject.SetActive(false);
                currentView = dicView[index];
                currentView.gameObject.SetActive(true);
                currentView.ShowView(param,()=> {
                    callback?.Invoke(currentView);
                });
                OnSwitchViewEvent?.Invoke(pre,currentView);
            });

        }
         else
        {
            currentView = dicView[index];
            currentView.gameObject.SetActive(true);
            currentView.ShowView(param, () => {
                callback?.Invoke(currentView);
            });
            OnSwitchViewEvent?.Invoke(ViewIndex.None, currentView);
        }
    }
  
}
