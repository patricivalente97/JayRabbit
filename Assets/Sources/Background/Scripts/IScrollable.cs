using System;

namespace Sources.Background.Scripts
{
    public interface IScrollable
    {
        event Action<float[]> OnOffsetsCalculated;

        void UpdateOffsets(float time);
    }
}