using System.Collections.Generic;
using UnityEngine;

public static class Algorithms
{
    public static List<Vector2> PolygonPavelValtr(int nSides, Vector2 sizeMin, Vector2 maxSize)
    {
        List<float> valuesX = new(nSides);
        List<float> valuesY = new(nSides);

        for (int i = 0; i < nSides; i++)
        {
            float magnitude = Mathf.Lerp(sizeMin.x, maxSize.x, Random.value);
            valuesX.Add((Random.value - 0.5f) * magnitude);

            magnitude = Mathf.Lerp(sizeMin.y, maxSize.y, Random.value);
            valuesY.Add((Random.value - 0.5f) * magnitude);
        }

        valuesX.Sort();
        valuesY.Sort();

        List<float> relX = new(nSides);
        List<float> relY = new(nSides);

        Vector2 min = new(valuesX[0], valuesY[0]);
        Vector2 max = new(valuesX[nSides - 1], valuesY[nSides - 1]);

        float prevLeft = min.x;
        float prevRight = max.x;

        float prevBtm = min.y;
        float prevTop = max.y;

        for (int i = 0; i < nSides; i++)
        {
            float x = valuesX[i];
            float y = valuesY[i];

            bool compareFromMin = Random.value < 0.5f;

            relX.Add(compareFromMin ? x - prevLeft : prevRight - x);

            if (compareFromMin) prevLeft = x;
            else prevRight = x;

            compareFromMin = Random.value < 0.5f;

            relY.Add(compareFromMin ? y - prevBtm : prevTop - y);

            if (compareFromMin) prevBtm = y;
            else prevTop = y;
        }

        ListUtils.ShuffleFisherYates(relY);

        List<Vector2> relPointsSorted = new(nSides);
        for (int i = 0; i < nSides; i++)
        {
            float x = relX[i];
            float y = relY[i];

            relPointsSorted.Add(new Vector2(x, y));
        }

        relPointsSorted.Sort((a, b) => Mathf.Atan2(a.y, a.x).CompareTo(Mathf.Atan2(b.y, b.x)));

        List<Vector2> points = new(nSides);

        Vector2 pointsMin = Vector2.positiveInfinity;
        Vector2 pointCurr = Vector2.zero;

        for (int i = 0; i < nSides; i++)
        {
            Vector2 relPoint = relPointsSorted[i];

            points.Add(pointCurr);

            pointCurr += relPoint;
            pointsMin = Vector2.Min(pointCurr, pointsMin);
        }

        Vector2 translation = new(
            Random.Range(-3.0f, 3.0f),
            Random.Range(-3.0f, 3.0f)
        );

        Vector2 offset = min - pointsMin;
        for (int i = 0; i < nSides; i++) points[i] += offset + translation;

        return points;
    }
}
