using UnityEngine;

namespace Carp {
    public class LockIcon : MonoBehaviour
    {
        private Transform parentTransform;
        [SerializeField]
        private Sprite lockedSprite;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            parentTransform = gameObject.transform.parent;
        }

        // Update is called once per frame
        void Update()
        {
            if (parentTransform == null) {
                return;
            }

            Door parentDoor = parentTransform.gameObject.GetComponent<Door>();
            if (parentDoor.isLocked) {
                GetComponent<SpriteRenderer>().sprite = lockedSprite;
            } else {
                GetComponent<SpriteRenderer>().sprite = null;
            }
        }
    }
}
