using Services;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Input
{
    public interface IInputService : IService
    {
        Vector3 GetScreenMousePosition();
        public bool GetLeftMouseButtonDown();
    }
    public class StandaloneInputService : IInputService
    {
        private Camera _mainCamera;
        public Camera CameraMain
        {
            get
            {
                if(_mainCamera == null && Camera.main != null)
                    _mainCamera = Camera.main;
        
                return _mainCamera;
            }
        }

        public Vector3 GetScreenMousePosition() =>
            CameraMain ? UnityEngine.Input.mousePosition : Vector3.zero;
        public bool GetLeftMouseButtonDown() =>
            UnityEngine.Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject();
    }
}
