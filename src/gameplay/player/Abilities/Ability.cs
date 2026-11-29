using Godot;
using System;
using System.ComponentModel;

[GlobalClass]
public partial class Ability : Resource
{
    [Export] public String name;
    [Export] public Texture2D uiSprite;
    [Export] public Texture2D abilitySprite;
    [Export] public float delay = 1;
    [Export] public float cooldown = 1;
    [Export] public float areaOfEffect = 1;
    [Export] public AbilityType abilityType;
    [Export] public int particleTimer = 1;

    public enum AbilityType
    {
        HURT,
        SHIELD,
        SPAWN,
        ORDER
    }
}

