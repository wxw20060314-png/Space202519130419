using myscripts.ui;
using UnityEngine;

/// <summary>保留原来的 UI 开关和 ChangePosition 调用，内部改为修改注册表状态。</summary>
public class UIMannager : MonoBehaviour
{
    private UIRegistry registry;
    private static bool isOnUI;

    // 原调用方式不变：UIMannager.UI = true / false。
    public static bool UI
    {
        get => isOnUI;
        set => isOnUI = value;
    }

    private void Start()
    {
        // 注册表在 MainPanel.Awake 中创建，Start 时获取已完成初始化的实例。
        MainPanel panel = FindFirstObjectByType<MainPanel>();
        if (panel == null)
        {
            Debug.LogError("UIMannager：找不到 MainPanel。", this);
            return;
        }

        registry = panel.Registry;
        isOnUI = false;
        ChangePosition();
    }

    public void ChangePosition()
    {
        if (registry == null)
            return;

        // 只改变原有提示物体的注册状态；位置、动画和激活由统一渲染处理。
        if (registry.TryGet("halfBody", out MoveObject halfBody))
            halfBody.IsOnScreen = isOnUI&&SpaceShipController.isChoosen;
        if (registry.TryGet("text", out MoveObject text))
            text.IsOnScreen = isOnUI&&SpaceShipController.isChoosen;
    }

    private void FixedUpdate()
    {
        ChangePosition();
    }
}
