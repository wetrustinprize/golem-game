using Godot;
using System;
using System.Reflection.Metadata.Ecma335;
public partial class PlayerMovement : Node
{
    [Export]
    private CharacterBody3D player;
    [Export]
    private Node3D head;
    [Export]
    private Camera3D camera;

    [Export(PropertyHint.Range, "0.1,2")]
    private float SENSITIVITY = 1;
    private const float SENSITIVITY_BASE = 0.0025f;

    private const float BOB_FREQUENCY = 2.5f;
    private const float BOB_AMPLITUDE = 0.08f;
    private float t_bob = 0f;

    [Export]
    private float SPEED = 5.0f;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion m)
        {
            player.RotateY(-m.Relative.X * SENSITIVITY_BASE * SENSITIVITY);
            head.RotateX(-m.Relative.Y * SENSITIVITY_BASE * SENSITIVITY);
            head.Rotation = head.Rotation with { X = Mathf.Clamp(head.Rotation.X, -(float)Math.PI / 2, (float)Math.PI / 2) }; // -90 to 90 degrees
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var input_dir = Input.GetVector("left", "right", "up", "down");
        var direction = (player.Transform.Basis * new Vector3(input_dir.X, 0, input_dir.Y)).Normalized();

        if (direction != Vector3.Zero)
        {
            player.Velocity = player.Velocity with
            {
                X = direction.X * SPEED,
                Z = direction.Z * SPEED
            };
        }
        else
        {
            player.Velocity = player.Velocity with
            {
                X = Mathf.Lerp(player.Velocity.X, 0f, (float)delta * 10),
                Z = Mathf.Lerp(player.Velocity.Z, 0f, (float)delta * 10),
            };
        }

        t_bob += (float)delta * player.Velocity.Length();
        camera.Position = Headbob(t_bob);

        player.MoveAndSlide();
    }

    public Vector3 Headbob(float t)
    {
        var pos = Vector3.Zero;
        pos = pos with
        {
            Y = (float)Math.Sin(t * BOB_FREQUENCY) * BOB_AMPLITUDE,
            X = (float)Math.Cos(t * BOB_FREQUENCY / 2) * BOB_AMPLITUDE
        };
        return pos;
    }
}
