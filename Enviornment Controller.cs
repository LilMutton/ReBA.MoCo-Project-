using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;
//By Keeghan Matthews & Mykaela Anne
public class EnvironmentController : MonoBehaviour
{
    [Header("Environment Roots")]
    public GameObject planeEnvironment;
    public GameObject forestEnvironment;
    public GameObject desertEnvironment;

    private KeywordRecognizer keywordRecognizer;
    private Dictionary<string, System.Action> actions;

    void Start()
    {
        // Keyword mapping
        actions = new Dictionary<string, System.Action>();
        actions.Add("plane", () => SwitchEnvironment("plane"));
        actions.Add("forest", () => SwitchEnvironment("forest"));
        actions.Add("desert", () => SwitchEnvironment("desert"));

        keywordRecognizer = new KeywordRecognizer(new List<string>(actions.Keys).ToArray());
        keywordRecognizer.OnPhraseRecognized += OnRecognized;
        keywordRecognizer.Start();

        // Make default plane environment visible
        planeEnvironment.SetActive(true);
        forestEnvironment.SetActive(false);
        desertEnvironment.SetActive(false);
    }

    private void OnRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log("Recognized: " + args.text);
        if (actions.ContainsKey(args.text))
        {
            actions[args.text].Invoke();
        }
    }

    private void SwitchEnvironment(string env)
    {
        // Deactivate all
        planeEnvironment.SetActive(false);
        forestEnvironment.SetActive(false);
        desertEnvironment.SetActive(false);

        // Activate chosen one
        switch (env)
        {
            case "plane":
                planeEnvironment.SetActive(true);
                break;
            case "forest":
                forestEnvironment.SetActive(true);
                break;
            case "desert":
                desertEnvironment.SetActive(true);
                break;
        }
    }

    private void OnDestroy()
    {
        if (keywordRecognizer != null && keywordRecognizer.IsRunning)
        {
            keywordRecognizer.OnPhraseRecognized -= OnRecognized;
            keywordRecognizer.Stop();
            keywordRecognizer.Dispose();
        }
    }
}
