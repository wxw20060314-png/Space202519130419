using System;
using UnityEngine;
using UnityEngine.UI;

namespace myscripts.ui
{
    public class MoveObject
    {
        private readonly GameObject obj;
        private readonly GameObject to_positon_obj;
        private readonly Vector3 positon_pos;

        // 保存登场方式；为空时默认直接定位。
        private Action<GameObject, Vector3> appear=SetPosition;
        private bool lastState;

        public GameObject Obj => obj;
        public bool IsOnScreen { get; set; }

        public MoveObject(GameObject obj, GameObject target)
            : this(obj, target, null, false) { }

        public MoveObject(GameObject obj, GameObject target, Action callback)
            : this(obj, target, callback, false) { }

        public MoveObject(GameObject obj, GameObject target, bool isOnScreen)
            : this(obj, target, null, isOnScreen) { }

        public MoveObject(GameObject obj, GameObject target,
            Action callback, bool isOnScreen)
        {
            this.obj = obj;
            to_positon_obj = target;
            positon_pos = obj.transform.position;
            IsOnScreen = isOnScreen;

            if (callback != null &&
                obj.TryGetComponent<Button>(out Button button))
            {
                button.onClick.AddListener(() => callback());
            }
        }

        // 构建器：仅保存指定的登场函数。
        public MoveObject SetAppearType(Action<GameObject, Vector3> action)
        {
            appear = action;
            return this;
        }

        public static void SetPosition(GameObject obj, Vector3 position)
        {
            obj.transform.position = position;
        }

        public static void MoveTo(GameObject obj, Vector3 position)
        {
            iTween.MoveTo(obj, iTween.Hash(
                "position", position,
                "time", 0.8f,
                "easetype", iTween.EaseType.easeInOutSine));
        }

        public void RenderOnScreen()
        {   
            if (obj != null && IsOnScreen != lastState)
            {
                iTween.Stop(obj, "move");
                if (!IsOnScreen)
                {
                    GetHide();
                }
                if (IsOnScreen)
                {
                    if (appear != null && to_positon_obj != null)
                    {
                        appear(Obj, positon_pos);
                    }
                }
            }
            lastState = IsOnScreen;

            // 其他需要执行的逻辑可以继续放这里。
        }
        private void GetHide()
        {
            obj.transform.position = to_positon_obj.transform.position;
        }
        public void StartDo()
        {
            if (this.IsOnScreen == false)
            {
                this.obj.transform.position = to_positon_obj.transform.position;
                this.obj.SetActive(false);
            }
            else
            {
                this.obj.transform.position = positon_pos;
                this.obj.SetActive(true);
            }
        }
    }
}
