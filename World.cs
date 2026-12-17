using System.Collections.Generic;
using System;


namespace PredatorPreySim;

public class World
{
    public int Width;
    public int Height;
    public bool[,] Grass;
    public List<Sheep> SheepList;
    public List<Wolf> WolfList;

    public World(int Width, int Height)
    {
        this.Width = Width;
        this.Height = Height;
        this.Grass = new bool[Width, Height];
        this.SheepList = new List<Sheep>();
        this.WolfList = new List<Wolf>();
    }
    Random rng = new Random();
    public void SeedWorld(int wolfAmount, int sheepAmount, double grassFrequency)
    {
        // populate grass in this world based on grass frequency for all tiles in the simulation
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                if (rng.NextDouble() < grassFrequency)
                {
                    Grass[i, j] = true;
                }
            }
        }

        // populate world with Sheep
        for (int i = 0; i < sheepAmount; i++)
        {
            int randomX = rng.Next(0, Width);
            int randomY = rng.Next(0, Height);
            Sheep sheep = new Sheep(randomX, randomY);
            SheepList.Add(sheep);

        }
        // populate world with Wolves
        for (int i = 0; i < wolfAmount; i++)
        {
            int randomX = rng.Next(0, Width);
            int randomY = rng.Next(0, Height);
            Wolf wolves = new Wolf(randomX, randomY);
            WolfList.Add(wolves);
        }
    }

    public void Tick()
    {
        for (int i = SheepList.Count - 1; i >= 0; i--)
        {
            SheepList[i].Act(this);
        }

        for (int i = WolfList.Count - 1; i >= 0; i--)
        {
            WolfList[i].Act(this);
        }

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                if (rng.NextDouble() < 0.02 && Grass[i, j] == false)
                {
                    Grass[i, j] = true;
                }
            }
        }
    }
}

