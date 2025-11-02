using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public enum HashTableType
{
    OpenAddressing,
    Chaining,
    Simple
}

public class HashTableVisualizer : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField keyInputField;
    public TMP_InputField valueInputField;
    public Button addButton;
    public Button removeButton;
    public Button clearButton;
    public TMP_Dropdown hashTableTypeDropdown;
    public TMP_Dropdown probingStrategyDropdown;

    [Header("Visualization")]
    public GameObject nodePrefab;
    public Transform visualizationContainer;
    public float horizontalSpacing = 2.0f;
    public float verticalSpacing = 2.0f;

    private HashTableType currentType = HashTableType.OpenAddressing;
    private OpenAddressingHashTable<string, string> openAddressingTable;
    private ChaningHashTable<string, string> chainingTable;
    private SimpleHashTable<string, string> simpleTable;

    private string selectedKey;
    private string selectedValue;

    private List<HashNodeVisualizer> nodeVisualizers = new List<HashNodeVisualizer>();

    void Start()
    {
        // Initialize with OpenAddressing as default
        InitializeHashTable(HashTableType.OpenAddressing);

        // Setup UI listeners
        addButton.onClick.AddListener(OnAddButtonClicked);
        removeButton.onClick.AddListener(OnRemoveButtonClicked);
        clearButton.onClick.AddListener(OnClearButtonClicked);
        hashTableTypeDropdown.onValueChanged.AddListener(OnHashTableTypeChanged);
        probingStrategyDropdown.onValueChanged.AddListener(OnProbingStrategyChanged);

        // Set dropdown to OpenAddressing (value 0) and Linear probing (value 0)
        hashTableTypeDropdown.value = 0;
        hashTableTypeDropdown.RefreshShownValue();
        probingStrategyDropdown.value = 0;
        probingStrategyDropdown.RefreshShownValue();

        // Initial visualization
        VisualizeHashTable();
    }

    private void InitializeHashTable(HashTableType type)
    {
        currentType = type;

        switch (type)
        {
            case HashTableType.OpenAddressing:
                ProbingStrategy strategy = GetCurrentProbingStrategy();
                openAddressingTable = new OpenAddressingHashTable<string, string>(strategy);
                break;
            case HashTableType.Chaining:
                chainingTable = new ChaningHashTable<string, string>();
                break;
            case HashTableType.Simple:
                simpleTable = new SimpleHashTable<string, string>();
                break;
        }
    }

    private ProbingStrategy GetCurrentProbingStrategy()
    {
        if (probingStrategyDropdown == null)
            return ProbingStrategy.Linear;

        switch (probingStrategyDropdown.value)
        {
            case 0: return ProbingStrategy.Linear;
            case 1: return ProbingStrategy.Quadratic;
            case 2: return ProbingStrategy.DoubleHash;
            default: return ProbingStrategy.Linear;
        }
    }

    private void OnAddButtonClicked()
    {
        string key = keyInputField.text;
        string value = valueInputField.text;

        if (string.IsNullOrEmpty(key))
        {
            Debug.LogWarning("Key cannot be empty!");
            return;
        }

        try
        {
            switch (currentType)
            {
                case HashTableType.OpenAddressing:
                    if (openAddressingTable.ContainsKey(key))
                    {
                        Debug.LogWarning($"Key '{key}' already exists!");
                        return;
                    }
                    openAddressingTable.Add(key, value);
                    break;
                case HashTableType.Chaining:
                    if (chainingTable.ContainsKey(key))
                    {
                        Debug.LogWarning($"Key '{key}' already exists!");
                        return;
                    }
                    chainingTable.Add(key, value);
                    break;
                case HashTableType.Simple:
                    if (simpleTable.ContainsKey(key))
                    {
                        Debug.LogWarning($"Key '{key}' already exists!");
                        return;
                    }
                    simpleTable.Add(key, value);
                    break;
            }

            Debug.Log($"Added: Key='{key}', Value='{value}'");
            VisualizeHashTable();

            // Clear input fields after successful add
            keyInputField.text = "";
            valueInputField.text = "";
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to add: {e.Message}");
        }
    }

    private void OnRemoveButtonClicked()
    {
        if (string.IsNullOrEmpty(selectedKey))
        {
            string key = keyInputField.text;
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("Please select a node or enter a key to remove!");
                return;
            }
            selectedKey = key;
        }

        try
        {
            bool removed = false;
            switch (currentType)
            {
                case HashTableType.OpenAddressing:
                    removed = openAddressingTable.Remove(selectedKey);
                    break;
                case HashTableType.Chaining:
                    removed = chainingTable.Remove(selectedKey);
                    break;
                case HashTableType.Simple:
                    removed = simpleTable.Remove(selectedKey);
                    break;
            }

            if (removed)
            {
                Debug.Log($"Removed: Key='{selectedKey}'");
                selectedKey = null;
                selectedValue = null;
                keyInputField.text = "";
                valueInputField.text = "";
                VisualizeHashTable();
            }
            else
            {
                Debug.LogWarning($"Key '{selectedKey}' not found!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to remove: {e.Message}");
        }
    }

    private void OnClearButtonClicked()
    {
        switch (currentType)
        {
            case HashTableType.OpenAddressing:
                openAddressingTable.Clear();
                break;
            case HashTableType.Chaining:
                chainingTable.Clear();
                break;
            case HashTableType.Simple:
                simpleTable.Clear();
                break;
        }

        selectedKey = null;
        selectedValue = null;
        keyInputField.text = "";
        valueInputField.text = "";

        Debug.Log("Hash table cleared!");
        VisualizeHashTable();
    }

    private void OnHashTableTypeChanged(int index)
    {
        HashTableType newType = (HashTableType)index;
        InitializeHashTable(newType);

        selectedKey = null;
        selectedValue = null;
        keyInputField.text = "";
        valueInputField.text = "";

        Debug.Log($"Changed hash table type to: {newType}");
        VisualizeHashTable();
    }

    private void OnProbingStrategyChanged(int index)
    {
        // Only reinitialize if current type is OpenAddressing
        if (currentType == HashTableType.OpenAddressing)
        {
            ProbingStrategy strategy = GetCurrentProbingStrategy();
            openAddressingTable = new OpenAddressingHashTable<string, string>(strategy);

            selectedKey = null;
            selectedValue = null;
            keyInputField.text = "";
            valueInputField.text = "";

            Debug.Log($"Changed probing strategy to: {strategy}");
            VisualizeHashTable();
        }
    }

    private void OnNodeClicked(string key, string value)
    {
        selectedKey = key;
        selectedValue = value;
        keyInputField.text = key;
        valueInputField.text = value;
        Debug.Log($"Node selected: Key='{key}', Value='{value}'");
    }

    private void ClearVisualization()
    {
        foreach (var visualizer in nodeVisualizers)
        {
            if (visualizer != null)
            {
                Destroy(visualizer.gameObject);
            }
        }
        nodeVisualizers.Clear();
    }

    private void VisualizeHashTable()
    {
        ClearVisualization();

        switch (currentType)
        {
            case HashTableType.OpenAddressing:
                VisualizeOpenAddressing();
                break;
            case HashTableType.Chaining:
                VisualizeChaining();
                break;
            case HashTableType.Simple:
                VisualizeSimple();
                break;
        }
    }

    private void VisualizeOpenAddressing()
    {
        if (openAddressingTable == null) return;

        // Use reflection to access private fields
        var tableField = typeof(OpenAddressingHashTable<string, string>).GetField("table", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var occupiedField = typeof(OpenAddressingHashTable<string, string>).GetField("occupied", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var deletedField = typeof(OpenAddressingHashTable<string, string>).GetField("deleted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var sizeField = typeof(OpenAddressingHashTable<string, string>).GetField("size", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var table = tableField.GetValue(openAddressingTable) as KeyValuePair<string, string>[];
        var occupied = occupiedField.GetValue(openAddressingTable) as bool[];
        var deleted = deletedField.GetValue(openAddressingTable) as bool[];
        int size = (int)sizeField.GetValue(openAddressingTable);

        int columns = Mathf.CeilToInt(Mathf.Sqrt(size));
        int rows = Mathf.CeilToInt((float)size / columns);

        for (int i = 0; i < size; i++)
        {
            int row = i / columns;
            int col = i % columns;

            Vector3 position = new Vector3(col * horizontalSpacing, -row * verticalSpacing, 0);
            GameObject nodeObj = Instantiate(nodePrefab, position, Quaternion.identity, visualizationContainer);
            HashNodeVisualizer visualizer = nodeObj.GetComponent<HashNodeVisualizer>();

            if (visualizer != null)
            {
                if (occupied[i] && !deleted[i])
                {
                    var kvp = table[i];
                    visualizer.SetNode(i, kvp.Key, kvp.Value);
                    visualizer.OnNodeClicked += OnNodeClicked;
                }
                else if (deleted[i])
                {
                    visualizer.SetDeleted(i);
                }
                else
                {
                    visualizer.SetEmpty(i);
                }

                nodeVisualizers.Add(visualizer);
            }
        }
    }

    private void VisualizeChaining()
    {
        if (chainingTable == null) return;

        // Use reflection to access private fields
        var bucketsField = typeof(ChaningHashTable<string, string>).GetField("buckets", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var sizeField = typeof(ChaningHashTable<string, string>).GetField("size", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var buckets = bucketsField.GetValue(chainingTable) as LinkedList<KeyValuePair<string, string>>[];
        int size = (int)sizeField.GetValue(chainingTable);

        int columns = Mathf.CeilToInt(Mathf.Sqrt(size));
        int rows = Mathf.CeilToInt((float)size / columns);

        for (int i = 0; i < size; i++)
        {
            int row = i / columns;
            int col = i % columns;

            Vector3 position = new Vector3(col * horizontalSpacing, -row * verticalSpacing, 0);

            if (buckets[i] != null && buckets[i].Count > 0)
            {
                int chainIndex = 0;
                foreach (var kvp in buckets[i])
                {
                    Vector3 chainPosition = position + new Vector3(chainIndex * 0.5f, 0, 0);
                    GameObject nodeObj = Instantiate(nodePrefab, chainPosition, Quaternion.identity, visualizationContainer);
                    HashNodeVisualizer visualizer = nodeObj.GetComponent<HashNodeVisualizer>();

                    if (visualizer != null)
                    {
                        visualizer.SetNode(i, kvp.Key, kvp.Value);
                        visualizer.OnNodeClicked += OnNodeClicked;
                        nodeVisualizers.Add(visualizer);
                    }
                    chainIndex++;
                }
            }
            else
            {
                GameObject nodeObj = Instantiate(nodePrefab, position, Quaternion.identity, visualizationContainer);
                HashNodeVisualizer visualizer = nodeObj.GetComponent<HashNodeVisualizer>();

                if (visualizer != null)
                {
                    visualizer.SetEmpty(i);
                    nodeVisualizers.Add(visualizer);
                }
            }
        }
    }

    private void VisualizeSimple()
    {
        if (simpleTable == null) return;

        // Use reflection to access private fields
        var tableField = typeof(SimpleHashTable<string, string>).GetField("table", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var occupiedField = typeof(SimpleHashTable<string, string>).GetField("occupied", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var sizeField = typeof(SimpleHashTable<string, string>).GetField("size", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var table = tableField.GetValue(simpleTable) as KeyValuePair<string, string>[];
        var occupied = occupiedField.GetValue(simpleTable) as bool[];
        int size = (int)sizeField.GetValue(simpleTable);

        int columns = Mathf.CeilToInt(Mathf.Sqrt(size));
        int rows = Mathf.CeilToInt((float)size / columns);

        for (int i = 0; i < size; i++)
        {
            int row = i / columns;
            int col = i % columns;

            Vector3 position = new Vector3(col * horizontalSpacing, -row * verticalSpacing, 0);
            GameObject nodeObj = Instantiate(nodePrefab, position, Quaternion.identity, visualizationContainer);
            HashNodeVisualizer visualizer = nodeObj.GetComponent<HashNodeVisualizer>();

            if (visualizer != null)
            {
                if (occupied[i])
                {
                    var kvp = table[i];
                    visualizer.SetNode(i, kvp.Key, kvp.Value);
                    visualizer.OnNodeClicked += OnNodeClicked;
                }
                else
                {
                    visualizer.SetEmpty(i);
                }

                nodeVisualizers.Add(visualizer);
            }
        }
    }
}
