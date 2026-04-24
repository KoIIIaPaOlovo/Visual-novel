using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueSystemTest : MonoBehaviour
{
    DialogueSystem dialogue;

    int index = 0;

    public string[] s = new string[]
    {
        "Привет, пукля!!!!))))!!!))):Петьк",
        "Эээээээй!!!!!!!!!!!!!!!!!!!!!!!!!!!!:Настьк",
        "Не называй меня так... ",
        "... семпай >_<",
        "Может йопта кремпай? Что за фигня...: Петьк",
        "Ладно, тогда будешь пердулькой",
        "~~~~И жили они долго и счастливо~~~~:narrator"
    };

    // Start is called before the first frame update
    void Start()
    {
        dialogue = DialogueSystem.instance;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!dialogue.isSpeaking || dialogue.isWaitingForInput)
            {
                if (index >= s.Length)
                {
                    return;
                }
                Say(s[index]);
                index++;
            }
        }
    }

    void Say(string s)
    {
        string[] parts = s.Split(':');
        string speech = parts[0];
        string speaker = (parts.Length >=2) ? parts[1] : "";
        dialogue.SayAdd(speech, speaker);
    }

}
