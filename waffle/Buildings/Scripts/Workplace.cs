using Godot;
using System;
using System.Linq;

public partial class Workplace : Building
{
    [Export] public int maxWorkers {get;set;} = 4;
    [Export] public int currentWorkers {get;set;} = 0;

    public override void _Ready()
    {
        base._Ready();

        GetNode<Label>("Label").Text = buildType.ToString();

        jobType = BuildInfo.buildJobs[buildType];
    }

    public Task GetTask() // for citizens
    {
        if (outgoingTasks.Count == 0) return null;

        Task task = outgoingTasks.First();
        outgoingTasks.Remove(task);
        return task;
    }

}
