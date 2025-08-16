using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskTracker.Source.Model;

namespace TaskTracker.Source.TaskActions;

public interface ITaskTrackActions
{
    public void AddTask(string args);

    public void UpdateTask(string[] args);

    public void DeleteTask(int id);

    public void MarkTaskInProgress(int id);

    public void MarkTaskAsDone(int id);

    public string PrintList();

    public string PrintList(TaskState state);

    public string PrintHelp();
}
