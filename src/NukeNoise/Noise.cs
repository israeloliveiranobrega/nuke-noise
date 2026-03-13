using System.Runtime.CompilerServices;
using static System.Formats.Asn1.AsnWriter;

namespace NukeNoise;

public class Noise
{
    public static int[][] GenerateWhiteNoise(int length = 250)
    {
        List<int[]> graph = [];
        
        for (int y = 1; y < length; y++)
        {
            List<int> row = [];
            for (int x = 0; x < length; x++)
            {
                Random random = new();

                row.Add(random.Next(0, 255));
            }
            graph.Add([..row]);
        }

        return [..graph];
    }

    public static int[][] GerateNoiseMap(int seed, int length = 500, int scaleMultiply = 100,int skip = 10)
    {
        int[][] map = new int[length][];

        for (int y = 0; y < length; y++)
        {
            map[y] = new int[length];

            for (int x = 0; x < length; x++)
            {
                double valueX = x / skip;
                double valueY = y / skip;

                int x0 = (int)Math.Floor(valueX);
                int x1 = x0 + 1;
                int y0 = (int)Math.Floor(valueY);
                int y1 = y0 + 1;

                double tx
            }
        }

        return smoothMap;
    }

    public static int[][] GerateWeightMap(int seed, int length = 500, int skip = 10)
    {
        List<int[]> map = [];

        int time = length/skip;

        for (int y = 1; y < time; y++)
        {
            List<int> row = [];
            for (int x = 0; x < time; x++)
            {
                row.Add(SetWeightPoint(y,x, seed));
            }

            map.Add([.. row]);
        }

        return [.. map];
    }

    public static int SetWeightPoint(int pointX, int pointY, int seed)
    {
        uint h = (uint)seed + 374761393U + (uint)pointY * 3266489917U + (uint)pointX * 668265263U;
        h = (h ^ (h >> 13)) * 1274126177U;
        h ^= h >> 16;

        return (int)(h % 256);
    }

}
    //private int[] RowGenerator(int seed)
    //{
    //    List<int> coluns = [];
    //    List<int[]> rows = [];
    //    Random random = new(seed);

    //    List<int> onTopRows = [];

    //    List<int> backRows = [];

    //    int firsStep;

    //    if (random.NextDouble() >= 0.55)
    //    {
    //        firsStep = 1;
    //    }
    //    else
    //    {
    //        firsStep = 0;
    //    }

    //    coluns.Add(firsStep);

    //    for (int y = 0; y < 500; y++)
    //    {
    //        for (int x = 0; x < 500; x++)
    //        {
    //            if(rows[y])
    //            double transitionProbability = random.NextDouble();

    //            double currentProbability = CurrentProbability(onTopRows.ToArray(), backRows.ToArray());

    //            int step = 0;

    //            if (transitionProbability >= currentProbability)
    //            {
    //                step = 1;
    //            }

    //            coluns.Add(step);

    //            if (step == 1)
    //            {
    //                backRows.Add(step);
    //            }
    //            else
    //            {
    //                backRows.Clear();
    //            }
    //        }

    //        rows.Add(coluns.ToArray());
    //        coluns.Clear();
    //    }
        

    //    return coluns.ToArray();
    //}

    //private double CurrentProbability(int[] onTop, int[] back)
    //{
    //    int strongForce = CheckStrongForce(onTop);
    //    int weakForce = CheckWeakForce(back);

    //    double rawResult = (strongForce - weakForce) * 0.1;

    //    // Standardizes the probability between 5% and 95%
    //    return Math.Clamp(rawResult, 0.05, 0.95);
    //}

    //private int CheckStrongForce(int[] parameters)
    //{
    //    int totalSum = 0;

    //    foreach (int parameter in parameters)
    //    {
    //        if(parameter > 0)
    //            totalSum += 20;
    //    }

    //    return totalSum;
    //}
    //private int CheckWeakForce(int[] parameters)
    //{
    //    int totalSum = 0;

    //    foreach (int parameter in parameters)
    //    {
    //        if (parameter > 0)
    //            totalSum += 7;
    //    }

    //    return totalSum;
    //}