using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

public class HashNodeVisualizer : MonoBehaviour, IPointerClickHandler
{
    public SpriteRenderer nodeRenderer;
    public TextMeshProUGUI nodeText;

    private string key;
    private string value;
    private int index;

    public event Action<string, string> OnNodeClicked;

    public void SetNode(int index, string key, string value)
    {
        this.index = index;
        this.key = key;
        this.value = value;
        nodeText.text = $"[{index}]\nK: {key}\nV: {value}";
    }

    public void SetEmpty(int index)
    {
        this.index = index;
        this.key = null;
        this.value = null;
        nodeText.text = $"[{index}]\nEmpty";

        if (nodeRenderer != null)
        {
            nodeRenderer.color = new Color(0.7f, 0.7f, 0.7f, 0.5f);
        }
    }

    public void SetDeleted(int index)
    {
        this.index = index;
        this.key = null;
        this.value = null;
        nodeText.text = $"[{index}]\nDeleted";

        if (nodeRenderer != null)
        {
            nodeRenderer.color = new Color(1f, 0.5f, 0.5f, 0.5f);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!string.IsNullOrEmpty(key))
        {
            OnNodeClicked?.Invoke(key, value);
        }
    }

    public string GetKey()
    {
        return key;
    }

    public string GetValue()
    {
        return value;
    }
}
