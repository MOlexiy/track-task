namespace TrackTask.Domain.Enums;

/// <summary>
/// Role of a user within a specific engineering project.
/// </summary>
public enum ProjectRole
{
    Viewer = 0,
    Engineer = 1,
    Manager = 2,
    Owner = 3
}

/// <summary>
/// Lifecycle status of an engineering project.
/// </summary>
public enum ProjectStatus
{
    Planned = 0,
    Active = 1,
    OnHold = 2,
    Completed = 3,
    Archived = 4
}

/// <summary>
/// Workflow status of a task within a project.
/// </summary>
public enum TaskItemStatus
{
    Todo = 0,
    InProgress = 1,
    InReview = 2,
    Done = 3,
    Cancelled = 4
}

/// <summary>
/// Priority level of a task.
/// </summary>
public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}
