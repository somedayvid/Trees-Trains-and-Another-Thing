using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Frame.Event;

public class SceneLoader : MonoBehaviour, IEventReceiver<SceneLoadEvent>
{
    public static SceneLoader Instance { get; private set; }

    [Header("All Scenes")]
    [SerializeField] private List<GameSceneSO> allScenes = new List<GameSceneSO>();

    [Header("First Load Scene")]
    [SerializeField] private GameSceneSO firstLoadScene;

    private readonly Dictionary<SceneId, GameSceneSO> _sceneDict = new Dictionary<SceneId, GameSceneSO>();
    private GameSceneSO _currentLoadedScene;
    private bool _isLoading;

    private void Awake()
    {
        // 单例防重复 + 切场景不销毁
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 把列表转成字典，方便后续用 SceneId 快速查找
        foreach (var scene in allScenes)
        {
            if (scene != null && !_sceneDict.ContainsKey(scene.sceneId))
            {
                _sceneDict.Add(scene.sceneId, scene);
            }
        }
    }

    private void OnEnable()
    {
        EventBus.Subscribe(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe(this);
    }

    private void Start()
    {
        if (firstLoadScene != null)
        {
            LoadScene(firstLoadScene);
        }
    }

    // 收到 EventBus 发来的切场景事件
    public void OnEvent(SceneLoadEvent e)
    {
        if (_sceneDict.TryGetValue(e.TargetScene, out var targetSO))
        {
            LoadScene(targetSO);
        }
        else
        {
            Debug.LogError($"SceneLoader 里找不到对应配置: {e.TargetScene}，请检查 All Scenes 列表！");
        }
    }

    // 供内部或外部直接调用的加载入口
    public void LoadScene(GameSceneSO sceneToLoad)
    {
        if (_isLoading || sceneToLoad == null || string.IsNullOrEmpty(sceneToLoad.SceneName))
            return;

        StartCoroutine(LoadSceneCoroutine(sceneToLoad));
    }

    private IEnumerator LoadSceneCoroutine(GameSceneSO sceneToLoad)
    {
        _isLoading = true;

        // 1. 卸载当前已加载的场景
        if (_currentLoadedScene != null)
        {
            yield return SceneManager.UnloadSceneAsync(_currentLoadedScene.SceneName);
        }

        // 2. 异步叠加加载新场景
        yield return SceneManager.LoadSceneAsync(sceneToLoad.SceneName, LoadSceneMode.Additive);

        // 3. 将新场景设为激活场景（确保光照和 Instantiate 物体生成在新场景里）
        Scene newScene = SceneManager.GetSceneByName(sceneToLoad.SceneName);
        if (newScene.IsValid())
        {
            SceneManager.SetActiveScene(newScene);
        }

        _currentLoadedScene = sceneToLoad;
        _isLoading = false;
    }
}