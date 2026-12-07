using UnityEngine;

public class DialogueTriggers : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueManager dm;
    public Dialogue ending;
    public Dialogue intro;

    public void PlayGameIntro()
    {
        dm.AssignDialogueGroup(intro);
    }

    public void PlayGameEnding()
    {
        dm.AssignDialogueGroup(ending);
    }
}
