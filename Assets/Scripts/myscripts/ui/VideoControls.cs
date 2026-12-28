using UnityEngine;

namespace myscripts.ui
{
    public static class VideoControls
    {
        // MoveObject caches world positions. Reapply anchors on each opening after a resize.
        public static void ShowVideo(GameObject obj, Vector3 unused)
        {
            var rect = (RectTransform)obj.transform;
            rect.localScale = Vector3.one;
            rect.pivot = Vector2.one * 0.5f;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition3D = Vector3.zero;
        }

        public static void ShowClose(GameObject obj, Vector3 unused)
        {
            var rect = (RectTransform)obj.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.anchoredPosition3D = new Vector3(-24, -24, 0);
        }

        public static void Setup(Transform panel)
        {
            var video = panel.Find("video_player");
            var close = panel.Find("video_close");
            video.gameObject.SetActive(false);
            close.gameObject.SetActive(false);
            video.SetParent(panel.parent, false);
            close.SetParent(panel.parent, false);
            video.SetAsLastSibling();
            close.SetAsLastSibling();
            ShowVideo(video.gameObject, default);
            ShowClose(close.gameObject, default);
        }
    }
}
