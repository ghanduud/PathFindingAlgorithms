using System.Collections.Generic;
using UnityEngine;

public class PathFinding : MonoBehaviour
{


    public Transform seeker, target;
    Grid grid;

    void Awake()
    {
        grid = GetComponent<Grid>();
    }

    public enum PathMode { AStar, BFS, DFS, Greedy }
    public PathMode pathMode;

    void Update()
    {
        switch (pathMode)
        {
            case PathMode.AStar:
                FindPathAStar(seeker.position, target.position);
                break;
            case PathMode.BFS:
                FindPathBFS(seeker.position, target.position);
                break;
            case PathMode.DFS:
                FindPathDFS(seeker.position, target.position);
                break;
            case PathMode.Greedy:
                FindPathGreedy(seeker.position, target.position);
                break;
        }
    }



    void FindPathAStar(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost || openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost)
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.Walkable || closedSet.Contains(neighbour)) continue;

                int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour);
                if (newMovementCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.Parent = currentNode;

                    if (!openSet.Contains(neighbour)) openSet.Add(neighbour);
                }
            }
        }
    }


    // ---------------------- DFS ----------------------
    void FindPathDFS(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);

        Stack<Node> stack = new Stack<Node>();
        HashSet<Node> visited = new HashSet<Node>();

        stack.Push(startNode);

        while (stack.Count > 0)
        {
            Node current = stack.Pop();

            if (visited.Contains(current)) continue;
            visited.Add(current);

            if (current == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(current))
            {
                if (neighbour.Walkable && !visited.Contains(neighbour))
                {
                    neighbour.Parent = current;
                    stack.Push(neighbour);
                }
            }
        }
    }

    // ---------------------- BFS ----------------------
    void FindPathBFS(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);

        Queue<Node> queue = new Queue<Node>();
        HashSet<Node> visited = new HashSet<Node>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();

            if (current == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(current))
            {
                if (neighbour.Walkable && !visited.Contains(neighbour))
                {
                    neighbour.Parent = current;
                    visited.Add(neighbour);
                    queue.Enqueue(neighbour);
                }
            }
        }
    }

    // ---------------------- Greedy Best-First ----------------------
    void FindPathGreedy(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                // Only check hCost (ignore gCost)
                if (openSet[i].hCost < currentNode.hCost)
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.Walkable || closedSet.Contains(neighbour)) continue;

                neighbour.hCost = GetDistance(neighbour, targetNode);
                neighbour.Parent = currentNode;

                if (!openSet.Contains(neighbour)) openSet.Add(neighbour);
            }
        }
    }



    void RetracePath(Node startNode, Node endNode)
    {
        List<Node> Path = new List<Node>();

        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            Path.Add(currentNode);
            currentNode = currentNode.Parent;
        }

        Path.Reverse();

        grid.Path = Path;
    }


    int GetDistance(Node nodeA, Node nodeB)
    {
        int distX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int distY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        if (distX > distY) return 14 * distY + 10 * (distX - distY);
        return 14 * distX + 10 * (distY - distX);
    }

}
