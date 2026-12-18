using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageRegisterer : MonoBehaviour
{
    private ARTrackedImageManager aRTrackedImageManager;
    public Checklist checklist;
    public GameObject background;

    void Start()
    {
        background.SetActive(false);
    }
    public void NextPart()
    {
        background.SetActive(true);
    }
    public void PreviousPart()
    {
        background.SetActive(false);
    }

    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();
        aRTrackedImageManager.trackablesChanged.AddListener(OnImageChanged);
    }
    private void OnDisable()
    {
        if (aRTrackedImageManager != null)
        {
            aRTrackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }
    private void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> obj)
    {
        foreach(ARTrackedImage image in obj.added)
        {
            if (image.referenceImage.name == "pong")
            {
                Debug.Log("Tracked image detected: " + image.referenceImage.name);
                checklist.RevealXPong = true;
            }

            if (image.referenceImage.name == "IGD")
            {
                Debug.Log("Tracked image detected: " + image.referenceImage.name);
                checklist.RevealXIGD = true;
            }

            if (image.referenceImage.name == "driveLab")
            {
                Debug.Log("Tracked image detected: " + image.referenceImage.name);
                checklist.RevealXDriveLab = true;
            }

            if (image.referenceImage.name == "donut")
            {
                Debug.Log("Tracked image detected: " + image.referenceImage.name);
                checklist.RevealXDonut = true;
            }

            if (image.referenceImage.name == "cyberpunkposter")
            {
                Debug.Log("Tracked image detected: " + image.referenceImage.name);
                checklist.RevealXPoster = true;
            }
        }
    }
}
