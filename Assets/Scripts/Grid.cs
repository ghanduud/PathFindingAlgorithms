using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public Vector2 GridPlaneSize;
    public float NodeSize;
    public LayerMask UnwalkableLayer;
    public GameObject plane; // Reference to your UI panel
    Node[,] grid;
    public List<Node> Path;



    int GridSizeX, GridSizeY;



    void Start()
    {
        SetGridPlaneSize();
        GridSizeX = Mathf.RoundToInt(GridPlaneSize.x / NodeSize);
        GridSizeY = Mathf.RoundToInt(GridPlaneSize.y / NodeSize);
        Debug.Log($"Grid size: {GridSizeX} x {GridSizeY} = {GridSizeX * GridSizeY} nodes");
        CreateGrid();
    }


    void OnDrawGizmos()
    {
        // If the plane reference is null, exit early to avoid errors
        if (plane == null) return;

        // Save the current Gizmos transformation matrix
        Matrix4x4 oldMatrix = Gizmos.matrix;

        // Set Gizmos transformation to match the plane's position and rotation
        Gizmos.matrix = Matrix4x4.TRS(plane.transform.position, plane.transform.rotation, Vector3.one);

        // Set the color of the gizmo to green
        Gizmos.color = Color.green;

        // Draw a wireframe cube representing the plane (flat rectangle in XZ plane)
        // Height is 1, width and depth are from GridPlaneSize
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(GridPlaneSize.x, 1, GridPlaneSize.y));

        // Restore the previous Gizmos matrix so other gizmos are not affected
        Gizmos.matrix = oldMatrix;

        // If the grid is not null, draw the individual nodes
        if (grid != null)
        {
            // Iterate through each Node in the grid
            foreach (Node n in grid)
            {
                // Set node color: white if walkable, red if not walkable
                Gizmos.color = n.Walkable ? Color.white : Color.red;

                // If a path exists, color the nodes in the path cyan
                if (Path != null)
                {
                    if (Path.Contains(n))
                    {
                        Gizmos.color = Color.cyan;
                    }
                }

                // Draw a small cube for this node at its position
                // The size is slightly smaller than NodeSize to visually separate nodes
                Gizmos.DrawCube(n.NodePosition, Vector3.one * (NodeSize - 0.05f));
            }
        }
    }



    public Node NodeFromPlane(Vector3 worldPosition)
    {
        if (plane == null || grid == null) return null;

        Transform planeT = plane.transform;

        // Recompute bottom-left (same as CreateGrid)
        Vector3 planeSize = new Vector3(GridPlaneSize.x, 0, GridPlaneSize.y);
        Vector3 PlaneBottomLeft = planeT.position - planeT.right * planeSize.x / 2 - planeT.forward * planeSize.z / 2;

        // Local offset from bottom-left
        Vector3 localOffset = worldPosition - PlaneBottomLeft;

        // Project onto plane axes
        float distanceRight = Vector3.Dot(localOffset, planeT.right);
        float distanceForward = Vector3.Dot(localOffset, planeT.forward);

        // Convert to grid indices (round to nearest cell center)
        int cellX = Mathf.RoundToInt((distanceRight / NodeSize) - 0.5f);
        int cellY = Mathf.RoundToInt((distanceForward / NodeSize) - 0.5f);

        // Clamp to grid bounds
        cellX = Mathf.Clamp(cellX, 0, GridSizeX - 1);
        cellY = Mathf.Clamp(cellY, 0, GridSizeY - 1);

        return grid[cellX, cellY];
    }


    void CreateGrid()
    {
        grid = new Node[GridSizeX, GridSizeY];

        if (plane == null) return;

        Transform planeT = plane.transform;

        Vector3 planeSize = new Vector3(GridPlaneSize.x, 0, GridPlaneSize.y);

        Vector3 PlaneBottomLeft = planeT.position - planeT.right * planeSize.x / 2 - planeT.forward * planeSize.z / 2;

        for (int x = 0; x < GridSizeX; x++)
        {
            for (int y = 0; y < GridSizeY; y++)
            {
                Vector3 planeNode = PlaneBottomLeft + planeT.right * (x * NodeSize + NodeSize / 2) + planeT.forward * (y * NodeSize + NodeSize / 2);
                bool walkable = !(Physics.CheckBox(planeNode, new Vector3(NodeSize / 2, 0.1f, NodeSize / 2), planeT.rotation, UnwalkableLayer));
                grid[x, y] = new Node(walkable, planeNode, x, y);
            }
        }
    }


    void SetGridPlaneSize()
    {
        if (plane != null)
        {
            MeshFilter mf = plane.GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                // Unity plane mesh spans from -5 to +5 in X and Z (10 units total)
                // Vector3 localSize = new Vector3(10f, 0f, 10f);
                Bounds meshBounds = mf.sharedMesh.bounds;
                Vector3 localSize = meshBounds.size;

                // Scale it
                Vector3 worldSize = Vector3.Scale(localSize, plane.transform.localScale);

                GridPlaneSize = new Vector2(worldSize.x, worldSize.z);
            }
        }
    }






    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX >= 0 && checkX < GridSizeX && checkY >= 0 && checkY < GridSizeY)
                {
                    neighbours.Add(grid[checkX, checkY]);
                }
            }
        }

        return neighbours;
    }

}
