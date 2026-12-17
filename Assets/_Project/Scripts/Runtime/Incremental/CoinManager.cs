using System;
using System.Collections.Generic;
using Game.Core;
using Game.Loop;
using UnityEngine;

namespace Game.Incremental
{
    /// <summary>
    /// Réactive toutes les pièces et remet le compteur à zéro à chaque tour.
    /// </summary>
    public class CoinManager : MonoBehaviour
    {
        public static CoinManager Instance { get; private set; }

        [Tooltip("Le joueur (pour l'aimant).")]
        [SerializeField] Transform player;

        readonly List<Coin> _coins = new();

        public Transform Player => player;
        public int CollectedThisLap { get; private set; }
        public int ActiveCount => _coins.Count;
        public float MagnetRange => GameManager.Instance != null ? GameManager.Instance.Progression.MagnetRange : 0f;

        public event Action<Coin> CoinCollected;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
        }

        void Start()
        {
            _coins.AddRange(FindObjectsByType<Coin>(FindObjectsInactive.Include));
            if (LapManager.Instance != null) LapManager.Instance.LapStarted += ResetCoins;
            ResetCoins();
        }

        void OnDestroy()
        {
            if (LapManager.Instance != null) LapManager.Instance.LapStarted -= ResetCoins;
            if (Instance == this) Instance = null;
        }

        public void ResetCoins()
        {
            CollectedThisLap = 0;
            foreach (var coin in _coins) coin.SetAvailable(true);
        }

        public void Collect(Coin coin)
        {
            CollectedThisLap++;
            CoinCollected?.Invoke(coin);
        }
    }
}
