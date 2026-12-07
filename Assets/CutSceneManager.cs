using UnityEngine;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CutSceneManager : MonoBehaviour
{
    private Transform currentBackground;

    public DialogueManager dm;
    public AudioManager am;
    public DialogueTriggers dt;
    //public Audioman

    public List<GameObject> introImageList;
    public List<GameObject> endingImageList;
    private List<GameObject> curImageList;
    private int imageListIndex = -1;

    public List<Transform> sceneList;
    private int sceneListIndex = -1;

    public GameObject mainMenu;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dm.playerClickWorked.AddListener(NextImage);
        am.PlayMusic();
        curImageList = introImageList;
        dt.PlayGameIntro();
    }

    public void SwitchToEndingImages()
    {
        curImageList = endingImageList;
        imageListIndex = -1;
        dt.PlayGameEnding();
    }

    private void NextImage()
    {
        am.PlayAudioBit("click");

        if (imageListIndex > -1)
        {
            curImageList[imageListIndex].gameObject.SetActive(false);
        }
        imageListIndex++;
        if(imageListIndex < curImageList.Count)
        {
            curImageList[imageListIndex].gameObject.SetActive(true);
        }
        else
        {
            if(curImageList == introImageList)
            {
                mainMenu.SetActive(true);
                imageListIndex = -1;
            }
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

    private IEnumerator Bob()
    {
        if (Random.Range(0.0f, 2.0f) < 1.0f)
        {
            float yDelta = Random.Range(0.01f, 0.025f);
            currentBackground.position = new Vector3(currentBackground.position.x, currentBackground.position.y + yDelta);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
            currentBackground.position = new Vector3(currentBackground.position.x, currentBackground.position.y - yDelta * 2);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
            currentBackground.position = new Vector3(currentBackground.position.x, currentBackground.position.y + yDelta);
        }

        StartCoroutine("Bob");
    }

    public void NextCutscene(AsyncOperation op = null)
    {
        sceneListIndex++;
        currentBackground = sceneList[sceneListIndex].Find("background");
        currentBackground.parent.gameObject.SetActive(true);
        StartCoroutine("Bob");

        am.StopMusic();
        am.PlayTrainAmbiance(sceneListIndex + 1);

        StartCoroutine("EndCutscene", op);
    }

    private IEnumerator EndCutscene(AsyncOperation op = null)
    {
        yield return new WaitForSeconds(Random.Range(4.0f, 5.0f));
        print("calledend!");
        currentBackground.parent.gameObject.SetActive(false);

        am.StopTrainAmbiance();
        am.PlayMusic();

        StopCoroutine("Bob");

        if (op != null)
        {
            op.allowSceneActivation = true;
        }
    }

    public void StartGame()
    {
        mainMenu.SetActive(false);
        SceneManager.LoadScene(1);
    }

    public void NextLevel(int curLevel)
    {
        print("callednext!");
        if (curLevel != 4)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(curLevel + 1);
            op.allowSceneActivation = false;
            NextCutscene(op);
        }
        else
        {
            currentBackground.parent.gameObject.SetActive(false);
            SwitchToEndingImages();
        }
    }
}
