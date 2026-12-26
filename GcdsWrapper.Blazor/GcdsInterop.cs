using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GcdsWrapper.Blazor;

internal sealed class GcdsInterop(IJSRuntime js) : IAsyncDisposable
{
    private IJSObjectReference? module;
    private IJSObjectReference? subscription;
    private IDisposable? reference;

    private const string ModulePath = "./_content/GcdsWrapper.Blazor/gcdsInterop.js";

    public async ValueTask InvokeAsync(string identifier, params object?[] args)
    {
        try
        {
            module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
            await module.InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException)
        {
            // The circuit ended before the browser could complete the call.
        }
    }

    public async Task ListenAsync(string identifier, ElementReference element, object events,
        IDisposable receiver, string? callback = null)
    {
        reference = receiver;
        try
        {
            module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
            object[] args = callback is null ? [element, events, receiver] : [element, events, receiver, callback];
            subscription = await module.InvokeAsync<IJSObjectReference>(identifier, args);
        }
        catch (JSDisconnectedException)
        {
            // The circuit ended before the listener could be registered.
            reference.Dispose();
            reference = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (subscription is not null)
            {
                await subscription.InvokeVoidAsync("dispose");
                await subscription.DisposeAsync();
            }
            if (module is not null) await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The browser is no longer available for cleanup.
        }
        finally
        {
            reference?.Dispose();
        }
    }
}
