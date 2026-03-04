using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : Singleton<LoadSceneManager>
{
    private void Start()
    {
        SceneManager.sceneLoaded += SceneLoaded;
    }

    private void SceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        if (arg0.name == "Buffer")
            ViewManager.instance.OnSwitchView(ViewIndex.MapView);
    }

    private Coroutine coroutine_;
    public void LoadSceneIndex(string name, Action callback)
    {

    }
    public void LoadSceneByName(string name, Action callback)
    {
        if (coroutine_ != null)
            StopCoroutine(coroutine_);
        coroutine_ = StartCoroutine(LoadByName(name, callback));
    }
    IEnumerator LoadByName(string sceneName, Action callback)
    {
        yield return new WaitForEndOfFrame();
        LoadingView loadView = null;
        ViewManager.instance.OnSwitchView(ViewIndex.LoadingView, null, (view) =>
        {
            loadView = (LoadingView)view;
        });
        yield return new WaitUntil(() => loadView != null);

        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        while (async.isDone)
        {
            if (async.progress < 0.5f)
                loadView.UpdateProgress(async.progress);
        }
        float count = 0.5f;
        while (count < 1)
        {
            yield return new WaitForSeconds(0.01f);
            count += 0.01f;

            loadView.UpdateProgress(count);
        }
        yield return new WaitForSeconds(1);
        callback?.Invoke();
    }
}
