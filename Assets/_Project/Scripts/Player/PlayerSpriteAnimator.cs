using UnityEngine;

namespace Farm.Player
{
    [RequireComponent(typeof(SpriteRenderer), typeof(PlayerMovement))]
    public class PlayerSpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite[] walkDown;
        [SerializeField] private Sprite[] walkUp;
        [SerializeField] private Sprite[] walkSide;
        [SerializeField] private bool sideFacesLeft;
        [SerializeField, Min(1f)] private float framesPerSecond = 8f;

        private SpriteRenderer sr;
        private PlayerMovement movement;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            Vector2 f = movement.Facing;
            Sprite[] frames;

            if (Mathf.Abs(f.x) > Mathf.Abs(f.y))
            {
                frames = walkSide;
                sr.flipX = sideFacesLeft ? f.x > 0f : f.x < 0f;
            }
            else
            {
                frames = f.y > 0f ? walkUp : walkDown;
                sr.flipX = false;
            }

            if (frames == null || frames.Length == 0) return;

            int index = movement.IsMoving
                ? (int)(Time.time * framesPerSecond) % frames.Length
                : 0;
            sr.sprite = frames[index];
        }
    }
}