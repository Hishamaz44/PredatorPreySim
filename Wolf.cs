using System;

namespace PredatorPreySim;

public class Wolf
{
    Random rng = new Random();
    // x location
    public int x;
    // y location
    public int y;
    // amount of energy the Wolf has
    public int energy;

    public Wolf(int x, int y, int energy = 50)
    {
        this.x = x;
        this.y = y;
        this.energy = energy;
    }

    // This method moves the Wolf object. It generates a number between -1 and 1 for each x and y locations
    // and assigns it to the coordinates of the Wolf's x and y 

    public void Move(World world)
    {
        int delta_x = rng.Next(-1, 2);
        int delta_y = rng.Next(-1, 2);
        this.x = Math.Clamp(this.x + delta_x, 0, world.Width - 1);
        this.y = Math.Clamp(this.y + delta_y, 0, world.Height - 1);
    }


    public void Act(World world)
    {
        this.energy -= 1;
        if (KilledByStarvation(world) == false)
        {
            if (EatSheep(world) == false)
            {
                if (Reproduce(world) == false)
                {
                    Move(world);
                }
            }
        }

    }

    public bool EatSheep(World world, int energyIncrease = 30)
    {
        for (int i = 0; i < world.SheepList.Count; i++)
        {
            Sheep sheep = world.SheepList[i];
            if (sheep.x == this.x && sheep.y == this.y)
            {
                world.SheepList.Remove(sheep);
                this.energy += energyIncrease;
                return true;
            }
        }
        return false;
    }

    public bool Reproduce(World world)
    {
        if (this.energy >= 60)
        {
            this.energy -= 30;
            Wolf wolf = new Wolf(this.x, this.y);
            world.WolfList.Add(wolf);
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool KilledByStarvation(World world)
    {
        if (this.energy <= 0)
        {
            world.WolfList.Remove(this);
            return true;
        }
        else
        {
            return false;
        }
    }




}