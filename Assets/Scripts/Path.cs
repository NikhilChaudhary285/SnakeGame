using System;
using System.Collections.Generic;
using UnityEngine;

public class Path
{
    // Delegate used to pass positions to next tail
    public Action<Vector3> outPosition;

    // Stores movement history
    private Queue<Vector3> positions = new Queue<Vector3>();

    // Distance between tail segments
    private const int maxPositions = 10;

    public void AddPosition(Vector3 position)
    {
        positions.Enqueue(position);

        if (positions.Count > maxPositions)
        {
            Vector3 nextPos = positions.Dequeue();
            outPosition?.Invoke(nextPos);
        }
    }
}
