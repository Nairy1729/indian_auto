using System.Collections.Generic;
using AutoSim.Core.Performance;
using Unity.Profiling;
using UnityEngine;

namespace AutoSim.Traffic
{
    /// <summary>
    /// Round-robin AI: only <see cref="AgentsThinkPerFrame"/> agents run Think each frame;
    /// every registered agent interpolates movement every frame.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class TrafficBrainScheduler : MonoBehaviour
    {
        public static TrafficBrainScheduler Instance { get; private set; }

        [SerializeField]
        [Min(1)]
        private int _agentsThinkPerFrame = 5;

        static readonly ProfilerMarker ThinkMarker = new ProfilerMarker("AutoSim.Traffic.Think");

        private readonly List<TrafficAgent> _agents = new List<TrafficAgent>(32);
        private int _thinkCursor;

        public int AgentsThinkPerFrame
        {
            get => _agentsThinkPerFrame;
            set => _agentsThinkPerFrame = Mathf.Max(1, value);
        }

        public int ActiveAgentCount => _agents.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Register(TrafficAgent agent)
        {
            if (agent == null || _agents.Contains(agent))
                return;
            _agents.Add(agent);
        }

        public void Unregister(TrafficAgent agent)
        {
            if (agent == null)
                return;
            int idx = _agents.IndexOf(agent);
            if (idx < 0)
                return;
            _agents.RemoveAt(idx);
            if (_thinkCursor > idx)
                _thinkCursor--;
            if (_agents.Count == 0)
                _thinkCursor = 0;
            else
                _thinkCursor %= _agents.Count;
        }

        private void Update()
        {
            int count = _agents.Count;
            SimCounters.TrafficActive = count;
            if (count == 0)
                return;
            float dt = Time.deltaTime;
            int thinkBudget = Mathf.Min(_agentsThinkPerFrame, count);
            using (ThinkMarker.Auto())
            for (int i = 0; i < thinkBudget; i++)
            {
                if (_thinkCursor >= _agents.Count)
                    _thinkCursor = 0;
                TrafficAgent agent = _agents[_thinkCursor];
                _thinkCursor++;
                if (agent != null && agent.isActiveAndEnabled)
                    agent.Think(dt);
            }

            for (int i = 0; i < count; i++)
            {
                TrafficAgent agent = _agents[i];
                if (agent != null && agent.isActiveAndEnabled)
                    agent.TickMove(dt);
            }
        }
    }
}
