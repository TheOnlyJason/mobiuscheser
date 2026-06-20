using System.Collections.Generic;
using UnityEngine;

namespace MobiusGame
{
    /// <summary>
    /// Tracks score, ticks the collectibles, handles pickup detection and draws
    /// a tiny IMGUI HUD (no UI assets required, so the whole game is code-only).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public PlayerController Player;
        public readonly List<Collectible> Collectibles = new List<Collectible>();

        public float Radius = 6f;
        public float HalfWidth = 1.6f;
        public float Thickness = 0.25f;

        public int Score { get; private set; }
        private int _total;
        private float _time;
        private bool _won;
        private float _winFlash;

        private GUIStyle _big;
        private GUIStyle _small;
        private GUIStyle _center;

        public void RegisterCollectible(Collectible c)
        {
            Collectibles.Add(c);
            _total = Collectibles.Count;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (Player == null) return;

            const float pickupDist = 1.1f;
            float sqr = pickupDist * pickupDist;

            for (int i = 0; i < Collectibles.Count; i++)
            {
                var c = Collectibles[i];
                if (c == null || c.Collected) continue;
                c.Tick(_time);

                if ((c.transform.position - Player.transform.position).sqrMagnitude < sqr)
                {
                    c.Collect();
                    Score++;
                    if (Score >= _total && _total > 0)
                    {
                        _won = true;
                        _winFlash = 3.5f;
                    }
                }
            }

            if (_won && _winFlash > 0f)
            {
                _winFlash -= Time.deltaTime;
                if (_winFlash <= 0f) Respawn();
            }
        }

        private void Respawn()
        {
            _won = false;
            Score = 0;
            _time = 0f;
            for (int i = 0; i < Collectibles.Count; i++)
            {
                if (Collectibles[i] != null) Collectibles[i].Respawn();
            }
        }

        private void EnsureStyles()
        {
            if (_big != null) return;
            _big = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            _small = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                normal = { textColor = new Color(0.8f, 0.9f, 1f, 0.9f) }
            };
            _center = new GUIStyle(GUI.skin.label)
            {
                fontSize = 40,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.95f, 0.6f) }
            };
        }

        private void OnGUI()
        {
            EnsureStyles();

            GUILayout.BeginArea(new Rect(20, 16, 420, 140));
            GUILayout.Label($"ORBS  {Score} / {_total}", _big);
            GUILayout.Label($"Speed  {(Player != null ? Player.CurrentSpeed : 0f):0.0}", _small);
            GUILayout.Label("W / Space = boost   S = slow   A / D = steer across the band", _small);
            GUILayout.EndArea();

            if (_won && _winFlash > 0f)
            {
                var r = new Rect(0, Screen.height * 0.4f, Screen.width, 80);
                GUI.Label(r, "LOOP COMPLETE!", _center);
            }
        }
    }
}
