using System.Collections;
using UnityEngine;
using Vuforia;

public class MyTrack : DefaultObserverEventHandler
{
    public GameObject mainCamera;
    [Tooltip("Editor only: show the model on Play without an image target.")]
    public bool testWithoutImage = true;
    private bool showingModel;

    protected override void Start()
    {
        base.Start();
#if UNITY_EDITOR
        if (testWithoutImage)
            OnTrackingFound();
#endif
    }

    protected override void OnTrackingFound()
    {
        if (showingModel) return; // 只执行一次

        showingModel = true;
        base.OnTrackingFound();
        StartCoroutine(ShowModel());
        GameObject.Find("SoundsControllerBackGround").GetComponent<SoudsBMannager>().PlaySound();
    }

    private void PlaySound()
    {
        
    }
    private IEnumerator ShowModel()
    {
        yield return null; // 等当前识别回调执行完

        VuforiaBehaviour.Instance.enabled = false;

        transform.position = new Vector3(850, 200, 0);
        mainCamera.SetActive(true);
    }

    protected override void OnTrackingLost()
    {
        // 进入展示模式后，停止识别也不隐藏模型
        if (!showingModel)
            base.OnTrackingLost();
    }
}
