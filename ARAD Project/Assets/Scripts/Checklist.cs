using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Checklist : MonoBehaviour
{
    public bool RevealXPong = false;
    public bool RevealXIGD = false;
    public bool RevealXDriveLab = false;
    public bool RevealXDonut = false;
    public bool RevealXPoster = false;

    public GameObject PongX;
    public GameObject IGDX;
    public GameObject DriveLabX;
    public GameObject DonutX;
    public GameObject PosterX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PongX.SetActive(false);
        IGDX.SetActive(false);
        DriveLabX.SetActive(false);
        DonutX.SetActive(false);
        PosterX.SetActive(false);
    }


    void Update()
    {
        if(RevealXPong == true)
        {
            PongX.SetActive(true);
        }
        if(RevealXIGD == true)
        {
            IGDX.SetActive(true);
        }
        if(RevealXDriveLab == true)
        {
            DriveLabX.SetActive(true);
        }
        if(RevealXDonut == true)
        {
            DonutX.SetActive(true);
        }
        if(RevealXPoster == true)
        {
            PosterX.SetActive(true);
        }
    }
}
