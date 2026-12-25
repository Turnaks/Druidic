using Godot;
using System;

public partial interface IDroppable
{
    public Area2D _area { get; set; }

    public void Drop(Area2D area);
}
