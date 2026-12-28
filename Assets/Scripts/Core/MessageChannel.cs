using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MessageChannel", menuName = "Game/Message Channel")]
public class MessageChannel : ScriptableObject
{
    public event Action<string> MessageRaised;

    public void Raise(string message)
    {
        if (string.IsNullOrEmpty(message)) return;

        MessageRaised?.Invoke(message);
    }
}
