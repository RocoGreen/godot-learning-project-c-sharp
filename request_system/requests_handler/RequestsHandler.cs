using System.Collections.Generic;
using Godot;

namespace Game.RequestSystem;

public partial class RequestsHandler<TRequest> : RefCounted 
    where TRequest : Request
{
    public delegate void AddedRequestDelegate(TRequest addedRequest);
    public delegate void RemovedRequestDelegate(TRequest removedRequest);

    public event AddedRequestDelegate AddedRequest;
    public event RemovedRequestDelegate RemovedRequest;

    public readonly List<TRequest> Requests = [];

    public bool AddRequest(TRequest requestToAdd)
    {
        if (requestToAdd is null)
        {
            GD.PushError("Parameter `requestToAdd` is null.");
            return false;
        }
        
        if (Requests.Contains(requestToAdd))
        {
            GD.PushError("Parameter `requestToAdd` already is in `Requests` array property.");
            return false;
        }

        Requests.Add(requestToAdd);
        AddedRequest?.Invoke(requestToAdd);

        return true;
    }

    public bool RemoveRequest(TRequest requestToRemove)
    {
        if (requestToRemove is null)
        {
            GD.PushError("Parameter `requestToRemove` is null.");
            return false;
        }
        
        if (!Requests.Contains(requestToRemove))
        {
            GD.PushError("Parameter `requestToRemove` is not in `Requests` array property.");
            return false;
        }

        Requests.Remove(requestToRemove);
        RemovedRequest?.Invoke(requestToRemove);

        return true;
    }
}
