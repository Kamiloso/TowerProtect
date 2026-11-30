using System;

namespace TowerProtect.Domain.Inventions.Tools;

public class LoopCycle(double interval)
{
    private double _accumulator;

    public void Reset()
    {
        _accumulator = 0.0;
    }

    public void Invoke(double deltaTime, Action onCycle)
    {
        int frames = AccumulateFrames(deltaTime);
        for (int i = 0; i < frames; i++)
        {
            onCycle();
        }
    }

    public void StackInvoke(double deltaTime, Action<int> onStackCycle)
    {
        int frames = AccumulateFrames(deltaTime);
        if (frames > 0)
        {
            onStackCycle(frames);
        }
    }

    private int AccumulateFrames(double deltaTime)
    {
        _accumulator += deltaTime;

        if (_accumulator < interval)
            return 0;

        int frames = (int)(_accumulator / interval);
        _accumulator -= frames * interval;

        return frames;
    }
}
