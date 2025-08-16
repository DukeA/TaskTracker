using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskTracker.Source.TaskActions;

public interface ITaskTrackActions
{
    public Task AddTask(string args);

    public Task UpdateTask(string args);

    public Task DeleteTask(string args);

    public Task MarkTaskInProgress(string args);

    public Task MarkTaskAsDone(string args);
}
