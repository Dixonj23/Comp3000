using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ComboBuffer : MonoBehaviour
{
    struct BufferedInput
    {
        public CombatInput input;
        public float time;
    }

    List<BufferedInput> buffer = new();
    public float bufferTimeout = 0.5f;

    public void AddInput(CombatInput input)
    {
        buffer.Add(new BufferedInput
        {
            input = input,
            time = Time.time
        });

        Cleanup();
    }

    void Cleanup()
    {
        buffer.RemoveAll(b => Time.time - b.time > bufferTimeout);
    }

    public List<CombatInput> GetSequence()
    {
        Cleanup();
        return buffer.Select(b => b.input).ToList();
    }

    public void Clear()
    {
        buffer.Clear();
    }
}

