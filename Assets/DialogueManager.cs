using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
public class DialogueManager : MonoBehaviour
{
    private Dialogue dialogueObject;
    private int lineIndex;
    private float charTime;
    private float defaultCharTime = 0.1f;
    private int charIndex = -1;
    private bool waitForPlayerInput = false;

    public TextMeshProUGUI dialogObj;

    public void Update()
    {
        if (waitForPlayerInput && Input.anyKeyDown)
        {
            waitForPlayerInput = false;
            lineIndex++;
            if (lineIndex < dialogueObject.dialogueList.Count)
            {
                SetLine(dialogueObject.dialogueList[lineIndex]);
            }
            else
            {
                dialogObj.gameObject.SetActive(false);
                print("dialogue finished!");
            }
        }
    }

    public void AssignDialogueGroup(Dialogue d)
    {
        dialogueObject = d;
        lineIndex = 0;
        dialogObj.gameObject.SetActive(true);
        SetLine(dialogueObject.dialogueList[lineIndex]);
    }

    public void SetLine(string line)
    {
        dialogObj.text = line;
        dialogObj.maxVisibleCharacters = 0;
        charIndex = -1;
        StartCoroutine("TypeChar");
    }

    public IEnumerator TypeChar()
    {
        charIndex++;
        if(charIndex >= dialogObj.text.Length)
        {
            waitForPlayerInput = true;
            yield return null;
        }
        else
        {
            switch (dialogObj.text[charIndex])
            {
                case '.':
                    charTime = 0.25f;
                    break;
                default:
                    charTime = defaultCharTime;
                    break;
            }
            if(charIndex == dialogObj.text.Length - 1) { charTime = 0; }
            yield return new WaitForSeconds(charTime);
            dialogObj.maxVisibleCharacters = charIndex + 1;
            StartCoroutine("TypeChar");
        }
    }
}
