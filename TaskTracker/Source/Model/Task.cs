using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskTracker.Source.Model;

public record Task
{
    int Id;
    string Name;
    DateTime CreatedDate;

    DateTime UpdatedData;

    TaskState State;        
}