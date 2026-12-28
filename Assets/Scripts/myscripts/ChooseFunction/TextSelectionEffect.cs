using TMPro;
using UnityEngine;

public class TextSelectionEffect : SelectionEffect
{
    [SerializeField] private string pText;
    private TextMeshProUGUI text;
    private bool isDisplayed;

    private void Awake()
    {
        GameObject textObject = GameObject.Find("tt111x");
        if (textObject != null)
            text = textObject.GetComponent<TextMeshProUGUI>();
    }

    public override void OnSelected()
    {
        if (text == null)
            return;

        text.text = pText;
        isDisplayed = true;
        UIMannager.UI = true;
    }

    public override void OnDeselected()
    {
        if (!isDisplayed)
            return;

        if (text != null)
            text.text = string.Empty;

        isDisplayed = false;
        UIMannager.UI = false;
    }

}
