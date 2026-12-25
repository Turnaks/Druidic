using Godot;
using System;
using System.Collections.Generic;

public partial class Card : Node2D, IDroppable
{
	bool _dragging = false;

	bool _isDraggable = false;

	private int _clickRadius = 32; 

	public List<Aspect> _Aspects;

	private Sprite2D sprite;

	private bool _isDragging;

	private List<Area2D> _droppables = new List<Area2D>();

	#region Messages
	private string _noSprite = "Error 01: No Sprite Found";
	#endregion

	public override void _Ready()
	{
		base._Ready();
		sprite = GetNodeOrNull<Sprite2D>("CardSprite");
		if (sprite == null)
		{
			GD.Print(_noSprite);
			return; //abort if no Sprite is found
		}
	}

    public override void _Process(double delta)
    {
        base._Process(delta);
		ManageDrag();
    }

	private void ManageDrag()
	{
        if (_isDraggable)
        {
            if (Input.IsActionJustPressed("Click"))
            {
                _isDragging = true;
            }
        }

        if (_isDragging)
        {
            if (Input.IsActionJustReleased("Click"))
            {
				if (_droppables.Count > 0)
				{
					foreach (Area2D node in _droppables)
					{
						if (node.GetParent<IDroppable>().)
					}
				}
                _isDragging = false;
                return;
            }
            GlobalPosition = GetGlobalMousePosition();
        }
    }

	public void _on_area_2d_mouse_entered()
	{
		sprite.Scale = new Vector2(1.05f, 1.05f);
		_isDraggable = true;
	}

	public void _on_area_2d_mouse_exited()
	{
        sprite.Scale = new Vector2(1f, 1f);
		_isDraggable = false;
    }

	public void _on_area_2d_entered(Area2D area)
	{
		Node2D areaParent = area.GetParent<Node2D>();
		if (areaParent.IsClass("Card"))
		{
			_droppables.Add(area);
		}
	}

	public void _on_area_2d_exited(Area2D area)
	{
        Node2D areaParent = area.GetParent<Node2D>();
        if (_droppables.Contains(area))
        {
            _droppables.Remove(area);
        }
    }
}
