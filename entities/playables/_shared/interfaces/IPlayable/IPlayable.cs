using Godot;

namespace Game.Entities;

public interface IPlayable : IEntity
{
    public CharacterBody3D CharacterBody { get; }
}