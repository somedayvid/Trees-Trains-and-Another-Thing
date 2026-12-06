using UnityEngine;
using Frame.Event;


public class ResultReceiver : MonoBehaviour, IEventReceiver<ClickEvent>
{
    public TextAsset answerFile;
    private string _targetAnswer = "";
    private string _result = "";
    private int _clickCount = 0;

    private void Start()
    {
        if (answerFile != null)
            {
            _targetAnswer = answerFile.text.Trim();
            Debug.Log("Target answer: " + _targetAnswer);
            }
        else
            {
            Debug.LogError("Answer file is not assigned!");
            }
    }
    private void Update()
    {
       
    }
    private void OnEnable()
    {
        EventBus.Subscribe(this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe(this);
    }

    public void OnEvent(ClickEvent e)
    {
        _clickCount++;
       
        _result+= e.ButtonId.ToString();

         Debug.Log("Result: " + _result);

          if(_result != null && _clickCount >= 3)
        {
            if(_result == _targetAnswer)
            {
                Debug.Log("success! result: " + _result);
            }
            else
            {
                Debug.Log("fail! result: " + _result);
                _result = ""; 
                _clickCount = 0;
            }
        }
    }
}