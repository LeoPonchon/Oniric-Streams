using OniricStreams.Core.Primitives;

namespace OniricStreams.Core.Player;

public sealed class PlayerMovementState
{
    public Float2 MoveInput { get; set; } = Float2.Zero;
    public bool IsSprinting { get; set; }

    public Float2 Facing { get; private set; } = new(0f, -1f);

    public void UpdateFacingFromMoveInput()
    {
        if (MoveInput.LengthSquared <= 0f) return;
        Facing = MoveInput.NormalizedOrZero();
    }
}

