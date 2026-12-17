using System;

namespace PredatorPreySim;

public class Sheep
{
    Random rng = new Random();
    // x location
    public int x;
    // y location
    public int y;
    // amount of energy the sheep has
    public int energy;

    public Sheep(int x, int y, int energy = 50)
    {
        this.x = x;
        this.y = y;
        this.energy = energy;
    }

    // This method moves the sheep object. It generates a number between -1 and 1 for each x and y locations
    // and assigns it to the coordinates of the sheep's x and y 

    public void Move(World world)
    {
        int delta_x = rng.Next(-1, 2);
        int delta_y = rng.Next(-1, 2);
        this.x = Math.Clamp(this.x + delta_x, 0, world.Width - 1);
        this.y = Math.Clamp(this.y + delta_y, 0, world.Height - 1);
    }

    // This method where each sheep eats the grass

    public void Act(World world)
    {
        this.energy -= 1;
        if (this.energy <= 0)
        {
            world.SheepList.Remove(this);
            return;
        }
        if (EatGrass(world) == false)
        {
            if (Reproduce(world) == false)
            {
                Move(world);
            }
        }
    }

    public bool EatGrass(World world)
    {
        int SheepX = this.x;
        int SheepY = this.y;
        if (world.Grass[SheepX, SheepY] == true)
        {
            this.energy += 10;
            world.Grass[SheepX, SheepY] = false;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool Reproduce(World world)
    {
        if (this.energy >= 60)
        {
            this.energy -= 30;
            Sheep sheep = new Sheep(this.x, this.y);
            world.SheepList.Add(sheep);
            return true;
        }
        else
        {
            return false;
        }
    }

}