using UnityEngine;

/// <summary>统一切换选中物体，并通知它身上的全部选中效果。</summary>
public static class SelectionController
{
    public static GameObject SelectedObject { get; private set; }

    public static void AwakeSeletedObject()
    {
        SelectedObject = null;
    }
    public static void Select(GameObject target)
    {
        if (SelectedObject == target)
            return;

        GameObject previous = SelectedObject;
        SelectedObject = null;
        ApplySelection(previous, false);

        SelectedObject = target;
        ApplySelection(target, true);
    }

    private static void ApplySelection(GameObject target, bool selected)
    {
        if (target == null)
            return;

        foreach (SelectionEffect effect in target.GetComponents<SelectionEffect>())
        {
            if (selected)
            {
                if (effect.isActiveAndEnabled)
                    effect.OnSelected();
            }
            else
            {
                effect.OnDeselected();
            }
        }
    }

}
