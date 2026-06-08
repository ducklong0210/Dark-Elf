using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionState : IState
{
    
    private string targetSceneName;
    private string nextStateName;
    private bool isLoadingComplete;

    // Constructor để truyền tên scene cần đến và trạng thái tiếp theo của game
    public SceneTransitionState(string targetScene, string nextState)
    {
        this.targetSceneName = targetScene;
        this.nextStateName = nextState;
    }

    public void Enter()
    {
        isLoadingComplete = false;
        
        // 1. Khóa Input của Player để tránh bấm bậy khi đang load
        // InputManager.instance.ToggleInput(false);

        // 2. Kích hoạt hiệu ứng Fade Out thông qua UI Manager của bạn
        // UIManager.Instance.FadeOut(() => StartLoading()); 
        
        // Hoặc chạy thẳng Coroutine thông qua một GameManager/MonoBehaviour trung gian
        GameManager.instance.StartCoroutine(LoadSceneAsyncRoutine());
    }

    public void Update()
    {
        // Nếu dùng FSM thuần Update, bạn có thể kiểm tra điều kiện chuyển state tại đây
        if (isLoadingComplete)
        {
            // Chuyển FSM sang trạng thái tiếp theo (ví dụ: GameplayState)
            // StateMachine.ChangeState(nextStateName);
        }
    }

    public void FixedUpdate()
    {
        
    }
    private IEnumerator LoadSceneAsyncRoutine()
    {
        // Chờ hiệu ứng Fade Out của UI chạy xong (Ví dụ: 1 giây)
        yield return new WaitForSeconds(1.0f);

        // Bắt đầu load ngầm
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            // Cập nhật thanh Loading Bar nếu FSM của bạn quản lý UI Loading
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            // UIManager.Instance.UpdateLoadingBar(progress);

            if (asyncLoad.progress >= 0.9f)
            {
                // Cho phép kích hoạt scene
                asyncLoad.allowSceneActivation = true;
            }
            yield return null;
        }

        // Đánh dấu đã xong để OnUpdate hoặc logic FSM xử lý chuyển dịch State
        isLoadingComplete = true;
    }

    public void Exit()
    {
        // 1. Chạy hiệu ứng Fade In mở màn hình ra
        // UIManager.Instance.FadeIn();

        // 2. Mở lại Input cho người chơi
        // InputManager.Instance.ToggleInput(true);
    }
}