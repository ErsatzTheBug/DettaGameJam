using Godot;
using System;
using System.ComponentModel;

[GlobalClass]
public partial class Ability : Resource
{
    [Export] public String name;
    [Export] public Texture2D uiSprite;
    [Export] public Texture2D abilitySprite;
    [Export] public float delay;
    [Export] public float cooldown;
    [Export] public float areaOfEffect;
    [Export] public AbilityType abilityType;

    public enum AbilityType
    {
        HURT,
        SHIELD,
        SPAWN,
        ORDER
    }
}

