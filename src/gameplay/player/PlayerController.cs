using Godot;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public partial class PlayerController : Node2D
{
    // Called when the node enters the scene tree for the first time.
    [Export] Camera2D playerCamera;
    [Export] float speed = 200;
    [Export] Ability[] abilities;
    [Export] Timer[] cooldownTimers;
    [Export] Timer[] particleTimers;
    [Export] float scrollSpeed = 1.05f;
    [Export] World world;
    int activeAbility;
    [Signal]
    public delegate void SparkleDisableEventHandler();
    [Signal]
    public delegate void SparkleEnableEventHandler();
    [Signal]
    public delegate void CommandDisableEventHandler();
    [Signal]
    public delegate void CommandEnableEventHandler();
    [Signal]
    public delegate void ShieldDisableEventHandler();
    [Signal]
    public delegate void ShieldEnableEventHandler();
    [Signal]
    public delegate void SpawnDisableEventHandler();
    [Signal]
    public delegate void SpawnEnableEventHandler();
    [Signal]
    public delegate void SparkleParticleToggleEventHandler(bool active, Vector2 position, Vector2 area);
    [Signal]
    public delegate void CommandParticleToggleEventHandler(bool active, Vector2 position, Vector2 area);
    [Signal]
    public delegate void ShieldParticleToggleEventHandler(bool active, Vector2 position, Vector2 area);
    [Signal]
    public delegate void SpawnParticleToggleEventHandler(bool active, Vector2 position, Vector2 area);



    public override void _Ready()
    {
        
        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            cooldownTimers[i].Start(abilities[i].delay);
            switch (abilities[i].abilityType)
            {
                case Ability.AbilityType.HURT:
                    EmitSignal(SignalName.SparkleDisable);
                    break;
                case Ability.AbilityType.SHIELD:
                    EmitSignal(SignalName.ShieldDisable);
                    break;
                case Ability.AbilityType.SPAWN:
                    EmitSignal(SignalName.SpawnDisable);
                    break;
                case Ability.AbilityType.ORDER:
                    EmitSignal(SignalName.CommandDisable);
                    break;
            }
        }
        
    }

    public override void _Input(InputEvent @event)
    {
        String action = GetEventAction(@event);
        //GD.Print(action);
        switch (action)
        {
            case "UseAbility":
                HandleAbility();
                break;
            case "ScrollIn":
                if (playerCamera.Zoom.X <= 2)
                {
                    playerCamera.Zoom = new Vector2(playerCamera.Zoom.X * (scrollSpeed), playerCamera.Zoom.Y * (scrollSpeed));
                    speed /= scrollSpeed;
                    GD.Print("Scrolledin, new zoom ist" + playerCamera.Zoom);
                }
                break;
            case "ScrollOut":
                if (playerCamera.Zoom.X >= 0.1)
                {
                    playerCamera.Zoom = new Vector2(playerCamera.Zoom.X / (scrollSpeed), playerCamera.Zoom.Y / (scrollSpeed));
                    speed *= scrollSpeed;
                    GD.Print("Scrolledout, new zoom ist" + playerCamera.Zoom);
                }
                break;
            default:
                break;
        }
    }

    public void _onAbilityButton1Toggled(bool toggledOn)
    {
        if (toggledOn)
        {
            GD.Print("Button1 toggled on");
            activeAbility = 0;
        }
        else
        {
            GD.Print("Button1 Toggled off");
        }
        GD.Print(activeAbility);
    }
    public void _onAbilityButton2Toggled(bool toggledOn)
    {
        if (toggledOn)
        {
            GD.Print("Button2 toggled on");
            activeAbility = 1;
        }
        else
        {
            GD.Print("Button2 Toggled off");
        }
        GD.Print(activeAbility);
    }
    public void _onAbilityButton3Toggled(bool toggledOn)
    {
        if (toggledOn)
        {
            GD.Print("Button3 toggled on");
            activeAbility = 2;
        }
        else
        {
            GD.Print("Button3 Toggled off");
        }
        GD.Print(activeAbility);
    }
    public void _onAbilityButton4Toggled(bool toggledOn)
    {
        if (toggledOn)
        {
            GD.Print("Button4 toggled on");
            activeAbility = 3;
        }
        else
        {
            GD.Print("Button4 Toggled off");
        }
        GD.Print(activeAbility);
    }
    public void _OnPSparkleTimeOut()
    {
        EmitSignal(SignalName.SparkleParticleToggle, false, new Vector2(0, 0), new Vector2(0, 0));
    }
    public void _OnPCommandTimeOut()
    {
        EmitSignal(SignalName.CommandParticleToggle, false, new Vector2(0, 0), new Vector2(0, 0));
    }
    public void _OnPShieldTimeOut()
    {
        EmitSignal(SignalName.ShieldParticleToggle, false, new Vector2(0, 0), new Vector2(0, 0));
    }
    public void _OnPSpawnTimeOut()
    {
        EmitSignal(SignalName.SpawnParticleToggle, false, new Vector2(0, 0), new Vector2(0, 0));
    }

    public string GetEventAction(InputEvent @event)
    {
        foreach (String action in InputMap.GetActions())
        {
            if (@event.IsActionPressed(action))
            {
                return action;
            }
        }
        return "you breathed wrong";
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        HandleMovement(delta);
    }



    private void HandleAbility()
    {
        //Check if ability is OffCooldown
        if (cooldownTimers[activeAbility].TimeLeft != 0)
        {
            GD.Print("Cooldown Remaining: " + cooldownTimers[activeAbility].TimeLeft);
            return;
        }

        //Disable Ability Button



        //Get Target Cells
        Vector2 mouseIndex = GetMouseIndex();
        int minY = Mathf.Clamp((int)mouseIndex.Y - (int)abilities[activeAbility].areaOfEffect, 0, world.grid.height);
        int maxY = Mathf.Clamp((int)mouseIndex.Y + (int)abilities[activeAbility].areaOfEffect, 0, world.grid.height);
        int minX = Mathf.Clamp((int)mouseIndex.X - (int)abilities[activeAbility].areaOfEffect, 0, world.grid.width);
        int maxX = Mathf.Clamp((int)mouseIndex.X + (int)abilities[activeAbility].areaOfEffect, 0, world.grid.width);


        for (int j = minY; j < maxY; j++)
        {
            for (int i = minX; i < maxX; i++)
            {
                int index = world.grid.convertIndex(i, j);
                switch (abilities[activeAbility].abilityType)
                {
                    case Ability.AbilityType.HURT:
                        HandleHurt(index);
                        GD.Print("killed unit at X: " + i + "Y: " + j);
                        EmitSignal(SignalName.SparkleDisable);
                        particleTimers[activeAbility].Start(1);
                        break;
                    case Ability.AbilityType.SHIELD:
                        HandleShield(index);
                        EmitSignal(SignalName.ShieldDisable);
                        break;
                    case Ability.AbilityType.SPAWN:
                        HandleSpawn(i, j);
                        EmitSignal(SignalName.SpawnDisable);
                        break;
                    case Ability.AbilityType.ORDER:
                        HandleOrder(index);
                        EmitSignal(SignalName.CommandDisable);
                        break;
                }
            }
        }

        switch (abilities[activeAbility].abilityType)
                {
                    case Ability.AbilityType.HURT:
                        EmitSignal(SignalName.SparkleParticleToggle, true, mouseIndex, new Vector2(maxY-minY,maxX-minX));
                        particleTimers[activeAbility].Start(2);
                        break;
                    case Ability.AbilityType.SHIELD:
                        EmitSignal(SignalName.SparkleParticleToggle, true, mouseIndex, new Vector2(maxY-minY,maxX-minX));
                        particleTimers[activeAbility].Start(2);
                        break;
                    case Ability.AbilityType.SPAWN:
                        EmitSignal(SignalName.SparkleParticleToggle, true, mouseIndex, new Vector2(maxY-minY,maxX-minX));
                        particleTimers[activeAbility].Start(2);
                        break;
                    case Ability.AbilityType.ORDER:
                        EmitSignal(SignalName.SparkleParticleToggle, true, mouseIndex, new Vector2(maxY-minY,maxX-minX));
                        particleTimers[activeAbility].Start(2);
                        break;
                }

        //Activate Ability Cooldown
        cooldownTimers[activeAbility].Start(abilities[activeAbility].cooldown);
    }

    private void HandleOrder(int index)
    {
        if (world.grid.unitPosition[index] != -1)
        {
            int unitIndex = world.grid.unitPosition[index];
            world.RampageUnit(world.units[unitIndex]);
        }
    }


    private void HandleSpawn(int x, int y)
    {
        world.SpawnUnitAtPos(x, y);
    }


    private void HandleShield(int index)
    {
        if (world.grid.unitPosition[index] != -1)
        {
            int unitIndex = world.grid.unitPosition[index];
            world._onUnitGainsShield(world.units[unitIndex]);
        }
    }


    private void HandleHurt(int index)
    {
        if (world.grid.unitPosition[index] != -1)
        {
            int unitIndex = world.grid.unitPosition[index];
            world.Kill(world.units[unitIndex]);
        }
    }


    private Vector2 GetMouseIndex()
    {
        Vector2 clickposition = playerCamera.Position + GetGlobalMousePosition();
        clickposition.X = Mathf.Round(clickposition.X / world.grid.cellSize);
        clickposition.Y = Mathf.Round(clickposition.Y / world.grid.cellSize);
        GD.Print("ClickPosition: " + clickposition);
        return clickposition;
    }

    private void _onCooldownSparkle()
    {
        EmitSignal(SignalName.SparkleEnable);
    }

    private void _onCooldownCommand()
    {
        EmitSignal(SignalName.CommandEnable);
    }

    private void _onCooldownShield()
    {
        EmitSignal(SignalName.ShieldEnable);
    }


    private void _onCooldownSpawn()
    {
        EmitSignal(SignalName.SpawnEnable);
    }

    private void HandleMovement(double delta)
    {

        Vector2 position = Position;

        // Get the input direction and handle the movement/deceleration.
        Vector2 direction = Input.GetVector("inputLeft", "inputRight", "inputUp", "inputDown");

        if (direction != Vector2.Zero)
        {
            position += direction * (float)(speed * delta);
        }

        Position = position;

    }

}
