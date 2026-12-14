using Godot;
using System;
using System.Collections.Generic;

public partial class Card : Node
{
	bool _dragging = false;
    private int _clickRadius = 32; 

	public List<Aspect> _Aspects;


    public override void _Input(InputEvent @event)
    {
        Sprite2D sprite = GetNodeOrNull<Sprite2D>("Sprite2D");
        if (sprite == null)
        {
            return; //abort if no Sprite is found
        }

        if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left)
        {
            if ((mouseEvent.Position - sprite.Position).Length() < _clickRadius)
            {
                if (!_dragging && mouseEvent.Pressed)
                {
                    _dragging = true;
                }
            }

            if (_dragging && !mouseEvent.Pressed)
            {
                _dragging = false;
            }
        }
        else if (@event is InputEventMouseMotion motionEvent && _dragging)
        {
            sprite.Position = motionEvent.Position; 
        }
    }
}
