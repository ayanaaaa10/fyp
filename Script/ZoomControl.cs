using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoomControl : MonoBehaviour
{
    private Camera cam;
    private float targetZoom;
    private float zoomFactor = 0.5f; // Reduced zoom factor for smoother zooming
    [SerializeField] private float zoomLerpSpeed = 5f; // Adjusted lerp speed for smoother interpolation
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 8f;

    void Start()
    {
        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("Main Camera not found. Make sure your camera is tagged as 'MainCamera'.");
            return;
        }

        // Initialize targetZoom with the camera's current orthographic size
        targetZoom = cam.orthographicSize;
    }

    void Update()
    {
        if (cam == null) return;

        float scrollData = Input.GetAxis("Mouse ScrollWheel");
        targetZoom -= scrollData * zoomFactor;
        targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);

        // Apply zoomLerpSpeed in the interpolation
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, zoomLerpSpeed * Time.deltaTime);
    }
}
