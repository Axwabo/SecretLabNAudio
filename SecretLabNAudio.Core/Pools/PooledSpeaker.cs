using SecretLabNAudio.Core.Extensions;

namespace SecretLabNAudio.Core.Pools;

[DisallowMultipleComponent]
internal sealed class PooledSpeaker : MonoBehaviour
{

    public static readonly HashSet<PooledSpeaker> Instances = [];

    public SpeakerToy Speaker { get; private set; } = null!;

    public void Init()
    {
        Speaker = this.GetSpeaker("PooledSpeaker must be attached to a SpeakerToy.");
        Instances.Add(this);
    }

    private void OnDisable() => Instances.Remove(this);

}
