using System.Collections;
using UnityEngine;

public class TrainBobbing : MonoBehaviour
{
    private void Start()
    {
        InvokeRepeating("ChanceBob",0,0.25f);
    }
    // Update is called once per frame
    private void ChanceBob()
    {
        if (Random.Range(0, 10) > 6)
        {
            float yDelta = Random.Range(0.01f, 0.025f);
            transform.position = new Vector3(transform.position.x, transform.position.y + yDelta);
            StartCoroutine("SetBackDown", yDelta);
        }
    }

    private IEnumerator SetBackDown(float yDelta)
    {
        yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
        transform.position = new Vector3(transform.position.x, transform.position.y - yDelta * 2);
        yield return new WaitForSeconds(Random.Range(0.05f, 0.125f));
        transform.position = new Vector3(transform.position.x, transform.position.y + yDelta);
    }
}
