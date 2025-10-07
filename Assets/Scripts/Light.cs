// http://www.shootybazooky.com
// Use this script/system any way you'd like

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.U2D;

public class Light : MonoBehaviour
{
    [Range(3, 100)]
    [SerializeField] private int _totalPoints;
    [Range(0f, 360f)]
    [SerializeField] private float _rotationAmount;
    [SerializeField] private float _rotationStartDegrees;
    [Range(.1f, 8f)]
    [SerializeField] private float _lightCoverArea;
    [Range(0f, 3f)]
    [SerializeField] private float _penetrateTilesLength;
    [Range(0f, 1f)]
    [SerializeField] private float _lightBrightness;

    [SerializeField] private LayerMask _environmentHitLayerMask;

    [SerializeField] private List<Transform> _lightPoints;
    [SerializeField] private List<Vector3> _raycastPointList;

    [SerializeField] public SpriteShapeController _spriteShape;
    [SerializeField] public SpriteShapeRenderer _spriteShapeRenderer;

    private RaycastHit2D _hit;

    // This is an example of how to create a fake 2D light for a game (that conforms to an environment).
    // Note that this is only used to test out light creation - we would put this data into a scriptable object at runtime
    // The point transforms would be pasted into a list in the scriptable object so that we don't need these child objects in our actual in-game light
    // This way we don't have to do any calculations at run-time - we'll know the exact rotation of the raycast (from the list)
    // 
    // The sprite shape is solid white - our DarknessRenderTexture has a material which acts as a fog of war style effect which will cut holes in white objects
    // The less intense the sprite shape's alpha value, the less brightness the light will have
    // 
    // Change this light's properties in the inspector to change the amount of points, rotation amount, and ray distance to get the results you want.

    public void BuildLight()
    {
        // Create a list of Vector3's which will store the positions of our point child objects - the raycast will shoot out in the direction of their forward
        _raycastPointList = new List<Vector3>();

        // Calculate the separation of each raycast
        float distanceBetweenChecks = _rotationAmount / _totalPoints;
        float curRotation = _rotationStartDegrees;

        // Iterate through each point to set the position/rotation of each transform so we know where the end of the raycast will be
        // we use this to determine if the light is reaching a wall. 

        for (int i = 0; i < _totalPoints; i++)
        {
            _lightPoints[i].localPosition = Vector3.zero;
            _lightPoints[i].localEulerAngles = new Vector3(0, 0, curRotation);
            _lightPoints[i].Translate(_lightCoverArea, 0, 0);
            Vector3 posToAdd = _lightPoints[i].localPosition - new Vector3(0, 0, 0);
            posToAdd[2] = 0f;
            _raycastPointList.Add((posToAdd).normalized);
            Vector3 diff = _raycastPointList[i];
            curRotation = curRotation + distanceBetweenChecks;
        }

        // Set up the sprite shape - we need to clear all the points and then add new ones.
        // we can't just add points at Vector3.zero because it will error, so we'll need to space them out
        // when initially creating them. 

        _spriteShape.spline.Clear();

        float pointX = 0;
        float pointY = 0;
        for (int i = 0; i < _totalPoints; i++)
        {
            _spriteShape.spline.InsertPointAt(0, new Vector3(pointX, pointY, 0));
            pointX += .05f;
            pointY += .05f;
        }

        _spriteShapeRenderer.color = new Color(1f, 1f, 1f, _lightBrightness);

        Vector3 objPos = transform.position;

        for (int i = 0; i < _totalPoints; i++)
        {
            float minDistance = _lightCoverArea;
            float maxDistance = minDistance + 0.2f;

            Vector3 theObjectPos = _raycastPointList[i];

            float spotLightRayPos = 0;

            if (theObjectPos[2] != 0)
                spotLightRayPos = theObjectPos[2];

            theObjectPos[2] = 0;

            Vector3 theRotation = theObjectPos - new Vector3(0, 0, 0);
            Debug.DrawRay(transform.position, theRotation * _lightCoverArea, Color.green);
            _hit = Physics2D.Raycast(objPos, theRotation, _lightCoverArea, _environmentHitLayerMask);

            // Check for a raycast hit - if it hits, we'll need to measure the distance, and move our point back so that it doesn't go through the wall
            // We'll use a blue raycast for no hit, and red for a hit.

            if (_hit)
            {
                float dist = _hit.distance + _penetrateTilesLength;
                Vector3 pointAtHit = transform.position + theRotation * dist;
                Vector3 pointToDropAt = transform.InverseTransformPoint(pointAtHit);
                _spriteShape.spline.SetPosition(i, pointToDropAt);
                Debug.DrawRay(objPos, theRotation * dist, Color.red, .01f);
            }
            else
            {
                Vector3 pointToDropAt = objPos + theRotation * _lightCoverArea;
                pointToDropAt = transform.InverseTransformPoint(pointToDropAt);
                Ray r = new Ray(objPos, theRotation);
                pointToDropAt = r.GetPoint(_lightCoverArea);
                pointToDropAt = transform.InverseTransformPoint(pointToDropAt);
                _spriteShape.spline.SetPosition(i, pointToDropAt);
                Debug.DrawRay(objPos, theRotation * _lightCoverArea, Color.blue, .01f);
            }
        }
    }

    void Update()
    {
        BuildLight();
    }
}
