

using System.Collections.Generic;
using UnityEngine;

public class PathFinidngAnimated : MonoBehaviour
{


    public Transform seeker, target;
    GridAnimated grid;

    void Awake()
    {
        grid = GetComponent<GridAnimated>();
    }


    public enum PathMode { AStar, BFS, DFS, Greedy }
    public PathMode pathMode = PathMode.AStar;

    public float stepDelay = 0.04f; // adjust to taste

    Coroutine running;

    void Update()
    {
        // Change mode
        if (Input.GetKeyDown(KeyCode.Alpha1)) pathMode = PathMode.AStar;
        if (Input.GetKeyDown(KeyCode.Alpha2)) pathMode = PathMode.BFS;
        if (Input.GetKeyDown(KeyCode.Alpha3)) pathMode = PathMode.DFS;
        if (Input.GetKeyDown(KeyCode.Alpha4)) pathMode = PathMode.Greedy;

        // Start the animated search
        if (Input.GetKeyDown(KeyCode.Space))
            StartSearch();
    }


    void StartSearch()
    {
        if (!seeker || !target) return;

        if (running != null) StopCoroutine(running);
        grid.ClearSearch();

        switch (pathMode)
        {
            case PathMode.AStar:
                running = StartCoroutine(FindPathAStarAnimated(seeker.position, target.position));
                break;
            case PathMode.BFS:
                running = StartCoroutine(FindPathBFSAnimated(seeker.position, target.position));
                break;
            case PathMode.DFS:
                running = StartCoroutine(FindPathDFSAnimated(seeker.position, target.position));
                break;
            case PathMode.Greedy:
                running = StartCoroutine(FindPathGreedyAnimated(seeker.position, target.position));
                break;
        }
    }


    System.Collections.IEnumerator FindPathAStarAnimated(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);
        if (startNode == null || targetNode == null) yield break;
        if (!startNode.Walkable || !targetNode.Walkable) yield break;

        var openSet = new List<Node>();
        var closedSet = new HashSet<Node>();

        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);
        startNode.Parent = null;

        openSet.Add(startNode);
        startNode.Frontier = true;

        while (openSet.Count > 0)
        {
            // pick node with smallest f, tiebreaker on h
            Node current = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                var n = openSet[i];
                if (n.fCost < current.fCost || (n.fCost == current.fCost && n.hCost < current.hCost))
                    current = n;
            }

            openSet.Remove(current);
            current.Frontier = false;
            current.Visited = true;

            yield return new WaitForSeconds(stepDelay);

            if (current == targetNode)
            {
                yield return RevealPath(startNode, targetNode);
                running = null;
                yield break;
            }

            foreach (Node neighbour in grid.GetNeighbours(current))
            {
                if (!neighbour.Walkable || neighbour.Visited) continue;

                int tentativeG = current.gCost + GetDistance(current, neighbour);
                if (tentativeG < neighbour.gCost)
                {
                    neighbour.gCost = tentativeG;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.Parent = current;

                    if (!openSet.Contains(neighbour))
                    {
                        openSet.Add(neighbour);
                        neighbour.Frontier = true;
                    }
                }
            }

            closedSet.Add(current);
        }

        // no path
        running = null;
    }




    System.Collections.IEnumerator FindPathBFSAnimated(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);
        if (startNode == null || targetNode == null) yield break;

        var q = new Queue<Node>();
        var seen = new HashSet<Node>();

        q.Enqueue(startNode);
        seen.Add(startNode);
        startNode.Frontier = true;

        while (q.Count > 0)
        {
            Node cur = q.Dequeue();
            cur.Frontier = false;
            cur.Visited = true;

            yield return new WaitForSeconds(stepDelay);

            if (cur == targetNode)
            {
                yield return RevealPath(startNode, targetNode);
                running = null;
                yield break;
            }

            foreach (var nb in grid.GetNeighbours(cur))
            {
                if (!nb.Walkable || seen.Contains(nb)) continue;
                nb.Parent = cur;
                seen.Add(nb);
                q.Enqueue(nb);
                nb.Frontier = true;
            }
        }

        running = null;
    }


    System.Collections.IEnumerator FindPathDFSAnimated(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);
        if (startNode == null || targetNode == null) yield break;

        var st = new Stack<Node>();
        var seen = new HashSet<Node>();

        st.Push(startNode);
        startNode.Frontier = true;

        while (st.Count > 0)
        {
            Node cur = st.Pop();
            cur.Frontier = false;

            if (seen.Contains(cur)) continue;
            seen.Add(cur);
            cur.Visited = true;

            yield return new WaitForSeconds(stepDelay);

            if (cur == targetNode)
            {
                yield return RevealPath(startNode, targetNode);
                running = null;
                yield break;
            }

            // Push neighbors (optionally reverse order to control “shape”)
            foreach (var nb in grid.GetNeighbours(cur))
            {
                if (!nb.Walkable || seen.Contains(nb)) continue;
                nb.Parent = cur;
                st.Push(nb);
                nb.Frontier = true;
            }
        }

        running = null;
    }




    System.Collections.IEnumerator FindPathGreedyAnimated(Vector3 StartPosition, Vector3 TargetPosition)
    {
        Node startNode = grid.NodeFromPlane(StartPosition);
        Node targetNode = grid.NodeFromPlane(TargetPosition);
        if (startNode == null || targetNode == null) yield break;

        var open = new List<Node>();
        var closed = new HashSet<Node>();

        startNode.hCost = GetDistance(startNode, targetNode);
        open.Add(startNode);
        startNode.Frontier = true;

        while (open.Count > 0)
        {
            Node current = open[0];
            for (int i = 1; i < open.Count; i++)
                if (open[i].hCost < current.hCost) current = open[i];

            open.Remove(current);
            current.Frontier = false;
            current.Visited = true;

            yield return new WaitForSeconds(stepDelay);

            if (current == targetNode)
            {
                yield return RevealPath(startNode, targetNode);
                running = null;
                yield break;
            }

            foreach (var nb in grid.GetNeighbours(current))
            {
                if (!nb.Walkable || closed.Contains(nb) || nb.Visited) continue;

                nb.hCost = GetDistance(nb, targetNode);
                nb.Parent = current;

                if (!open.Contains(nb))
                {
                    open.Add(nb);
                    nb.Frontier = true;
                }
            }

            closed.Add(current);
        }

        running = null;
    }




    System.Collections.IEnumerator RevealPath(Node startNode, Node endNode)
    {
        var path = new List<Node>();
        Node cur = endNode;

        // build chain
        while (cur != null && cur != startNode)
        {
            path.Add(cur);
            cur = cur.Parent;
        }
        if (cur == startNode) path.Add(startNode);
        path.Reverse();

        // reveal 1-by-1
        grid.Path = new List<Node>();
        for (int i = 0; i < path.Count; i++)
        {
            grid.Path.Add(path[i]);
            yield return new WaitForSeconds(stepDelay * 2f);
        }
    }

    int GetDistance(Node nodeA, Node nodeB)
    {
        int distX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int distY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        if (distX > distY) return 14 * distY + 10 * (distX - distY);
        return 14 * distX + 10 * (distY - distX);
    }

}
