using System.Linq;
using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

using DG.Tweening;
using Lucerna.Common.Singletons;
using System.Runtime.InteropServices;

namespace Lucerna.Managers
{
	public class CameraManager : Singleton<CameraManager> 
	{
		// VARIABLES
        [SerializeField] private CinemachineCamera defaultCamera;
		[SerializeField] private CinemachineCamera[] allCameras;
		[SerializeField] private CinemachineCamera[] playerCameras;

        public CinemachineCamera CurrentActiveCamera { get; private set; } = null;

        public float DefaultCameraDefaultFOV { get; private set; }
        //public float DefaultCameraCurrentFOV => CurrentActiveCamera.m_Lens.FieldOfView;

        // EXECUTION FUNCTIONS
        protected override void Awake()
        {
            base.Awake();

            if (playerCameras.Length > 0)
            {
                CurrentActiveCamera = playerCameras[0];
            }
        }

        // METHODS
        public void ChangeCameraPriority(int cameraIndex, int priority)
        {
			allCameras[cameraIndex].Priority = priority;
        }

        public CinemachineCamera GetCamera(int index)
        {
            return allCameras[index];
        }

        public CinemachineCamera GetCamera(string cameraName)
        {
            return allCameras.Where(camera => camera.name == cameraName).FirstOrDefault();
        }

        public void SetActiveCamera(int cameraIndex)
        {
            if (CurrentActiveCamera != null)
            {
                CurrentActiveCamera.Priority = 0;
            }

            CurrentActiveCamera = allCameras[cameraIndex];

			CurrentActiveCamera.Priority = 1;
        }

        public void SetActiveCamera(CinemachineCamera camera)
        {
            if (CurrentActiveCamera != null)
            {
                CurrentActiveCamera.Priority = 0;
            }
            
            if (camera != null)
            {
                CurrentActiveCamera = camera;
            }
            else
            {
                CurrentActiveCamera = defaultCamera;
            }

            CurrentActiveCamera.Priority = 1;
        }

        public void SetActiveCamera(string cameraName)
        {
            SetActiveCamera(GetCamera(cameraName));
        }

        public void SetCameraAim(Transform aimTarget)
        {
            CurrentActiveCamera.LookAt = aimTarget;
        }

        public void SetDefaultCamera(CinemachineCamera newDefault)
        {
            defaultCamera = newDefault;
            //DefaultCameraDefaultFOV = defaultCamera.m_Lens.FieldOfView;
        }

        public void SetFOV(float newFov)
        {
            //CurrentActiveCamera.m_Lens.FieldOfView = newFov;
        }

        public void ShakeCamera(float duration, float amplitude = 1, float frequency = 1f, bool smooth = true)
        {
            StartCoroutine(ShakeCameraCoroutine(duration, amplitude, frequency, smooth));
        }

        public void SetFollow(Transform target)
        {
            foreach (var cam in playerCameras)
            {
                cam.Follow = target;
            }
        }

        private IEnumerator ShakeCameraCoroutine(float duration, float amplitude = 1, float frequency = 1f, bool smooth = true)
        {
            CinemachineBasicMultiChannelPerlin perlin = CurrentActiveCamera.GetCinemachineComponent(CinemachineCore.Stage.Noise) as CinemachineBasicMultiChannelPerlin;

            float transitionDuration = smooth ? duration / 4f : 0f;

            DOVirtual.Float(0f, amplitude, transitionDuration, result =>
            {
                perlin.AmplitudeGain = result;
            });

            DOVirtual.Float(0f, frequency, transitionDuration, result =>
            {
                perlin.FrequencyGain = result;
            });

            yield return new WaitForSeconds(duration);

            DOVirtual.Float(amplitude, 0f, transitionDuration, result =>
            {
                perlin.AmplitudeGain = result;
            });

            DOVirtual.Float(frequency, 0f, transitionDuration, result =>
            {
                perlin.FrequencyGain = result;
            });

            yield break;
        }
    }
}