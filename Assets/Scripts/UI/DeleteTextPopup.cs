using UnityEngine;

public class DeleteTextPopup : MonoBehaviour
{
    [SerializeField] private float destructTime; // thời gian huỷ object
    private float timer;

    public void Start()
    {
        timer = destructTime;
    }

    public void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0) Destroy(gameObject);
    }
}