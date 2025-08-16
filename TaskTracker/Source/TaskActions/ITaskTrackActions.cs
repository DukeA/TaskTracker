using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskTracker.Source.TaskActions;

public interface ITaskTrackActions
{
    public void AddTask(string args);

    public void UpdateTask(string[] args);

    public void DeleteTask(int args);

    public void MarkTaskInProgress(int args);

    public void MarkTaskAsDone(int args);

    public string PrintList();

    public string PrintListDone();

    public string PrintListTodo();

    public string PrintInProgress();

    public string PrintHelp();
}
