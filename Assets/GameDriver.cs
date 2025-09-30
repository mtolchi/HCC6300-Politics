using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDriver : MonoBehaviour
{
    [SerializeField]
    private GameObject eventCanvas;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(TempEventInSeconds(5.0f));

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TempCloseCanvas()
    {
        eventCanvas.SetActive(false);
    }

    public void TempReopenCanvas()
    {
        StartCoroutine(TempEventInSeconds(5.0f));
    }

    IEnumerator TempEventInSeconds(float time)
    {
        yield return new WaitForSeconds(time);
        eventCanvas.SetActive(true);
    }
}
