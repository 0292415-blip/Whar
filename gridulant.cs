
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gridulant : MonoBehaviour
{
    //This is just me followng a tutorial, I will likely fuck with the code more later.
    [field: SerializeField] public HexOrientation orientation { get; private set; }
    [field: SerializeField] public int Width { get; private set; }
    [field: SerializeField] public int Height { get; private set; }
    [field: SerializeField] public float HexSize { get; private set; }
    [field: SerializeField] public GameObject HexPrefab { get; private set; }


    public void OnDrawGizmos()
    {
        for (int z = 0; z < Height; z++)
        {
            for (int x = 0; x < Width; x++)
            {
                Vector3 centrePosition = screm.Centre(HexSize, x, z, orientation) + transform.position;
                for (int s = 0; s < screm.Corners(HexSize, orientation).Length; s++)
                {
                    Gizmos.DrawLine(
                        centrePosition + screm.Corners(HexSize, orientation)[s % 6],
                        centrePosition + screm.Corners(HexSize, orientation)[(s + 1) % 6]
                        );
                }
            }
        }
    }
}

public enum HexOrientation
{
    FlatTop,
    PointyTop
}