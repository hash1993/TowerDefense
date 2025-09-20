/*using UnityEngine;

public class Waypoints : MonoBehaviour {

	public static Transform[] points;

	void Awake ()
	{
		points = new Transform[transform.childCount];
		for (int i = 0; i < points.Length; i++)
		{
			points[i] = transform.GetChild(i);
		}
	}

}
*/
using UnityEngine;

public class Waypoints : MonoBehaviour
{
    public static Transform[] spawnPoints;   // har path ka root = spawn point
    public static Transform[][] paths;       // har path ke waypoints

    void Awake()
    {
        int pathCount = transform.childCount;

        spawnPoints = new Transform[pathCount];
        paths = new Transform[pathCount][];

        for (int p = 0; p < pathCount; p++)
        {
            Transform pathParent = transform.GetChild(p);
            spawnPoints[p] = pathParent;  // root = spawn point

            paths[p] = new Transform[pathParent.childCount];
            for (int i = 0; i < pathParent.childCount; i++)
            {
                paths[p][i] = pathParent.GetChild(i); // children = waypoints
            }
        }
    }
}

