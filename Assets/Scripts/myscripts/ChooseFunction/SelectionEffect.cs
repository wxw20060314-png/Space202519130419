using UnityEngine;


public abstract class SelectionEffect : MonoBehaviour
{
    public abstract void OnSelected();
    public abstract void OnDeselected();

    protected virtual void Awake()
    {
        SelectionController.AwakeSeletedObject();
    }

    protected virtual void OnEnable()
    {
        if (SelectionController.SelectedObject == gameObject)
            OnSelected();
    }

    protected virtual void OnDisable()
    {
        OnDeselected();
    }
}
