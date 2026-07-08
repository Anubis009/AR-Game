using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTrackingController : MonoBehaviour
{
    [SerializeField]
    private TrackedImagePrefabPair[] trackedPrefabs;

    private ARTrackedImageManager imageManager;

    private Dictionary<string, GameObject> spawnedObjects =
        new Dictionary<string, GameObject>();

    private SafePuzzleController puzzle;

    private void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }

    private void Start()
    {
        puzzle = SafePuzzleController.Instance;

        foreach (var pair in trackedPrefabs)
        {
            GameObject obj = Instantiate(pair.prefab);
            obj.name = pair.imageName;
            obj.SetActive(false);

            spawnedObjects.Add(pair.imageName, obj);
        }
    }

    private void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var trackedImage in args.added)
            UpdateImage(trackedImage);

        foreach (var trackedImage in args.updated)
            UpdateImage(trackedImage);

        foreach (var trackedImage in args.removed)
        {
            string imageName = trackedImage.referenceImage.name;

            if (string.IsNullOrEmpty(imageName))
                continue;

            if (!spawnedObjects.ContainsKey(imageName))
                continue;

            GameObject obj = spawnedObjects[imageName];

            obj.GetComponent<TrackedObject>()?.Hide();

            if (imageName == "chest")
            {
                puzzle?.HideOpenButton();
            }
        }
    }

    private void UpdateImage(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (string.IsNullOrEmpty(imageName))
            return;

        if (!spawnedObjects.ContainsKey(imageName))
            return;

        GameObject obj = spawnedObjects[imageName];

        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            obj.GetComponent<SmoothTrackedObject>()
                ?.SetTarget(trackedImage.transform);

            obj.GetComponent<TrackedObject>()
                ?.Show();

            if (imageName == "chest")
            {
                SafeController safeController =
                    obj.GetComponent<SafeController>();

                if (safeController != null)
                {
                    puzzle?.RegisterSafe(safeController);
                }

                puzzle?.ShowOpenButton();
            }
        }
        else
        {
            obj.GetComponent<TrackedObject>()
                ?.Hide();

            if (imageName == "chest")
            {
                puzzle?.HideOpenButton();
            }
        }
    }
}