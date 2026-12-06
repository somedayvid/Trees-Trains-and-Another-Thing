using UnityEngine;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;

public class CutSceneManager : MonoBehaviour
{
    public Transform currentTrain;
    public Transform currentBackground;
    public Transform train1;
    public Transform background1;

    public DialogueManager dm;

    public List<GameObject> introImageList;
    private int imageListIndex = -1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("ChanceBob", 0, 0.25f);
        currentBackground = background1;
        dm.playerClickWorked.AddListener(NextIntroImage);
    }

    private void NextIntroImage()
    {
        if (imageListIndex > -1)
        {
            introImageList[imageListIndex].gameObject.SetActive(false);
        }
        imageListIndex++;
        if(imageListIndex < 2)
        {
            introImageList[imageListIndex].gameObject.SetActive(true);
        }
    }



    // Update is called once per frame
    void Update()
    {
        if (currentBackground != null)
        {
            currentBackground.position = new Vector3(currentBackground.position.x - Time.deltaTime * 2, currentBackground.position.y);
        }
    }

    // Update is called once per frame
    private void ChanceBob()
    {
        if (Random.Range(1.0f, 2.0f) > 1.0f)
        {
            float yDelta = Random.Range(0.01f, 0.025f);
            currentTrain.position = new Vector3(currentTrain.position.x, currentTrain.position.y + yDelta);
            StartCoroutine("SetBackDown", yDelta);
        }
    }

    private IEnumerator SetBackDown(float yDelta)
    {
        yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
        currentTrain.position = new Vector3(currentTrain.position.x, currentTrain.position.y - yDelta * 2);
        yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
        currentTrain.position = new Vector3(currentTrain.position.x, currentTrain.position.y + yDelta);
    }
}
