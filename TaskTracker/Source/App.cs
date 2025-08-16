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

    public async Task Execute(string[] args)
    {
        _TrackTask = new TaskTrackActions();
        if (args.Length < 0)
            return;
        Menu(args);
        _logger.LogInformation("Finished");
        await Task.CompletedTask;

    }

    public void Menu(string[] args)
    {

    }
}
