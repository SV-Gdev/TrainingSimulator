using UnityEngine;


public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
  
    public static T Instance { get; private set; }

    protected bool IsInstance => Instance == this;

    protected virtual bool PersistAcrossScenes => false;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
           
            
            Destroy(this);
            return;
        }

        Instance = (T)this;

        if (PersistAcrossScenes)
            DontDestroyOnLoad(transform.root.gameObject);
    }

    protected virtual void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}