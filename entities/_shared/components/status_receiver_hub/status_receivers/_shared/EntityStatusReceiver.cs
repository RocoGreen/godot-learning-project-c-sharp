using System.Collections.Generic;
using Godot;
using Game.Entities.Components;

namespace Game.Entities.Statuses;

[Tool]
public abstract partial class EntityStatusReceiver<TRequest> : Node
    where TRequest : EntityStatusRequest
{
    private EntityStatusReceiverHubComponent _hub;

    public delegate void StatusActivatedDelegate(TRequest byRequest);
    public delegate void StatusDeactivatedDelegate(TRequest lastRequest);
    public delegate void StatusRequestAddedDelegate(TRequest addedRequest);
    public delegate void StatusRequestRemovedDelegate(TRequest removedRequest);

    public event StatusActivatedDelegate Activated;
    public event StatusDeactivatedDelegate Deactivated;

    public event StatusRequestAddedDelegate StatusRequestAdded;
    public event StatusRequestRemovedDelegate StatusRequestRemoved;

    protected readonly List<TRequest> StatusRequests = [];

    [Export]
    protected EntityStatusReceiverHubComponent Hub { 
        get => _hub; 

        private set
        {
            _hub = value;

            UpdateConfigurationWarnings();
        }  
    }

    public override void _Ready()
    {
        if (!Engine.IsEditorHint()) 
        {
            if (Hub is null)
            {
                GD.PushError("Property `Hub` is null.");
            }
        }
    }

    public override string[] _GetConfigurationWarnings()
    {
        List<string> warnings = [];

        if (Hub is null) 
        {
            warnings.Add("Property `Hub` is null.");
        }
        
        return warnings.ToArray();
    }

    public bool AddStatusRequest(TRequest requestToAdd)
    {
        if (requestToAdd is null)
        {
            GD.PushError("Parameter `requestToAdd` is null.");
            return false;
        }
            
        if (!requestToAdd.IsValid())
        {
            GD.PushError("Parameter `requestToAdd` is not valid.");
            return false;
        }

        StatusRequests.Add(requestToAdd);
        StatusRequestAdded?.Invoke(requestToAdd);

        if (StatusRequests.Count == 1)
        {
            Activated?.Invoke(requestToAdd);
        }

        return true;
    }

    public bool RemoveStatusRequest(TRequest requestToRemove)
    {
        if (requestToRemove is null)
        {
            GD.PushError("Parameter `requestToRemove` is null.");
            return false;
        }
        
        if (!StatusRequests.Contains(requestToRemove))
        {
            GD.PushError("Parameter `requestToRemove` is not in array property `StatusRequests`.");
            return false;
        }
        
        StatusRequests.Remove(requestToRemove);
        StatusRequestRemoved?.Invoke(requestToRemove);

        if (StatusRequests.Count == 0)
        {
            Deactivated?.Invoke(requestToRemove);
        }
        
        return true;
    }

    public bool IsActivated()
    {
        return StatusRequests.Count > 0;
    }
}
