using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class TMP_TextSelector_B : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public RectTransform TextPopup_Prefab_01;
    private RectTransform m_TextPopup_RectTransform;
    private TextMeshProUGUI m_TextPopup_TMPComponent;
    private TextMeshProUGUI m_TextMeshPro;
    private Canvas m_Canvas;
    private Camera m_Camera;
    private bool isHoveringObject;
    private int m_selectedWord = -1;
    private int m_selectedLink = -1;
    private int m_lastIndex = -1;

    void Awake()
    {
        m_TextMeshPro = gameObject.GetComponent<TextMeshProUGUI>();
        m_Canvas = gameObject.GetComponentInParent<Canvas>();

        // Instantiate popup
        m_TextPopup_RectTransform = Instantiate(TextPopup_Prefab_01);
        m_TextPopup_RectTransform.gameObject.SetActive(false);
        m_TextPopup_TMPComponent = m_TextPopup_RectTransform.GetComponentInChildren<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        TMP_TextEventHandler textEventHandler = GetComponent<TMP_TextEventHandler>();

        if (textEventHandler != null)
        {
            textEventHandler.onCharacterSelection.AddListener(OnCharacterSelection);
            textEventHandler.onWordSelection.AddListener(OnWordSelection);
            textEventHandler.onLinkSelection.AddListener(OnLinkSelection);
        }
    }

    void OnDisable()
    {
        TMP_TextEventHandler textEventHandler = GetComponent<TMP_TextEventHandler>();

        if (textEventHandler != null)
        {
            textEventHandler.onCharacterSelection.RemoveListener(OnCharacterSelection);
            textEventHandler.onWordSelection.RemoveListener(OnWordSelection);
            textEventHandler.onLinkSelection.RemoveListener(OnLinkSelection);
        }
    }

    void Update()
    {
        if (isHoveringObject)
        {
            Vector3 worldPoint;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(m_Canvas.transform as RectTransform, Input.mousePosition, m_Camera, out worldPoint);
            m_TextPopup_RectTransform.position = worldPoint;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        m_Camera = m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : m_Canvas.worldCamera;
        isHoveringObject = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHoveringObject = false;
        if (m_TextPopup_RectTransform != null)
            m_TextPopup_RectTransform.gameObject.SetActive(false);
    }

    void OnCharacterSelection(char c, int index)
    {
        if (index == m_lastIndex) return;
        m_lastIndex = index;

        TMP_TextInfo textInfo = m_TextMeshPro.textInfo;
        int materialIndex = textInfo.characterInfo[index].materialReferenceIndex;
        int vertexIndex = textInfo.characterInfo[index].vertexIndex;

        Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
        Vector4[] uvs0 = textInfo.meshInfo[materialIndex].uvs0; // ✅ Vector2[] → Vector4[] 변경
        Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;

        Vector3 bottomLeft = vertices[vertexIndex + 0];
        Vector3 topLeft = vertices[vertexIndex + 1];
        Vector3 topRight = vertices[vertexIndex + 2];
        Vector3 bottomRight = vertices[vertexIndex + 3];

        m_TextPopup_RectTransform.position = (bottomLeft + topRight) / 2;
        m_TextPopup_RectTransform.gameObject.SetActive(true);
        m_TextPopup_TMPComponent.text = "Character: " + c;
    }

    void OnWordSelection(string word, int firstCharacterIndex, int length)
    {
        m_TextPopup_TMPComponent.text = "Word: " + word;
        m_TextPopup_RectTransform.gameObject.SetActive(true);
    }

    void OnLinkSelection(string linkID, string linkText, int linkIndex)
    {
        m_TextPopup_TMPComponent.text = "Link: " + linkText;
        m_TextPopup_RectTransform.gameObject.SetActive(true);
    }
}
