using Godot;
using System;

public partial class Crop : Harvestable
{
    [Export] public bool grown {get;set;} = false;

    private double time = 0;


    public override void _Ready()
    {
        base._Ready();
        jobType = Colony.Job.Farmer;
    }
    public override void _Process(double delta)
    {
        if (grown) return;
        time += delta;

        if (time >= 5.0)
        {
            Grow();
        }
        // future logic to update sprite based on time
    }

    protected override void MatchType()
    {
        switch (productionType)
        {
            case (Colony.ResourceType.Wheat):
                rewardAmount = GD.RandRange(1,3);
                break;
        }
    }

    private void Grow()
    {
        grown = true;
        CreateTask();
    }
}
