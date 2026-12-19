using Godot;

namespace Game.Entities.Playables.Mercy.Components.Weapons;

[GlobalClass, Tool]
public partial class PlayableMercyWeaponsManagerComponent : Node
{
    public delegate void SwappedToStaffDelegate();
    public delegate void SwappedToPistolDelegate();

    public event SwappedToStaffDelegate SwappedToStaff;
    public event SwappedToPistolDelegate SwappedToPistol;

    [ExportGroup("Manager Settings")]
    [Export]
    public PlayableMercyWeapon WeaponHeld { 
        get => field;

        private set
        {
            if (field == value)
            {
                return;
            }

            field = value;

            switch (value)
            {
                case PlayableMercyWeapon.Staff:
                    SwappedToStaff?.Invoke();
                    break;
                
                case PlayableMercyWeapon.Pistol:
                    SwappedToPistol?.Invoke();
                    break; 
            }
        } 
    } = PlayableMercyWeapon.Staff;

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (!Input.IsActionJustReleased("previous_weapon") & !Input.IsActionJustReleased("next_weapon"))
        {
            return;
        }

        ToggleWeaponHeld();
    }

    private void ToggleWeaponHeld()
    {
        switch (WeaponHeld)
        {
            case PlayableMercyWeapon.Staff:
                WeaponHeld = PlayableMercyWeapon.Pistol;
                break;
            
            case PlayableMercyWeapon.Pistol:
                WeaponHeld = PlayableMercyWeapon.Staff;
                break;
        }
    }
}