using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PowerDefenceShooter
{
    public class CanvasSizeFix : MonoBehaviour
    {

        // Use this for initialization

        void Awake()
        {
            RectTransform r = gameObject.GetComponent<RectTransform>();
            float ratio = (float)Screen.width / (float)Screen.height;
            r.sizeDelta = new Vector2(ratio * 900, 900);
        }

    }
}