using UnityEngine;

public class GlowSelectionEffect : SelectionEffect
{
    public static bool IsOpenChooseLight { get; private set; } = true;

    private Renderer meshRenderer;
    private Material[] originalMaterials;
    private Material[] mats;
    private bool isGlowing;

    // 注册给按钮的切换方法。
    public static void ToggleChooseLight()
    {
        IsOpenChooseLight = !IsOpenChooseLight;

        GameObject selected = SelectionController.SelectedObject;
        if (selected == null)
            return;

        foreach (GlowSelectionEffect effect
                 in selected.GetComponents<GlowSelectionEffect>())
        {
            if (IsOpenChooseLight && effect.isActiveAndEnabled)
                effect.OnSelected();
            else
                effect.OnDeselected();
        }
    }

    private void Awake()
    {
        if (!TryGetComponent<Renderer>(out meshRenderer))
            return;

        originalMaterials = meshRenderer.sharedMaterials;
        mats = new Material[originalMaterials.Length];

        for (int i = 0; i < originalMaterials.Length; i++)
        {
            if (originalMaterials[i] != null)
                mats[i] = new Material(originalMaterials[i]);
        }

        meshRenderer.sharedMaterials = mats;
    }

    public override void OnSelected()
    {
        if (!IsOpenChooseLight || mats == null || isGlowing)
            return;

        foreach (Material mat in mats)
        {
            if (mat == null || !mat.HasProperty("_EmissionColor"))
                continue;

            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.cyan * 3f);
        }

        isGlowing = true;
    }

    public override void OnDeselected()
    {
        if (mats == null || !isGlowing)
            return;

        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i] != null && originalMaterials[i] != null)
                mats[i].CopyPropertiesFromMaterial(originalMaterials[i]);
        }

        isGlowing = false;
    }

    private void OnDestroy()
    {
        if (mats == null)
            return;

        if (meshRenderer != null)
            meshRenderer.sharedMaterials = originalMaterials;

        foreach (Material mat in mats)
        {
            if (mat != null)
                Destroy(mat);
        }
    }
}
