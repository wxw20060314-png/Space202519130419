using myscripts.ui;
using UnityEngine;

/// <summary>MainPanel 同时是管理器和渲染器，集中应用注册对象的状态。</summary>
public class MainPanel : MonoBehaviour
{
    private UIRegistry registry;
    public UIRegistry Registry => registry;

    public GameObject spaceShip;

    private void Awake()
    {
        // 注册器准备好所有对象后，直接遍历并应用初始位置。
        registry = new UIRegistry(transform);
        foreach (MoveObject item in registry.Values)
            item.RenderOnScreen();
    }

    private void Start()
    {
        foreach (MoveObject item in registry.Values)
        {
           item.StartDo();
        }
    }
    private void Update()
    {
        // 先统一遍历，后续可改为观察状态变化来刷新。
        RenderRegisteredObjects();
    }

    public void RenderRegisteredObjects()
    {
        foreach (MoveObject item in registry.Values)
        {
            if (item.Obj == null)
            {
                Debug.Log(item.Obj.name+"is null");
                continue;

            }
            // 显示时先激活，确保移动动画可以正常启动。
            if (item.IsOnScreen && !item.Obj.activeSelf)
            {
                item.RenderOnScreen();
                item.Obj.SetActive(true); 
            }
            
            // 隐藏时先停止移动并放到屏幕外，再停用物体。
            if (!item.IsOnScreen && item.Obj.activeSelf)
            {
                item.RenderOnScreen();
                item.Obj.SetActive(false);
            }
        }
    }

    
}
