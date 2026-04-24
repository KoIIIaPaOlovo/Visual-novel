using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueSystem : MonoBehaviour
{
    public static DialogueSystem instance;

    public ELEMENTS elements;

    [System.Serializable]
    public class ELEMENTS
    {
        public GameObject speechPanel;
        public TMP_Text speakerNameText;
        public TMP_Text speakerText;
    }

    public GameObject speechPanel { get { return elements.speechPanel; } }
    public TMP_Text speakerNameText { get { return elements.speakerNameText; } }
    public TMP_Text speakerText { get { return elements.speakerText; } }

    string targetSpeech = "";

    Coroutine speaking = null;
    public bool isSpeaking { get { return speaking != null; } }
    [HideInInspector]public bool isWaitingForInput = false;

    void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SayAdd(string speech, string speaker = "")
    {
        StopSpeaking();
        speakerText.text = targetSpeech;
        speaking = StartCoroutine(Speaking(speech, true, speaker));
    }

    public void Say(string speech, string speaker = "")
    {
        StopSpeaking();

        speakerText.text = targetSpeech;

        speaking = StartCoroutine(Speaking(speech, false, speaker));
    }

    public void StopSpeaking()
    {
        if (isSpeaking)
        {
            StopCoroutine(speaking);
        }
        speaking = null;
    }

    IEnumerator Speaking(string speech, bool additive, string speaker)
    {
        speechPanel.SetActive(true);
        speakerNameText.text = DetermineSpeaker(speaker);
        if (!additive)
        {
            speakerText.text = "";
            targetSpeech = speech;
        }
        else
        {
            targetSpeech = speakerText.text + speech;
        }
        isWaitingForInput = false;

        while(speakerText.text != targetSpeech)
        {
            speakerText.text += targetSpeech[speakerText.text.Length];
            yield return new WaitForEndOfFrame();
        }

        isWaitingForInput = true;

        while (isWaitingForInput)
        {
            yield return new WaitForEndOfFrame();
        }
        StopSpeaking();
    }

    string DetermineSpeaker(string speaker)
    {
        string retVal = speakerNameText.text;
        if (speaker != speakerNameText.text && speaker != "")
        {
            retVal = (speaker.ToLower().Contains("narrator")) ? "" : speaker;
            speakerText.text = "";
        }
        return retVal;
    }

    
}
