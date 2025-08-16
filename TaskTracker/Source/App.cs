using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskTracker.options;
using TaskTracker.Source.TaskActions;

namespace TaskTracker;

public class App(ILogger<TaskTrackActions> _logger, IOptions<TaskTrackerOptions> options)
{
    public static ITaskTrackActions? TrackActions;
    public ITaskTrackActions _TrackTask;
    public ILogger _logger;

    public App(ITaskTrackActions trackTask, )
    {
        _TrackTask = trackTask;
    }

    public async Task Execute(string[] args)
    {

    }

    public void Menu(string[] args)
    {

    }
}
