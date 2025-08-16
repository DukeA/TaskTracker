using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TaskTracker.Source.FileHandler;
using TaskTracker.Source.Model;

namespace TaskTracker.Source.TaskActions;

public class TaskTrackActions : ITaskTrackActions
{

    public ILogger _logger;
    public IFileHandler _fileHandler;
    public List<TaskModel> _tasks;

    public TaskTrackActions(IFileHandler handler, ILogger logger)
    {
        _logger = logger;
        _fileHandler = handler;
        _tasks = _fileHandler.ReadFromFile<List<TaskModel>>();

    }

    public void AddTask(string args)
    {
        var value = _tasks.Count() > 0 ? _tasks[^1].Id + 1 : 1;
        var model = new TaskModel(value, args, DateTime.Now, TaskState.Created);
        _tasks.Add(model);
        _fileHandler.WriteToFile(_tasks);
    }

    public void DeleteTask(int id)
    {
        var filterTask = _tasks.Where((x) => x.Id != id);
        _fileHandler.WriteToFile(filterTask.ToList());
    }

    public void MarkTaskAsDone(int id)
    {
        var task = _tasks.FirstOrDefault(x => x.Id == id);
        if (task == null)
            return;
        task.UpdateState(DateTime.Now, TaskState.Done);
        _fileHandler.WriteToFile(_tasks);
    }

    public void MarkTaskInProgress(int id)
    {
        var task = _tasks.FirstOrDefault(x => x.Id == id);
        if (task == null)
            return;
        task.UpdateState(DateTime.Now, TaskState.InProgress);
        _fileHandler.WriteToFile(_tasks);
    }

    public string PrintHelp()
    {
        return $"------------------------\n" +
               $"---- Help Commands -----\n" +
               $"------------------------\n" +
               $"------------------------\n" +
               $"----   Commands    -----\n" +
               $"------------------------\n" +
               $"- add <Task>         ---\n" +
               $"- update <id> <Task> ---\n" +
               $"- delete <id>        ---\n" +
               $"- mark-in-progress <id> \n" +
               $"- mark-done <id>     ---\n" +
               $"------------------------\n" +
               $"---- Print Commands -----\n" +
               $"------------------------\n" +
               $"- list               ---\n" +
               $"- list done          ---\n" +
               $"- list todo          ---\n" +
               $"- list in-progress   ---\n" +
               $"------------------------\n";
    }

    public string PrintList()
    {
        return string.Join("\n", _tasks.Select(x => x.ToString()).ToList());
    }

    public string PrintList(TaskState state)
    {
        var tasks = _tasks.Where(x => x.State.Equals(state));
        return string.Join("\n", tasks.Select(x => x.ToString()).ToList());
    }

    public void UpdateTask(string[] args)
    {
        var intParse = int.TryParse(args[1], out int id);
        if (intParse)
        {
            var task = _tasks.FirstOrDefault(x => x.Id == id);
            if (task != null)
            {
                task.UpdateTaskName(DateTime.Now, args[^1]);
                _fileHandler.WriteToFile(_tasks);
            }

        }
    }
}
