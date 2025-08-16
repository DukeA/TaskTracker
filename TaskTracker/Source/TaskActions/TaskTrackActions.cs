using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TaskTracker.Source.FileHandler;

namespace TaskTracker.Source.TaskActions;

public class TaskTrackActions : ITaskTrackActions
{

    public ILogger _logger;
    public IFileHandler _fileHandler;

    public TaskTrackActions(IFileHandler handler, ILogger logger)
    {
        _logger = logger;
        _fileHandler = handler;

    }

    public void AddTask(string args)
    {
        throw new NotImplementedException();
    }

    public void DeleteTask(int args)
    {
        throw new NotImplementedException();
    }

    public void MarkTaskAsDone(int args)
    {
        throw new NotImplementedException();
    }

    public void MarkTaskInProgress(int args)
    {
        throw new NotImplementedException();
    }

    public string PrintHelp()
    {
        throw new NotImplementedException();
    }

    public string PrintInProgress()
    {
        throw new NotImplementedException();
    }

    public string PrintList()
    {
        throw new NotImplementedException();
    }

    public string PrintListDone()
    {
        throw new NotImplementedException();
    }

    public string PrintListTodo()
    {
        throw new NotImplementedException();
    }

    public void UpdateTask(string[] args)
    {
        throw new NotImplementedException();
    }
}
