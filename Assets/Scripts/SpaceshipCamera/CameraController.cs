using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HedgehogTeam.EasyTouch;

public enum CameraType:byte
{
	None = 0,
	ThirdPerson = 1,
	FirstPerson = 2,
}

public class CameraParamStruct
{
	//摄像机围绕物体旋转时的欧拉角度Y.
	public float newMouseX = 0;
	//摄像机围绕物体旋转时的欧拉角度X.
	public float newMouseY = 0;
	//摄像机距离目标的初始距离.
	public float newStartDistance = 0;
	//摄像机距离目标的最终距离.
	public float newDistance = 0;
	//摄像机距离目标的最短距离.
	public float DistanceMin = 1f;	
	//摄像机距离目标的最长距离.
	public float DistanceMax = 6f;

    //摄像机Y方向上转动最低限制
    public float YLimitMin = 0f;
    //摄像机Y方向上转动最大限制
    public float YLimitMax = 80f;

    //摄像机X方向平滑值
    public float XSMooth = 0.01f;
    //摄像机Y方向平滑值
    public float YSMooth = 0.02f;

    public float DistanceSmooth = 0.4f;

	public CameraParamStruct(float mouseX,float mouseY,float startDis, float dis,float disMin,float disMax,float yLimitMin = -40f,float yLimitMax = 80f,
        float xSmooth = 0.01f,float ySmooth = 0.02f, float distanceSmooth = 0.005f)
	{
		newMouseX = mouseX;
		newMouseY = mouseY;
		newStartDistance = startDis;
		newDistance = dis;
		DistanceMin = disMin;
		DistanceMax = disMax;

        YLimitMin = yLimitMin;
        YLimitMax = yLimitMax;

        XSMooth = xSmooth;
        YSMooth = ySmooth;

        DistanceSmooth = distanceSmooth;
	}
}

public class CameraController : MonoBehaviour
{
	private static CameraController _instance = null;
	public static CameraController Instance
	{
		get
		{
			return _instance;
		}
	}

	private int _maskForARCameraIgnore;
	void Awake()
	{
		_instance = this;
		//_maskForARCameraIgnore = LayerMask.NameToLayer(LayerMaskEnum.ARCameraIgnore.ToString());
		_maskForARCameraIgnore = LayerMask.NameToLayer("Water");
		_maskForARCameraIgnore = 1 << _maskForARCameraIgnore;
		BindCowboy();
	}

	void Start()
	{
		// Camera uiCamera = UiController.Instance.d2Camera;
		// if(uiCamera != null)
		// {
		// 	//启动NGUI模式
		// 	EasyTouch.instance.enabledNGuiMode = true;
		// 	//把NGUI摄像机加入过滤队列
		// 	if(!EasyTouch.instance.nGUICameras.Contains(uiCamera))
		// 	{
		// 		EasyTouch.instance.nGUICameras.Add(uiCamera);
		// 	}
		// 	//设置需要过滤的UI层
		// 	EasyTouch.instance.nGUILayers = (1 << LayerMask.NameToLayer("UI"));
		// }
		currentCameraType = CameraType.ThirdPerson;
	}


	/*******************************   以下为第三人称摄像机部分代码   ********************************/
	public TP_Camera tpCameraScript;
	//锁定无人机镜头旋转和缩放功能.
	public bool isRotateAndScaleScreenLock = false;
	public bool orbitMode = false; // false: pan; true: orbit

	private CapsuleCollider cowboyCollider;
	[SerializeField, Min(0f)] private float cowboyRotationSpeed = 0.4f;
	private int cowboyFingerIndex = -1;
	private int lastCowboyRotationFrame = -1;
	

	private Transform _camTransform = null;
	public Transform cameraRotateTarget;
	private float _camDragSpeed = 4f;
	private bool _isNowSwiping = false;
	private const float _thresholdValue = 0.05f;
	private float _lastDeltaX = 0;
	private float _lastDeltaY = 0;
	private const float _minDeltaX = -30;
	private const float _maxDeltaX = 30;

	public Camera fpCamera;

	public void ChangeOrbitMode()
	{
		orbitMode=!orbitMode;
	}

	public void SetMainCamera(Transform cameraTrans)
	{
		_camTransform = cameraTrans;
	}

	public CameraType currentCameraType = CameraType.None;

	// 包含未激活物体，摄像机尚未启用时也能绑定场景中的牛仔。
	private void BindCowboy()
	{
		foreach (CapsuleCollider collider in
			UnityEngine.Object.FindObjectsByType<CapsuleCollider>(
				FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			if (collider.gameObject.name == "cowboy")
			{
				cowboyCollider = collider;
				return;
			}
		}
	}

	// 只检测指定胶囊，不受飞船的 Water 层过滤影响。
	private bool HitsCowboy(Gesture gesture)
	{
		if (cowboyCollider == null || !cowboyCollider.enabled
			|| !cowboyCollider.gameObject.activeInHierarchy)
			return false;

		Camera viewCamera = currentCameraType == CameraType.FirstPerson
			? fpCamera : (tpCameraScript != null ? tpCameraScript.GetComponent<Camera>() : Camera.main);
		if (viewCamera == null || !viewCamera.isActiveAndEnabled)
			return false;

		Ray ray = viewCamera.ScreenPointToRay(gesture.position);
		return cowboyCollider.Raycast(ray, out RaycastHit hit, viewCamera.farClipPlane);
	}

	private void OnCowboyTouchStart(Gesture gesture)
	{
		if (cowboyFingerIndex != -1 || gesture.touchCount != 1
			|| isRotateAndScaleScreenLock || !HitsCowboy(gesture))
			return;

		cowboyFingerIndex = gesture.fingerIndex;
		lastCowboyRotationFrame = -1;
		_lastDeltaX = _lastDeltaY = 0f;
		ResetSwipingStatus();
		if (tpCameraScript != null)
			tpCameraScript.StopInertialAction();
	}

	private void RotateCowboy(Gesture gesture)
	{
		if (cowboyFingerIndex == -1 || gesture.fingerIndex != cowboyFingerIndex
			|| gesture.touchCount != 1 || isRotateAndScaleScreenLock
			|| cowboyCollider == null || !cowboyCollider.enabled
			|| !cowboyCollider.gameObject.activeInHierarchy)
			return;

		// EasyTouch 可能同一帧同时发送 Drag 和 Swipe，旋转只执行一次。
		if (lastCowboyRotationFrame == Time.frameCount)
			return;
		lastCowboyRotationFrame = Time.frameCount;
		cowboyCollider.transform.Rotate(Vector3.up,
			-gesture.deltaPosition.x * cowboyRotationSpeed, Space.Self);
	}

	private void OnCowboyTouchEnd(Gesture gesture)
	{
		if (gesture.fingerIndex == cowboyFingerIndex)
			ClearCowboyDrag();
	}

	private void ClearCowboyDrag()
	{
		cowboyFingerIndex = -1;
		lastCowboyRotationFrame = -1;
	}

	private float swipeSensitivity = 1f;

	public void ChangeSensitivity(float amount)
	{
		swipeSensitivity = Mathf.Clamp(swipeSensitivity + amount, 0.1f, 3f);
	}

	void HandleOn_Swipe (Gesture gesture)
	{
		// 按住牛仔时，滑动优先旋转模型，不再交给摄像机。
		if (cowboyFingerIndex != -1)
		{
			RotateCowboy(gesture);
			return;
		}

		//判断是否锁定镜头操作，或者点击屏幕是否点在UI层上.
		if(isRotateAndScaleScreenLock)// || UICamera.hoveredObject)
		{
			return;
		} 

		if(gesture.touchCount>1)
		{
			return;
		}

		if(gesture.actionTime>_thresholdValue)
		{
			_isNowSwiping = true;
			_lastDeltaX = gesture.deltaPosition.x;
			_lastDeltaY = gesture.deltaPosition.y;
			//限制玩家滑动的速度，不可太快.
			_lastDeltaX = Mathf.Clamp(_lastDeltaX,_minDeltaX,_maxDeltaX) * swipeSensitivity;
			_lastDeltaY = Mathf.Clamp(_lastDeltaY,_minDeltaX,_maxDeltaX) * swipeSensitivity;

			if(currentCameraType == CameraType.ThirdPerson)
			{
				if(tpCameraScript!=null)
				{
					if (orbitMode)
					{
						tpCameraScript.xDelta = _lastDeltaX;
						tpCameraScript.yDelta = _lastDeltaY;
					}
					else
					{
						tpCameraScript.Pan(new Vector2(_lastDeltaX, _lastDeltaY));
					}
				}
			}
			else
			{
				RotateBySelf(fpCamera,_lastDeltaX,-_lastDeltaY, -55f,55f);
			}
		}
	}

	//摄像机围绕自身旋转,eulerXLimit表示摄像机旋转的欧拉角度中的x的上下限.
	void RotateBySelf(Camera cam, float deltaX, float deltaY, float minEulerX, float maxEulerY)
	{
		float speed = 0.6f;
		deltaX *= speed;
		deltaY *= speed;
		float eulerX = 0;
		if(cam.transform.localEulerAngles.x>90)
		{
			//Unity会自动将负数的欧拉角度转换为正数的反向角度，如-30度转换为330度，这里为了处理方便，取消这种转换.
			eulerX = cam.transform.localEulerAngles.x-360+deltaY;
		}
		else
		{
			eulerX = cam.transform.localEulerAngles.x+deltaY;
		}

		eulerX = Mathf.Clamp(eulerX,minEulerX,maxEulerY);
		cam.transform.localEulerAngles = new Vector3(eulerX, 
			cam.transform.localEulerAngles.y+deltaX, 
			cam.transform.localEulerAngles.z);
	}

	void ResetSwipingStatus()
	{
		_isNowSwiping = false;
	}

	private void RotateHorizon(float deltaX)
	{
		_camTransform.RotateAround(cameraRotateTarget.position, Vector3.up, deltaX * _deltaSpeed);
	}

	private void RotateVerticle(float deltaY)
	{
		_camTransform.RotateAround(cameraRotateTarget.position, _camTransform.right, -deltaY * _deltaSpeed);
	}

	void SwipeEnd(Gesture gesture)
	{
		// 模型拖动结束不触发摄像机惯性；状态由 TouchUp 清理。
		if (cowboyFingerIndex != -1)
			return;

		if(gesture.touchCount>1)
			return;
		ResetSwipingStatus();
		if (!orbitMode && tpCameraScript != null && currentCameraType == CameraType.ThirdPerson)
		{
			tpCameraScript.StopInertialAction();
			_lastDeltaX = _lastDeltaY = 0;
			return;
		}
		if(tpCameraScript!=null && currentCameraType == CameraType.ThirdPerson)
		{
			if(Mathf.Abs(_lastDeltaX)>0 && Mathf.Abs(_lastDeltaY)>0)
			{
				tpCameraScript.StopInertialAction();
				tpCameraScript.StartInertialAction(_lastDeltaX,_lastDeltaY);
				_lastDeltaX = 0;
				_lastDeltaY = 0;
			}
		}
	}


	//启动easyTouch插件的事件监听.
	void OnEnable()
	{
		EasyTouch.On_TouchStart += OnCowboyTouchStart;
		EasyTouch.On_Drag += RotateCowboy;
		EasyTouch.On_TouchUp += OnCowboyTouchEnd;
		EasyTouch.On_Cancel += OnCowboyTouchEnd;
//		EasyTouch.On_SimpleTap += OnTouchStart;
		EasyTouch.On_Swipe += HandleOn_Swipe;
		EasyTouch.On_SwipeEnd += SwipeEnd;

		EasyTouch.On_TouchStart2Fingers += On_TouchStart2Fingers;
		EasyTouch.On_PinchIn += On_PinchIn;
		EasyTouch.On_PinchOut += On_PinchOut;
		EasyTouch.On_PinchEnd += On_PinchEnd;
		EasyTouch.On_Cancel2Fingers += On_Cancel2Fingers;
		EasyTouch.On_DoubleTap += EasyTouch_On_DoubleTap;
		EasyTouch.On_SimpleTap += EasyTouch_On_SimpleTap;
	}

	void EasyTouch_On_DoubleTap (Gesture gesture)
	{
//		Vuforia.CameraDevice.Instance.SetFocusMode(Vuforia.CameraDevice.FocusMode.FOCUS_MODE_CONTINUOUSAUTO);
//		AlertController.Instance.ShowAlert("相机自动对焦成功！");
	}

	//关闭easyTouch插件的事件监听.
	void OnDisable()
	{
//		EasyTouch.On_SimpleTap -= OnTouchStart;
		EasyTouch.On_Swipe -= HandleOn_Swipe;
		EasyTouch.On_SwipeEnd -= SwipeEnd;
		UnsubscribeEvent();
		EasyTouch.On_DoubleTap -= EasyTouch_On_DoubleTap;
		EasyTouch.On_SimpleTap -= EasyTouch_On_SimpleTap;
	}

	//关闭easyTouch插件的事件监听.
	public void DestroyMe()
	{
//		EasyTouch.On_SimpleTap -= OnTouchStart;
		EasyTouch.On_Swipe -= HandleOn_Swipe;
		EasyTouch.On_SwipeEnd -= SwipeEnd;
		UnsubscribeEvent();
		EasyTouch.On_DoubleTap -= EasyTouch_On_DoubleTap;
		EasyTouch.On_SimpleTap -= EasyTouch_On_SimpleTap;
		//释放.
		EasyTouch.instance.enabledNGuiMode = false;
		EasyTouch.instance.nGUILayers =0;
		EasyTouch.instance.nGUICameras.Clear();
		_instance = null;
	}

	// Unsubscribe to events
	void UnsubscribeEvent()
	{
		EasyTouch.On_TouchStart -= OnCowboyTouchStart;
		EasyTouch.On_Drag -= RotateCowboy;
		EasyTouch.On_TouchUp -= OnCowboyTouchEnd;
		EasyTouch.On_Cancel -= OnCowboyTouchEnd;
		ClearCowboyDrag();
		EasyTouch.On_TouchStart2Fingers -= On_TouchStart2Fingers;
		EasyTouch.On_PinchIn -= On_PinchIn;
		EasyTouch.On_PinchOut -= On_PinchOut;
		EasyTouch.On_PinchEnd -= On_PinchEnd;
		EasyTouch.On_Cancel2Fingers -= On_Cancel2Fingers;
	}

	// At the 2 fingers touch beginning
	private void On_TouchStart2Fingers( Gesture gesture)
	{
		// 双指操作交回原来的缩放逻辑。
		ClearCowboyDrag();
		//		EasyTouch.SetEnableTwist(false);
		//		EasyTouch.SetEnablePinch(true);
		if(isRotateAndScaleScreenLock)
			return;
//		Debug.Log("On_TouchStart2Fingers");
		//		_isPinch = true;
	}

	// If the two finger gesture is finished
	private void On_Cancel2Fingers(Gesture gesture)
	{
		if(isRotateAndScaleScreenLock)
			return;
//		Debug.Log("On_Cancel2Fingers");
		//		CancelInvoke("PinchEnd");
		//		Invoke("PinchEnd",0.5f);
	}

	//	private bool _isPinch = false;
	private float _deltaSpeed = 0;
	// 放大.
	private void On_PinchIn(Gesture gesture)
	{
		if(isRotateAndScaleScreenLock || currentCameraType == CameraType.FirstPerson)
			return;
//		Debug.Log("On_PinchIn, gesture.deltaPinch is: "+gesture.deltaPinch);
		tpCameraScript.pinchDelta = -gesture.deltaPinch;
	}

	// 缩小.
	private void On_PinchOut(Gesture gesture)
	{
		if(isRotateAndScaleScreenLock || currentCameraType == CameraType.FirstPerson)
			return;
//		Debug.Log("OutOutOut, gesture.deltaPinch is: "+gesture.deltaPinch);
		tpCameraScript.pinchDelta = gesture.deltaPinch;
	}

	// At the pinch end
	private void On_PinchEnd(Gesture gesture)
	{
		if(isRotateAndScaleScreenLock)
			return;
		//EasyTouch.SetEnableTwist(true);
//		Debug.Log("On_PinchEnd");
		//		CancelInvoke("PinchEnd");
		//		Invoke("PinchEnd",0.5f);
	}

	/// <summary>
	/// 用于新手指引的锁定主基地场景的镜头旋转和缩放功能，isLock为true表示锁定，false表示解锁.
	/// </summary>
	/// <param name="isLock">If set to <c>true</c> is lock.</param>
	public void LockCameraRotateAndScale(bool isLock)
	{
		isRotateAndScaleScreenLock = isLock;
	}

	public void ChangeTarget(Transform newTar, ChangeTargetTypeEnum changeType = ChangeTargetTypeEnum.CameraGotoTargetPosition)
	{
		tpCameraScript.ChangeTarget(newTar,changeType);
	}

    public void ChangeTarget(Vector3 pos, ChangeTargetTypeEnum changeType = ChangeTargetTypeEnum.CameraGotoTargetPosition)
    {
        tpCameraScript.ChangeTarget(pos, changeType);
    }

	/// <summary>
	/// 重置相机的关键参数.
	/// </summary>
    public void RestoreCameraView()
    {
        if (tpCameraScript == null)
            return;

        _lastDeltaX = _lastDeltaY = 0f;
        _isNowSwiping = false;
        tpCameraScript.RestoreInitialView();
        SelectionController.Select(null);
        UIMannager.UI = false;
    }

	public void ResetCameraToNewParamSet(CameraParamStruct cps)
	{
		tpCameraScript.ResetToNewParamSet(cps);
	}

	private Ray _ray;
	private RaycastHit _hitInfo;  //射线命中的物体的信息.
	[SerializeField]
	private bool isTovisionPosition=false;

	public void SetISTovisionPosition()
	{
		isTovisionPosition = true;
		return;
	}
	void EasyTouch_On_SimpleTap(Gesture gesture)
	{
		// 单击牛仔不触发飞船零件选中或关闭说明。
		if (cowboyFingerIndex == gesture.fingerIndex || HitsCowboy(gesture))
			return;
		
		//如果主摄像机为空或未被激活，则不执行后续代码.
		if(Camera.main == null || !Camera.main.gameObject.activeInHierarchy)
		{
			return;
		}

		//获得点击时鼠标的坐标.
		Vector2 touchPos = gesture.position;
		//根据鼠标坐标和主摄像机的方向，生成一根射线对象.
		_ray = tpCameraScript.GetComponent<Camera>().ScreenPointToRay(new Vector3(touchPos.x,touchPos.y));
		//用物理类的Raycast函数，将射线发射出去，发射的距离是1000米.
		//Raycast函数的返回值如果为true，表示射线命中.
		if(Physics.Raycast(_ray,out _hitInfo,2000,_maskForARCameraIgnore)&&SpaceShipController.isChoosen)
		{
			
			//如果射线命中了某个宇宙飞船的零件，则让镜头看向它.
			//方法就是，让摄像机看向的目标(一个空物体)和该零件坐标一致.
			//_hitInfo是射线命中的物体的信息，通过collider属性可以找到.
			//命中物体身上的碰撞器，通过碰撞器可以找到这个被命中的物体.
			if (isTovisionPosition)
			{
				ChangeTarget(_hitInfo.collider.bounds.center);
			}

			//摄像机参数结构对象，该参数结构由6个核心参数组成，分别是：.
			//(1)当前特写镜头下，主摄像机的y方向的旋转角度.
			//(2)当前特写镜头下，主摄像机的x方向的旋转角度.
			//(3)(4)主摄像机初始和当前和目标的距离.
			//(5)(6)主摄像机和目标的最小距离和最大距离.
			CameraParamStruct cps = null;
			//判断被鼠标点中的物体的名字.
			
			SelectionController.Select(_hitInfo.collider.gameObject);

			switch (_hitInfo.collider.name)
			{
				case "shenghuocang":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(0.45f, 0.35f, -1.0f));
					break;

				case "fuwucang":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(1.0f, 0.45f, -0.2f));
					break;

				case "huocang":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(1.0f, 0.4f, -0.45f));
					break;

				case "jiashicang":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(0.5f, 0.35f, -1.0f));
					break;

				case "ranliaochuguan":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(1.0f, 0.45f, 0.2f));
					break;

				case "duijiekou":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(1.0f, 0.35f, -0.25f));
					break;

				case "hengjia":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(1.0f, 0.65f, -0.25f));
					break;

				case "huojianfadongji":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(0.65f, 0.35f, 1.0f));
					break;

				case "qizhacang_1":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(1.0f, 0.25f, -0.15f));
					break;

				case "qizhacang_2":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(-1.0f, 0.25f, -0.15f));
					break;

				case "taiyangnengdianchiban_1":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(0.15f, 0.25f, -1.0f));
					break;

				case "taiyangnengdianchiban_2":
					cps = CreatePartCameraParams(_hitInfo.collider, new Vector3(-0.15f, 0.25f, -1.0f));
					break;
			}
			if (cps != null && isTovisionPosition)
			{
				ResetCameraToNewParamSet(cps);
			}
		}
		else
		{
			SelectionController.Select(null);
			UIMannager.UI = false;
		}
	}


    // Fit the selected part at its current world scale, including AR target scaling.
    // viewOffset is expressed in the spacecraft parent's local axes.
    private CameraParamStruct CreatePartCameraParams(Collider part, Vector3 viewOffset)
    {
        Camera viewCamera = tpCameraScript.GetComponent<Camera>();
        Transform reference = part.transform.parent != null
            ? part.transform.parent
            : part.transform;
        Vector3 offset = reference.TransformDirection(viewOffset).normalized;
        Vector3 angles = Quaternion.LookRotation(-offset, Vector3.up).eulerAngles;
        float yaw = Mathf.DeltaAngle(0f, angles.y);
        float pitch = Mathf.DeltaAngle(0f, angles.x);

        // A bounding sphere fits even when the spacecraft is rotated or disassembled.
        float radius = Mathf.Max(part.bounds.extents.magnitude, 0.01f);
        float halfVerticalFov = viewCamera.fieldOfView * 0.5f * Mathf.Deg2Rad;
        float halfHorizontalFov = Mathf.Atan(
            Mathf.Tan(halfVerticalFov) * viewCamera.aspect);
        float halfFov = Mathf.Max(
            0.01f, Mathf.Min(halfVerticalFov, halfHorizontalFov));
        float distance = radius / Mathf.Sin(halfFov) * 1.2f;
        float minimumDistance = radius + viewCamera.nearClipPlane * 2f;
        distance = Mathf.Max(distance, minimumDistance);
        float maximumDistance = Mathf.Max(distance,
            Mathf.Min(distance * 4f, viewCamera.farClipPlane - radius));

        return new CameraParamStruct(
            yaw, pitch, distance, distance, minimumDistance, maximumDistance,
            -80f, 80f);
    }

	public float GetMouseX()
	{
		return tpCameraScript.GetMouseX();
	}

	public float GetMouseY()
	{
		return tpCameraScript.GetMouseY();
	}
}
