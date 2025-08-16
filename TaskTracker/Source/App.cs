using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaskTracker.options;
using TaskTracker.Source.FileHandler;
using TaskTracker.Source.Model;
using TaskTracker.Source.Options;
using TaskTracker.Source.TaskActions;

namespace TaskTracker;

public class App
{
    public ITaskTrackActions _trackTask;
    public ILogger _logger;

    public App(ILogger<TaskTrackActions> _logger, IOptions<TaskTrackerOptions> options)
    {
        var _handler = new FileHandler(options, _logger);
        _trackTask = new TaskTrackActions(_handler, _logger);
    }

    public async Task Execute(string[] args)
    {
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
            _trackTask!.PrintHelp();
        }
    }

    private void HandleAddTask(string[] args)
    {
        try
        {
            _trackTask!.AddTask(args[1]);
        }
        catch (Exception exp)
        {
            _logger.LogError(exp.Message);
        }

    }

    private void HandleUpdateTask(string[] args)
    {
        _trackTask!.UpdateTask(args);
    }

    private void HandleDeleteTask(string[] args)
    {
        if (int.TryParse(args[1], out int result))
        {
            _trackTask!.DeleteTask(result);
        }
    }

    private void HandleMarkInProgressTask(string[] args)
    {
        if (int.TryParse(args[1], out int result))
        {
            _trackTask!.MarkTaskInProgress(result);
        }
    }

    private void HandleMarkDoneTask(string[] args)
    {
        if (int.TryParse(args[1], out int result))
        {
            _trackTask!.MarkTaskAsDone(result);
        }
    }

    private void RenderListMenu(string[] args)
    {
        if (args.Length == 1)
        {
            Console.WriteLine("All Tasks");
            Console.Write(_trackTask!.PrintList());
        }
        else if (args[1].Contains(TaskActions.Done))
        {
            Console.WriteLine("All Tasks, with Done");
            Console.Write(_trackTask!.PrintList(TaskState.Done));
        }
        else if (args[1].Contains(TaskActions.Todo))
        {
            Console.WriteLine("All Tasks, with Todo");
            Console.Write(_trackTask!.PrintList(TaskState.Created));
        }
        else if (args[1].Contains(TaskActions.InProgress))
        {
            Console.WriteLine("All Tasks, with INprogress");
            Console.Write(_trackTask!.PrintList(TaskState.InProgress));
        }
    }
}
