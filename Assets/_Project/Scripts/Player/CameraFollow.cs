using UnityEngine;

namespace Farm.Player
{
    /// <summary>Camera bám theo mục tiêu một cách mượt mà.</summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float smoothTime = 0.15f;

        private Vector3 velocity;

        // LateUpdate: chạy sau khi nhân vật đã di chuyển xong, tránh bị giật hình.
        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 goal = new Vector3(target.position.x, target.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
        }
    }
}