namespace ProjectConnection.Helpers;

public class DispatchHelpers
{
    public Task RunOnMainThreadAsync(Action action)
    {
        var dispatcherQueue = App.MainDispatcherQueue ??
                              throw new InvalidOperationException("The main window dispatcher is not initialized.");

        if (dispatcherQueue.HasThreadAccess)
        {
            action();
            return Task.CompletedTask;
        }

        var completion = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        if (!dispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    action();
                    completion.TrySetResult(true);
                }
                catch (Exception ex)
                {
                    completion.TrySetException(ex);
                }
            }))
        {
            completion.TrySetException(
                new InvalidOperationException("Failed to enqueue settings window creation."));
        }

        return completion.Task;
    }

    public Task<T> RunOnMainThreadAsync<T>(Func<Task<T>> action)
    {
        var dispatcherQueue = App.MainDispatcherQueue ??
                              throw new InvalidOperationException("The main window dispatcher is not initialized.");

        if (dispatcherQueue.HasThreadAccess)
            return action();

        var completion = new TaskCompletionSource<T>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        if (!dispatcherQueue.TryEnqueue(async () =>
            {
                try
                {
                    completion.TrySetResult(await action());
                }
                catch (Exception ex)
                {
                    completion.TrySetException(ex);
                }
            }))
        {
            completion.TrySetException(
                new InvalidOperationException("Failed to enqueue UI work."));
        }

        return completion.Task;
    }
}
