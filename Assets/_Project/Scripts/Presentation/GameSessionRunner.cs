using System.Collections.Generic;
using TicTac.Data;
using TicTac.Domain;
using UnityEngine;

namespace TicTac.Presentation
{
    public sealed class GameSessionRunner : MonoBehaviour
    {
        [SerializeField] private ActConfigSO[] actConfigs = System.Array.Empty<ActConfigSO>();

        public GameProgressionService Progression { get; private set; }

        private void Awake()
        {
            IReadOnlyList<ActConfiguration> domainActs = BuildActList();
            Progression = new GameProgressionService(domainActs);
        }

        private IReadOnlyList<ActConfiguration> BuildActList()
        {
            if (actConfigs == null || actConfigs.Length == 0)
            {
                return ActConfiguration.CreateDefaultActs();
            }

            List<ActConfiguration> list = new List<ActConfiguration>(actConfigs.Length);
            for (int i = 0; i < actConfigs.Length; i++)
            {
                if (actConfigs[i] != null)
                {
                    list.Add(actConfigs[i].ToDomain());
                }
            }

            return list.Count > 0 ? list : ActConfiguration.CreateDefaultActs();
        }
    }
}
