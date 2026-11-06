using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace ParticleLife2D.Core.FileIO;

public class TaskWrapper<TResult>
{
    private Task<TResult>? _task;
    private TResult? _result;
    private CancellationTokenSource? _cts;
    private bool _isTaskCompletedSuccessfully;
    private bool _isTaskFaulted;
    private bool _isTaskCanceled;
    private Exception? _exception;

    public bool IsNextTaskAvailable => _task is null;
    public bool IsTaskRunning => _task is { IsCompleted: false };
    public bool IsTaskCompleted => _task is { IsCompleted: true };
    public bool IsTaskCompletedSuccessfully => _isTaskCompletedSuccessfully;
    public bool IsTaskFaulted => _isTaskFaulted;
    public bool IsTaskCanceled => _isTaskCanceled;

    /// <summary>
    /// Gets the result of the task.
    /// </summary>
    /// <remarks>
    /// You should always check for null value ​​in this property,
    /// unless you are certain that the task's function will not return a null value
    /// or the type T is a non-nullable value type.
    /// </remarks>
    public TResult Result => _result!;

    /// <summary>
    /// Gets the exception that thrown by task.
    /// </summary>
    /// <remarks>You can check this property if the task is faulted.</remarks>
    public Exception? Exception => _exception;

    public TaskWrapper()
    {
        _task = null;
        _result = default;
        _cts = null;
        _isTaskCompletedSuccessfully = false;
        _isTaskFaulted = false;
        _isTaskCanceled = false;
    }

    /// <summary>
    /// Activates a new task. A new task can only be activated when there is not any preserved task.
    /// </summary>
    /// <param name="function">The work of the task.</param>
    /// <returns>True if a new task is activated successfully. Otherwise false.</returns>
    public bool Begin(Func<CancellationToken, TResult> function)
    {
        ArgumentNullException.ThrowIfNull(function);

        // A new task can only be activated when there is not any preserved task.
        if (IsNextTaskAvailable)
        {
            CancellationTokenSource cts = new();

            try
            {
                _task = Task.Run(() => function.Invoke(cts.Token), cts.Token);
                _cts = cts;
                ResetResults();
                return true;
            }
            catch
            {
                cts.Dispose();
                _task = null;
                _cts = null;
                throw;
            }
        }

        return false;
    }

    /// <inheritdoc cref="Begin(Func{CancellationToken, TResult})"/>
    /// <param name="asyncFunction">
    /// A factory function that generates an asynchronous task.
    /// </param>
    public bool Begin(Func<CancellationToken, Task<TResult>> asyncFunction)
    {
        ArgumentNullException.ThrowIfNull(asyncFunction);

        // A new task can only be activated when there is not any preserved task.
        if (IsNextTaskAvailable)
        {
            CancellationTokenSource cts = new();

            try
            {
                Task<TResult> task = asyncFunction.Invoke(cts.Token)
                    ?? throw new NullReferenceException("The factory function returns a null reference.");

                _task = task;
                _cts = cts;
                ResetResults();
                return true;
            }
            catch
            {
                cts.Dispose();
                _task = null;
                _cts = null;
                throw;
            }
        }

        return false;
    }

    /// <summary>
    /// Check the status of the task.
    /// If the task is completed, the result of the task will be taken, and the task will be discarded.
    /// </summary>
    /// <returns>True if the task is checked completed. Otherwise false.</returns>
    public bool Update()
    {
        if (IsTaskCompleted)
        {
            _isTaskCompletedSuccessfully = _task!.IsCompletedSuccessfully;
            _isTaskFaulted = _task.IsFaulted;
            _isTaskCanceled = _task.IsCanceled;

            try
            {
                _result = _task.GetAwaiter().GetResult();
                _exception = null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                _result = default;
                _exception = ex;
            }

            _cts?.Dispose();
            _task = null;
            _cts = null;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Cancels an executing task.
    /// </summary>
    /// <remarks>
    /// The status of the task is still not checked even if you call this method.
    /// </remarks>
    public void Cancel()
    {
        _cts?.Cancel();
    }

    public void ClearResult()
    {
        ResetResults();
    }

    private void ResetResults()
    {
        _result = default;
        _isTaskCompletedSuccessfully = false;
        _isTaskFaulted = false;
        _isTaskCanceled = false;
        _exception = null;
    }
}
