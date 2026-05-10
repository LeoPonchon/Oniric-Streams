using OniricStreams.Core.Player;
using UnityEngine;

namespace OniricStreams.Data;

[CreateAssetMenu(menuName = "Oniric Streams/Player/Movement Config", fileName = "PlayerMovementConfig")]
public sealed class PlayerMovementConfigSO : ScriptableObject, IPlayerMovementConfig
{
    [field: SerializeField, Min(0f)] public float WalkSpeed { get; private set; } = 3f;
    [field: SerializeField, Min(1f)] public float SprintMultiplier { get; private set; } = 1.5f;
}

