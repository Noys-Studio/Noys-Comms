using System.Collections.Generic;
using UnityEngine;

public interface IEventChannelDebug
{
    string ChannelName { get; }
    int ListenerCount { get; }
    List<string> GetListenerDescriptions(); // For display
}
