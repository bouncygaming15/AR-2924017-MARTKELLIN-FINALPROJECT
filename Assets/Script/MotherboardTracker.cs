using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MotherboardTracker : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager manager;
    [SerializeField] GameObject motherboardPrefab;
    [SerializeField] string markerName = "Motherboard";
    [SerializeField] GameObject infoPanel;
    [SerializeField] ARObjectController controller;

    GameObject spawned;

    void Awake()
    {
        if (!manager) manager = FindAnyObjectByType<ARTrackedImageManager>();
        if (infoPanel) infoPanel.SetActive(false);
    }

    void OnEnable()
    {
        if (manager) manager.trackablesChanged.AddListener(OnChanged);
    }

    void OnDisable()
    {
        if (manager) manager.trackablesChanged.RemoveListener(OnChanged);
    }

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var img in args.added)   Handle(img);
        foreach (var img in args.updated) Handle(img);
        foreach (var kv in args.removed)  SetVisible(false);
    }

    void Handle(ARTrackedImage img)
    {
        if (img.referenceImage.name != markerName) return;

        if (spawned == null)
        {
            spawned = Instantiate(motherboardPrefab);
            var pivot = spawned.transform.Find("ModelPivot");
            if (controller && pivot) controller.SetTarget(pivot);
        }

        bool tracked = img.trackingState == TrackingState.Tracking;
        if (tracked)
            spawned.transform.SetPositionAndRotation(img.transform.position, img.transform.rotation);
        SetVisible(tracked);
    }

    void SetVisible(bool v)
    {
        if (spawned && spawned.activeSelf != v) spawned.SetActive(v);
        if (infoPanel && infoPanel.activeSelf != v) infoPanel.SetActive(v);
    }
}