using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskTracker.options;
using TaskTracker.Source.FileHandler;
using TaskTracker.Source.Options;
using TaskTracker.Source.TaskActions;

namespace TaskTracker;

public class App
{
    public static ITaskTrackActions? TrackActions;
    public FileHandler? _handler;
    public ITaskTrackActions? _TrackTask;
    public ILogger? _logger;

    public App(ILogger<TaskTrackActions> _logger, IOptions<TaskTrackerOptions> options)
    {

    }

    public async Task Execute(string[] args)
    {
        _TrackTask = new TaskTrackActions(_handler, _logger);
        if (args.Length < 0)
            return;
        Menu(args);
        _logger.LogInformation("Finished");
        await Task.CompletedTask;

    }
    public void Menu(string[] args)
    {
        if (args[0].Contains(TaskActions.Add))
        {
            HandleAddTask(args);
        }
        else if (args[0].Contains(TaskActions.Update))
        {
            HandleUpdateTask(args);
        }
        else if (args[0].Contains(TaskActions.Delete))
        {
            HandleDeleteTask(args);
        }
        else if (args[0].Contains(TaskActions.MarkInProgress))
        {
            HandleMarkInProgressTask(args);
        }
        else if (args[0].Contains(TaskActions.MarkDone))
        {
            HandleMarkDoneTask(args);
        }
        else if (args[0].Contains(TaskActions.List))
        {
            RenderListMenu(args[..1]);
        }
        else if (args[0].Contains(TaskActions.Help))
        {
            _TrackTask!.PrintHelp();
        }
    }

    private void HandleAddTask(string[] args)
    {
        _TrackTask!.AddTask(args[1]);
    }

    private void HandleUpdateTask(string[] args)
    {
        _TrackTask!.UpdateTask(args);
    }

    private void HandleDeleteTask(string[] args)
    {
        if (int.TryParse(args[1], out int result))
        {
            _TrackTask!.DeleteTask(result);
        }
    }

    private void HandleMarkInProgressTask(string[] args)
    {
        if (int.TryParse(args[1], out int result))
        {
            _TrackTask!.DeleteTask(result);
        }
    }

    private void HandleMarkDoneTask(string[] args)
    {
        if (int.TryParse(args[1], out int result))
        {
            _TrackTask!.DeleteTask(result);
        }
    }

    private void RenderListMenu(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Write(_TrackTask!.PrintList());
        }
        else if (args[1].Contains(TaskActions.Done))
        {
            Console.Write(_TrackTask!.PrintListDone());
        }
        else if (args[1].Contains(TaskActions.Todo))
        {
            Console.Write(_TrackTask!.PrintListTodo());
        }
        else if (args[1].Contains(TaskActions.InProgress))
        {
            Console.Write(_TrackTask!.PrintInProgress());
        }
    }
}
