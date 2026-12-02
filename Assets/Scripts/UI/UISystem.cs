using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace PowerDefenceShooter
{
    public class UISystem : MonoBehaviour
    {
        public static UISystem m_Main;


        public UIData m_UIData;
        [HideInInspector]
        public List<GameObject> m_UIStack;
        [HideInInspector]
        public GameObject m_LastUI;
        [HideInInspector]
        public int m_LayerOrder = 0;
        public int m_MessageLayerOrder = 0;

        public string m_InitUI = "";

        public Vector2 m_GeneralCanvasSize = new Vector2(1600, 900);

        private void Awake()
        {
            Time.timeScale = 1f;
            m_Main = this;



            m_UIStack = new List<GameObject>();
            m_LayerOrder = 1;
            m_MessageLayerOrder = 100;
        }
        // Start is called before the first frame update
        void Start()
        {
            float ratio = (float)Screen.width / (float)Screen.height;
            m_GeneralCanvasSize = new Vector2(ratio * 900, 900);

            if (m_InitUI != "")
            {
                ShowUI(m_InitUI);
            }
        }

        // Update is called once per frame
        void Update()
        {

        }

        public static GameObject FindUIByName(string uiName)
        {
            foreach (GameObject uiObj in m_Main.m_UIData.m_UIPrefabs)
            {
                if (uiObj.name == uiName)
                {
                    return uiObj;
                }
            }
            return null;
        }

        public static GameObject FindOpenUIByName(string uiName)
        {
            for (int i = 0; i < m_Main.m_UIStack.Count; i++)
            {
                if (m_Main.m_UIStack[i].name == uiName)
                {
                    return m_Main.m_UIStack[i];
                }
            }
            return null;
        }
        public static GameObject ShowUI(string uiName)
        {
            GameObject uiprefab = FindUIByName(uiName);
            if (uiprefab != null)
            {
                GameObject uiObj = Instantiate(uiprefab);
                uiObj.transform.SetParent(m_Main.transform);
                uiObj.transform.localPosition = Vector3.zero;
                uiObj.name = uiName;
                m_Main.m_LastUI = uiObj;
                m_Main.m_UIStack.Add(uiObj);

                Canvas canvas = uiObj.GetComponentInChildren<Canvas>();
                if (canvas != null)
                {
                    canvas.sortingOrder = m_Main.m_LayerOrder;
                    m_Main.m_LayerOrder++;
                }

                return uiObj;
            }
            Debug.Log("UI not found : " + uiName);
            return null;
        }

        public static void RemoveUI(string uiName)
        {
            for (int i = 0; i < m_Main.m_UIStack.Count; i++)
            {
                if (m_Main.m_UIStack[i].name == uiName)
                {
                    // if (i == m_Main.m_UIStack.Count - 1)
                    // {
                    //     m_Main.m_LayerOrder--;
                    //     m_Main.m_LayerOrder = Mathf.Clamp(m_Main.m_LayerOrder, 0, 100);
                    // }
                    if (m_Main.m_LastUI == m_Main.m_UIStack[i])
                        m_Main.m_LastUI = null;
                    Destroy(m_Main.m_UIStack[i]);
                    m_Main.m_UIStack.RemoveAt(i);
                    i--;
                }
            }
        }

        public static void RemoveUI(GameObject uiObj)
        {
            for (int i = 0; i < m_Main.m_UIStack.Count; i++)
            {
                if (m_Main.m_UIStack[i] == uiObj)
                {

                    // if (i == m_Main.m_UIStack.Count - 1)
                    // {
                    //     m_Main.m_LayerOrder--;
                    //     m_Main.m_LayerOrder = Mathf.Clamp(m_Main.m_LayerOrder, 0, 100);
                    // }
                    if (m_Main.m_LastUI == m_Main.m_UIStack[i])
                        m_Main.m_LastUI = null;
                    Destroy(m_Main.m_UIStack[i]);
                    m_Main.m_UIStack.RemoveAt(i);
                    i--;
                }
            }
        }




        public static Image FindImage(GameObject parent, string targetName)
        {
            Image[] all = parent.GetComponentsInChildren<Image>(true);
            foreach (Image img in all)
            {
                if (img.gameObject.name == targetName)
                {
                    return img;
                }
            }

            return null;
        }

        public static Text FindText(GameObject parent, string targetName)
        {
            Text[] all = parent.GetComponentsInChildren<Text>(true);
            foreach (Text text in all)
            {
                if (text.gameObject.name == targetName)
                {
                    return text;
                }
            }
            return null;
        }



    }
}