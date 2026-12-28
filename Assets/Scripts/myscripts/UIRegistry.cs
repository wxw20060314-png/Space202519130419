using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace myscripts.ui
{
    /// <summary>集中注册面板 UI，并按 ID 保存；不负责 SetActive 或渲染。</summary>
    public class UIRegistry
    {
        private readonly UIObjectStore store = new UIObjectStore();

        public IEnumerable<MoveObject> Values => store.Objects.Values;
        public MoveObject this[string id] => store.Objects[id];

        public UIRegistry(Transform root)
        {
         

            // 所有物体统一按 ID 直接注册，位置、委托和初始状态在这里填写。
            Register("btn_extract", new MoveObject(
                root.Find("btn_extract").gameObject,
                null, ()=>GameObject.Find("spacecraft")?.GetComponent<SpaceShipController>()?.Extract(), true));

            Register("btn_restore", new MoveObject(
                root.Find("btn_restore").gameObject,
                null, ()=>GameObject.Find("spacecraft")?.GetComponent<SpaceShipController>()?.ReBack(), true));
            Register("video_open", new MoveObject(
                (root.Find("video_open") ?? root.Find("video")).gameObject,
                (root.parent.Find("video_open_position") ?? root.parent.Find("video_position")).gameObject, () =>
                {
                    this["video_player"].IsOnScreen = true;
                    this["video_close"].IsOnScreen = true;
                    this["video_open"].IsOnScreen = false;
                }, true));

            Register("video_close", new MoveObject(
                root.Find("video_close").gameObject,
                root.parent.Find("video_close_position").gameObject,
                () =>
                {
                    this["video_player"].IsOnScreen = false;
                    this["video_close"].IsOnScreen = false;
                    this["video_open"].IsOnScreen = true;
                }, false).SetAppearType(VideoControls.ShowClose));

            Register("btn_setting", new MoveObject(
                root.Find("btn_setting").gameObject,
                null, () => { new SettingOpen(this).Open(); }, true));

            // 屏幕外位置标记在 Canvas 下，是当前面板的兄弟节点。
            Register("halfBody", new MoveObject(
                root.Find("半身像").gameObject,
                root.parent.Find("半身像_position").gameObject,
                false).SetAppearType(MoveObject.MoveTo));

            Register("text", new MoveObject(
                root.Find("文字衬底").gameObject,
                root.parent.Find("文字衬底_position").gameObject,
                false).SetAppearType(MoveObject.MoveTo));

            // 设置面板也直接登记，注册表不扫描层级或判断 Tag。
            Register("ui_setting", new MoveObject(
                root.Find("ui_setting").gameObject,
                root.parent.Find("ui_setting_position").gameObject, false));
            Register("video_player", new MoveObject(
                root.Find("video_player").gameObject,
                root.parent.Find("video_player_position").gameObject, false)
                .SetAppearType(VideoControls.ShowVideo));
            VideoControls.Setup(root);
            Register("MoveModeSetting",new MoveObject(
                root.Find("MoveModeSetting").gameObject,root.parent.Find("MoveModeSetting_position").gameObject, ()=>
                {
                    GameObject.Find("Mannagers").GetComponent<CameraController>().ChangeOrbitMode();
                },false));
            Register("IsBigSetting",new MoveObject(
                root.Find("IsBigSetting").gameObject,root.parent.Find("IsBigSetting_position").gameObject, ()=>
                {
                    GameObject.Find("Mannagers").GetComponent<CameraController>().SetISTovisionPosition();
                },false));
            Register("QuitSetting",new MoveObject(
                root.Find("QuitSetting").gameObject,root.parent.Find("QuitSetting_position").gameObject,
                () => { new SettingOpen(this).Close(); },false));
            Register("IsOpenChooseLight", new MoveObject(
                root.Find("IsOpenChooseLight").gameObject,
                root.parent.Find("IsOpenChooseLight_position").gameObject,
                () => GlowSelectionEffect.ToggleChooseLight(),
                false
                
            ));
            // 包含未激活物体，摄像机关闭时也能取得模型和位置标记。
            GameObject[] sceneObjects = UnityEngine.Object.FindObjectsByType<GameObject>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            GameObject cowboy = Array.Find(sceneObjects, obj => obj.name == "cowboy");
            GameObject cowboyPosition = Array.Find(sceneObjects, obj => obj.name == "cowboy_position");
            Register("cowboy", new MoveObject(
                cowboy,
                cowboyPosition,
                false).SetAppearType(MoveObject.MoveTo));
            RegisterSettingButton(root, "ResetCameraSetting", "镜头复原", 1, () =>
            {
                CameraController.Instance?.RestoreCameraView();
                new SettingOpen(this).Close();
            });
            RegisterSettingButton(root, "SensitivityAdd", "灵敏度 +", 2,
                () => CameraController.Instance?.ChangeSensitivity(0.1f));
            RegisterSettingButton(root, "SensitivitySub", "灵敏度 -", 3,
                () => CameraController.Instance?.ChangeSensitivity(-0.1f));

            var music = UnityEngine.Object.FindFirstObjectByType<SoudsBMannager>();
            if (music != null)
            {
                RegisterSettingButton(root, "MusicVolumeAdd", "背景音乐 +", 4,
                    () => music.ChangeVolume(0.05f));
                RegisterSettingButton(root, "MusicVolumeSub", "背景音乐 -", 5,
                    () => music.ChangeVolume(-0.05f));
            }
        }

        private void RegisterSettingButton(Transform root, string id, string caption, int row, Action onClick)
        {
            // Reuse authored objects when present; otherwise match the existing settings buttons.
            Transform template = root.Find("IsOpenChooseLight");
            if (template == null)
                template = root.Find("IsBigSetting");
            if (template == null)
                return;

            Transform button = root.Find(id);
            if (button == null)
            {
                GameObject buttonObject = UnityEngine.Object.Instantiate(
                    template.gameObject, root, false);
                buttonObject.name = id;
                button = buttonObject.transform;
                RectTransform rect = buttonObject.GetComponent<RectTransform>();
                RectTransform templateRect = template.GetComponent<RectTransform>();
                rect.anchoredPosition = templateRect.anchoredPosition
                    + Vector2.down * row * (templateRect.rect.height + 30f);
                buttonObject.GetComponent<Button>().onClick = new Button.ButtonClickedEvent();
            }

            button.gameObject.tag = SettingOpen.SettingsTag;
            Transform captionTemplate = root.Find("IsBigSetting");
            TMP_Text tmpStyle = captionTemplate != null
                ? captionTemplate.GetComponentInChildren<TMP_Text>(true) : null;
            Text textStyle = captionTemplate != null
                ? captionTemplate.GetComponentInChildren<Text>(true) : null;
            foreach (TMP_Text label in button.GetComponentsInChildren<TMP_Text>(true))
            {
                label.text = caption;
                label.color = Color.white;
                if (tmpStyle != null)
                {
                    label.font = tmpStyle.font;
                    label.fontSharedMaterial = tmpStyle.fontSharedMaterial;
                    label.fontSize = tmpStyle.fontSize;
                }
            }
            foreach (Text label in button.GetComponentsInChildren<Text>(true))
            {
                label.text = caption;
                label.color = Color.white;
                if (textStyle != null)
                {
                    label.font = textStyle.font;
                    label.fontSize = textStyle.fontSize;
                }
            }

            Transform hiddenPosition = root.parent.Find(id + "_position");
            if (hiddenPosition == null)
            {
                GameObject hidden = new GameObject(
                    id + "_position", typeof(RectTransform));
                hiddenPosition = hidden.transform;
                hiddenPosition.SetParent(root.parent, false);
                Transform templateHidden = root.parent.Find(template.name + "_position");
                hiddenPosition.position = templateHidden != null
                    ? templateHidden.position + Vector3.up * (80f * row)
                    : button.position + Vector3.left * 3000f;
            }

            Register(id, new MoveObject(button.gameObject, hiddenPosition.gameObject, onClick, false));
        }

        public void Register(string id, MoveObject item)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("注册 ID 不能为空。", nameof(id));
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            store.Objects.Add(id, item);
        }

        public bool TryGet(string id, out MoveObject item)
        {
            return store.Objects.TryGetValue(id, out item);
        }
    }
}
