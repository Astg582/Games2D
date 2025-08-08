using UnityEngine;
using System.Collections.Generic;

public class Render2D : MonoBehaviour
{
    public static Render2D Instance;

    private List<SpriteRenderer> renderQueue = new List<SpriteRenderer>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void LateUpdate()
    {
        UpdateSorting();
    }

    void UpdateSorting()
    {
        renderQueue.Clear();
        SpriteRenderer[] all = GameObject.FindObjectsOfType<SpriteRenderer>();
        renderQueue.AddRange(all);

        renderQueue.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        for (int i = 0; i < renderQueue.Count; i++)
        {
            renderQueue[i].sortingOrder = i;
        }
    }
}
