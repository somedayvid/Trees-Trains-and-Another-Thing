using UnityEngine;

public class DialogueTriggers : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public DialogueManager dm;
    public Dialogue intro;
    void Start()
    {
        PlayGameIntro();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGameIntro()
    {
        dm.AssignDialogueGroup(intro);
    }
}
