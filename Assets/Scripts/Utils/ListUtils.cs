using System.Collections.Generic;
using UnityEngine;

public static class ListUtils
{
    public static void ShuffleFisherYates<T>(this List<T> list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            int iNew = Random.Range(0, i + 1);

            T tmp = list[i];

            list[i] = list[iNew];
            list[iNew] = tmp;
        }
    }
}
