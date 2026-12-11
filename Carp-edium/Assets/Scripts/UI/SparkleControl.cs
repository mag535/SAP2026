using UnityEngine;

namespace Carp {
    public class SparkleControl : MonoBehaviour
    {
        private Transform parentTransform;
        private SpriteRenderer sr;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            parentTransform = gameObject.transform.parent;
            sr = GetComponent<SpriteRenderer>();
        }

        // Update is called once per frame
        void Update()
        {
            if (parentTransform == null) {
                return;
            }

            Gate parentGate = parentTransform.gameObject.GetComponent<Gate>();
            if (parentGate.isLocked) {
                sr.enabled = false;
            } else {
                sr.enabled = true;
            }
        }
    }
}
