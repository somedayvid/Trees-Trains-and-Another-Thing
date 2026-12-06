using UnityEngine;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;

public class CutSceneManager : MonoBehaviour
{
    private Transform currentBackground;

    public DialogueManager dm;
    //public Audioman

    public List<GameObject> introImageList;
    private int imageListIndex = -1;

    public List<Transform> sceneList;
    private int sceneListIndex = -1;

    public GameObject howToPlay;
    public GameObject mainMenu;

    public AudioManager am;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dm.playerClickWorked.AddListener(NextIntroImage);
        am.PlayMusic();
    }

    private void NextIntroImage()
    {
        if (imageListIndex > -1)
        {
            introImageList[imageListIndex].gameObject.SetActive(false);
        }
        imageListIndex++;
        if(imageListIndex < 6)
        {
            introImageList[imageListIndex].gameObject.SetActive(true);
        }
        else
        {
            dm.playerClickWorked.RemoveAllListeners();
            mainMenu.SetActive(true);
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
    private void StartBob()
    {
        if (Random.Range(0.0f, 3.0f) < 1.0f)
        {
            float yDelta = Random.Range(0.01f, 0.025f);
            currentBackground.position = new Vector3(currentBackground.position.x, currentBackground.position.y + yDelta);
            StartCoroutine("SetBackDown", yDelta);
        }
    }

    private IEnumerator SetBackDown(float yDelta)
    {
        yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
        currentBackground.position = new Vector3(currentBackground.position.x, currentBackground.position.y - yDelta * 2);
        yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
        currentBackground.position = new Vector3(currentBackground.position.x, currentBackground.position.y + yDelta);
        StartBob();
    }

    public void NextCutscene()
    {
        sceneListIndex++;
        currentBackground = sceneList[sceneListIndex].Find("background");
        currentBackground.gameObject.SetActive(true);
        StartBob();

        am.StopMusic();
        am.PlayTrainAmbiance(sceneListIndex + 1);

        StartCoroutine("EndCutscene");
    }

    private IEnumerator EndCutscene()
    {
        yield return new WaitForSeconds(Random.Range(4.0f, 5.0f));
        currentBackground.gameObject.SetActive(false);

        am.StopTrainAmbiance();
        am.PlayMusic();

        StopAllCoroutines();
    }

    public void StartGame()
    {
        mainMenu.SetActive(false);
        print("PUT SHIT HERE TO START DA GAME");
    }

    public void OpenHowTo()
    {
        mainMenu.SetActive(false);
        howToPlay.SetActive(true);
    }

    public void CloseHowTo()
    {
        mainMenu.SetActive(true);
        howToPlay.SetActive(false);
    }
}
