using OniricStreams.Core.Primitives;

namespace OniricStreams.Core.Player;

public sealed class PlayerMovementSystem
{
    public Float2 ComputeVelocity(PlayerMovementState state, IPlayerMovementConfig config)
    {
        var input = state.MoveInput;
        if (input.LengthSquared <= 0f) return Float2.Zero;

        var speed = config.WalkSpeed;
        if (state.IsSprinting) speed *= config.SprintMultiplier;

        var dir = input.NormalizedOrZero();
        return new Float2(dir.X * speed, dir.Y * speed);
    }
}

