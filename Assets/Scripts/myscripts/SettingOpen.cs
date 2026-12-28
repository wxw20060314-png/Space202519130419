using myscripts.ui;

/// <summary>普通设置回调类：按 Tag 查找注册对象并修改显示状态。</summary>
public class SettingOpen
{
    public const string SettingsTag = "SettingTag";
    private readonly UIRegistry registry;

    // 创建时传入注册表，不需要挂载组件或额外初始化。
    public SettingOpen(UIRegistry uiRegistry)
    {
        registry = uiRegistry;
    }

    /// <summary>设置按钮点击时，将设置组标记为显示，由 MainPanel 统一渲染。</summary>
    public void Open()
    {
        foreach (MoveObject item in registry.Values)
        {
            if (item.Obj != null && item.Obj.CompareTag(SettingsTag))
                item.IsOnScreen = true;
        }
    }

    public void Close()
    {
        foreach (MoveObject item in registry.Values)
            {
               if (item.Obj != null && item.Obj.CompareTag(SettingsTag))
                item.IsOnScreen = false;
            }
    }
}
