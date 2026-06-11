using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public string targetSpawnPointID { get; set; }

    public CanvasGroup fadeCanvasGroup;

    private bool isTransitioning = false; // Cờ kiểm tra trạng thái chuyển cảnh

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Tìm CanvasGroup (kể cả đang ẩn) trong scene khởi đầu
            CanvasGroup[] groups = FindObjectsOfType<CanvasGroup>(true);
            if (groups.Length > 0)
            {
                fadeCanvasGroup = groups[0];
            }
            
            // Ẩn Canvas lúc bắt đầu game
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.gameObject.SetActive(false);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GameStart()
    {
        LoadScene("MapMain");
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return; // Không cho phép chạy chồng chéo
        Time.timeScale = 1f;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void LoadSceneByIndex(int sceneIndex)
    {
        if (isTransitioning) return; // Không cho phép chạy chồng chéo
        Time.timeScale = 1f;
        StartCoroutine(LoadSceneRoutine(sceneIndex));
    }

    public void ReloadScene()
    {
        if (isTransitioning) return; // Không cho phép chạy chồng chéo
        Time.timeScale = 1f;
        StartCoroutine(LoadSceneRoutine(SceneManager.GetActiveScene().name));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        isTransitioning = true;
        float duration = 0.4f;

        // Nếu fadeCanvasGroup bị mất reference (do đổi cảnh), tự tìm lại trong scene hiện tại
        if (fadeCanvasGroup == null)
        {
            CanvasGroup[] groups = FindObjectsOfType<CanvasGroup>(true);
            if (groups.Length > 0)
            {
                fadeCanvasGroup = groups[0];
            }
        }

        // Tối màn hình dần
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.blocksRaycasts = true;
            fadeCanvasGroup.alpha = 0f;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (fadeCanvasGroup == null) break;
                fadeCanvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 1f;
            }
        }
        yield return new WaitForSecondsRealtime(0.1f);

        // Load ngầm Scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }
        asyncLoad.allowSceneActivation = true;
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.1f);

        // Sau khi load xong scene mới, tìm lại CanvasGroup của scene mới nếu có
        CanvasGroup[] newGroups = FindObjectsOfType<CanvasGroup>(true);
        if (newGroups.Length > 0)
        {
            fadeCanvasGroup = newGroups[0];
        }
        else
        {
            fadeCanvasGroup = null; // Tránh giữ tham chiếu tới CanvasGroup cũ bị hủy
        }

        // Sáng màn hình dần
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.blocksRaycasts = true;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (fadeCanvasGroup == null) break;
                fadeCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 0f;
                fadeCanvasGroup.blocksRaycasts = false;
                
                // Tắt active của canvas khi hoàn tất chuyển cảnh
                fadeCanvasGroup.gameObject.SetActive(false);
            }
        }
        isTransitioning = false;
    }

    private System.Collections.IEnumerator LoadSceneRoutine(int sceneIndex)
    {
        isTransitioning = true;
        float duration = 0.4f;

        // Nếu fadeCanvasGroup bị mất reference, tự tìm lại
        if (fadeCanvasGroup == null)
        {
            CanvasGroup[] groups = FindObjectsOfType<CanvasGroup>(true);
            if (groups.Length > 0)
            {
                fadeCanvasGroup = groups[0];
            }
        }

        // Kích hoạt canvas và bắt đầu Fade Out
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.blocksRaycasts = true;
            fadeCanvasGroup.alpha = 0f;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (fadeCanvasGroup == null) break;
                fadeCanvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 1f;
            }
        }

        yield return new WaitForSecondsRealtime(0.1f);

        // Load ngầm Scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        asyncLoad.allowSceneActivation = true;

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.1f);

        // Sau khi load xong scene mới, tìm lại CanvasGroup của scene mới nếu có
        CanvasGroup[] newGroups = FindObjectsOfType<CanvasGroup>(true);
        if (newGroups.Length > 0)
        {
            fadeCanvasGroup = newGroups[0];
        }
        else
        {
            fadeCanvasGroup = null; // Tránh giữ tham chiếu tới CanvasGroup cũ bị hủy
        }

        // Sáng màn hình dần
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.blocksRaycasts = true;
            
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (fadeCanvasGroup == null) break;
                fadeCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / duration);
                yield return null;
            }
            if (fadeCanvasGroup != null)
            {
                fadeCanvasGroup.alpha = 0f;
                fadeCanvasGroup.blocksRaycasts = false;
                
                // Tắt active của canvas khi hoàn tất chuyển cảnh
                fadeCanvasGroup.gameObject.SetActive(false);
            }
        }
        isTransitioning = false;
    }
}