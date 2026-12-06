using TMPro;
using UnityEngine;

public class ConsoleView : MonoBehaviour
{
    public static ConsoleView instance;
    [SerializeField] private GameObject logPrefab;
    [SerializeField] private Transform contentTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Print(string text)
    {
        GameObject log = logPrefab;
        log.GetComponentInChildren<TextMeshProUGUI>().text = $"Turn [{GameManager.instance.Turn}]: {text}";
        log = Instantiate(log, contentTransform);
        log.transform.SetAsFirstSibling();
    }
}
