using System.Collections.Generic;
using Game.Libraries.CollisionMask;

namespace Game.Entities;

public static class EntityUtils
{
    public static string[] GetConfigurationWarnings(IEntity ofEntity, bool ignoreInvalidTeam = false)
    {
        List<string> warnings = [];

        if (string.IsNullOrEmpty(ofEntity.DebugName))
        {
            warnings.Add("Property `DebugName` is an empty string.");
        }

        if (ofEntity.Team == EntityTeam.InvalidTeam & !ignoreInvalidTeam)
        {
            warnings.Add("Property `Team` is `EntityTeam.InvalidTeam`.");
        }

        if (!ofEntity.Body.GetCollisionLayerValue((int)CollisionMaskLibrary.Entities))
        {
            warnings.Add("Property `CollisionLayer` does not include `entities` layer.");
        }

        if (!ofEntity.Body.GetCollisionMaskValue((int)CollisionMaskLibrary.Entities))
        {
            warnings.Add("Property `CollisionMask` does not include `entities` layer.");
        }

        if (!ofEntity.Body.GetCollisionMaskValue((int)CollisionMaskLibrary.Obstacles))
        {
            warnings.Add("Property `CollisionMask` does not include `obstacles` layer.");
        }

        return warnings.ToArray();
    }
}