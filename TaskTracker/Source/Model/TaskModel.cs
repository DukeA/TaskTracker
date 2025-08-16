using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TaskTracker.Source.Model;

public class TaskModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("createdDate")]
    public DateTime CreatedDate { get; set; }

    [JsonPropertyName("updatedDate")]
    public DateTime UpdatedDate { get; set; }

    [JsonPropertyName("state")]
    public TaskState State { get; set; }

    [JsonConstructor]
    public TaskModel() { }

    public TaskModel(int id,
    string name,
    DateTime date,
    TaskState state)
    {
        Id = id;
        Name = name;
        CreatedDate = date;
        UpdatedDate = date;
        State = state;
    }
    public void UpdateState(DateTime updateTime, TaskState updatedState)
    {
        UpdatedDate = updateTime;
        State = updatedState;
    }

    public void UpdateTaskName(DateTime updatedTime, string name)
    {
        UpdatedDate = updatedTime;
        Name = name;
    }

    public override string ToString()
    {
        return $"{this.Id}:{this.State},{this.Name},CreatedDated" +
        $"{this.CreatedDate},UpdatedDated:{this.UpdatedDate}\n";
    }
}