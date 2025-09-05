using UnityEngine;
using Unity.Cinemachine;

namespace Client.Camera
{
    public class CameraFollow : MonoBehaviour
    {
        public CinemachineCamera virtualCamera;

        public Transform lookAt;
        public void SetLookAt()
        {
            virtualCamera.LookAt = lookAt;

            GameObject hardLookObj = new GameObject("CM HardLookAt");

            hardLookObj.transform.SetParent(virtualCamera.transform, false);
            hardLookObj.AddComponent<CinemachineHardLookAt>();
        }
    }
}