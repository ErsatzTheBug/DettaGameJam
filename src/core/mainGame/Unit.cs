using Godot;
using System;

public partial class Unit : Node
{
        public int id;
        public int cell;
        public Faction faction;
        public bool Alive = true;
        public bool hasShield = false;
        public bool isRampaged = false; 
        public Sprite2D Sprite;
        public float Charge;
        public int ActiveFromTick;
        
}
