using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class Meshi : MonoBehaviour
{
    [field: SerializeField] public LayerMask gridlayer { get; private set; }
    [field: SerializeField] public gridulant hexGrid { get; private set; }

    private void Awake()
    {
        if (hexGrid == null)
            hexGrid = GetComponentInParent<gridulant>();
        if (hexGrid == null)
            Debug.LogError("Meshi could not find grid component");
    }

    private void OnEnable()
    {
        MouseController.instance.OnLeftMouseClick += OnLeftMouseClick;
        MouseController.instance.OnRightMouseClick += OnRightMouseClick;
    }
    private void OnDisable()
    {
        MouseController.instance.OnLeftMouseClick -= OnLeftMouseClick;
        MouseController.instance.OnRightMouseClick -= OnRightMouseClick;
    }

    public void CreateHexMesh()
    {

        CreateHexMesh(hexGrid.Width, hexGrid.Height, hexGrid.HexSize, hexGrid.orientation, gridlayer);

    }
    public void CreateHexMesh(gridulant hexGrid, LayerMask layermask)
    {
        this.hexGrid = hexGrid;
        this.gridlayer = layermask;
        CreateHexMesh(hexGrid.Width, hexGrid.Height, hexGrid.HexSize, hexGrid.orientation, layermask);
    }
    public void CreateHexMesh(int width, int height, float hexsize, HexOrientation orientation, LayerMask layermask)
    {
        CreateHexMesh();
        Vector3[] vertices = new Vector3[7 * width * height];
        for (int z = 0; z < height; z++  )
        {
            for (int x =0; x <width; x++  )
            {
                Vector3 centreposition = screm.Centre(hexsize, x, z, orientation );
                vertices[(z * width * x) * 7] = centreposition;
                for (int s = 0; s < screm.Corners(hexsize, orientation).Length; s++ )
                {
                    vertices[(z * width + x) * 7 + s + 1] = centreposition + screm.Corners(hexsize, orientation)[s % 6];
                }

            }
        }
        int[] triangles = new int[3 * 6 * width * height];
        for (int z = 0; z< height; z++) 
        {
            for (int x = 0; x < width; x++)
            {
                for (int s = 0; s < screm.Corners(hexsize, orientation).Length; s++) 
                {
                    int cornerIndex = s + 2 > 6 ? s + 2 - 6 : s + 2;
                    triangles[3 * 6 * (z * width + x) + s * 3 + 0] = (z * width + x) * 7;
                    triangles[3 * 6 * (z * width + x) + s * 3 + 1] = (z * width + x) * 7 + s + 1;
                    triangles[3 * 6 * (z * width + x) + s * 3 + 2] = (z * width + x) * 7 + cornerIndex;
                }
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "Meshi";
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mesh.Optimize();
        mesh.RecalculateUVDistributionMetrics();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;

        int gridlayerIndex = GetLayerIndex(layermask);
        Debug.Log("Layer Windex: " + gridlayerIndex);
        gameObject.layer = gridlayerIndex;
        
        




    }
    public void ClearHexGridMesh(LayerMask layerMask)
    {
        if (GetComponent<MeshFilter>().sharedMesh == null)
            return;
        GetComponent<MeshFilter>().sharedMesh.Clear();
        GetComponent<MeshCollider>().sharedMesh.Clear();
    }
    private int GetLayerIndex(LayerMask layerMask)
    {
        int layerMaskValue = layerMask.value;
        Debug.Log("layerMaskValue:" + layerMaskValue);
        for (int i = 0; i < 32; i++)
        {
            if (((1 << i) & layerMaskValue) != 0)
            {
                Debug.Log("Layer Index Loop: " + i);
                return i;
            }
        }
        return 0;
    }
    private void OnLeftMouseClick (RaycastHit hit)
    {
        Debug.Log("Hit Object " + hit.transform.name + "at position " + hit.point);
        float localX = hit.point.x - hit.transform.position.x;
        float localZ = hit.point.z - hit.transform.position.z;
        Debug.Log("Offset psoishin " + screm.CoordinateToOffset(localX, localZ, hexGrid.HexSize, hexGrid.orientation));
    }
    private void OnRightMouseClick(RaycastHit hit)
    {
        float localX = hit.point.x - hit.transform.position.x;
        float localZ = hit.point.z - hit.transform.position.z;

        Vector2 location = screm.CoordinateToOffset(localX, localZ, hexGrid.HexSize, hexGrid.orientation);
        Vector3 centre = screm.Centre(hexGrid.HexSize, (int)location.x, (int)location.y, hexGrid.orientation);
        Debug.Log("Clicked on grid " + location);
        //Instantiate(explosionTest, centre, Quaternion.identity);
    }
}
// Kael is a bastard, the machine spirits favour him >:(