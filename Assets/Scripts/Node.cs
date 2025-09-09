using UnityEngine;
public class Node
{
    public bool Walkable;
    public Vector3 NodePosition;
    public int gridX;
    public int gridY;








    //A*
    public Node Parent;
    public int gCost;
    public int hCost;
    public int fCost
    {
        get
        {
            return gCost + hCost;
        }
    }




    // --- visualization flags ---
    public bool Visited;   // explored/closed
    public bool Frontier;  // in open set / queue / stack



    public Node(bool Walkable, Vector3 NodePosition, int gridX, int gridY)
    {
        this.Walkable = Walkable;
        this.NodePosition = NodePosition;
        this.gridX = gridX;
        this.gridY = gridY;
    }




    public void ResetSearch()
    {
        Parent = null;
        gCost = int.MaxValue;
        hCost = 0;
        Visited = false;
        Frontier = false;
    }
}


