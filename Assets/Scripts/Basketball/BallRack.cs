using System.Collections.Generic;
using UnityEngine;

namespace KneeFit.Basketball
{
    public class BallRack : MonoBehaviour
    {
        [SerializeField] Transform _playerSpot;
        [SerializeField] BasketBall _ballPrefab;
        [SerializeField] Transform[] _slots;
        [SerializeField] float _slideSpeed = 1.5f;

        readonly List<BasketBall> _balls = new();
        BasketballGame _game;
        int _toSpawn;
        int _outstanding;

        public Transform PlayerSpot => _playerSpot;

        public bool Done => _balls.Count == 0 && _toSpawn == 0 && _outstanding == 0;

        public void Fill(int count, BasketballGame game)
        {
            _game = game;
            int now = Mathf.Min(count, _slots.Length);
            for (int i = 0; i < now; i++) Spawn(_slots[i]);
            _toSpawn = count - now;
        }

        void Spawn(Transform at)
        {
            BasketBall ball = Instantiate(_ballPrefab, at.position, at.rotation);
            ball.Init(this, _game);
            _balls.Add(ball);
        }

        public void Take(BasketBall ball)
        {
            if (_balls.Remove(ball)) _outstanding++;
        }

        public void Return(BasketBall ball)
        {
            _outstanding--;
            _balls.Insert(0, ball);
            if (_balls.Count > _slots.Length)
            {
                BasketBall last = _balls[^1];
                _balls.RemoveAt(_balls.Count - 1);
                Destroy(last.gameObject);
                _toSpawn++;
            }
        }

        public void Finished(BasketBall ball) => _outstanding--;

        void Update()
        {
            if (_toSpawn > 0 && _balls.Count < _slots.Length && TopSlotFree())
            {
                Spawn(_slots[^1]);
                _toSpawn--;
            }

            float step = _slideSpeed * Time.deltaTime;
            for (int i = 0; i < _balls.Count; i++)
            {
                Transform t = _balls[i].transform;
                t.position = Vector3.MoveTowards(t.position, _slots[i].position, step);
            }
        }

        bool TopSlotFree()
        {
            if (_slots.Length < 2) return true;
            float gap = Vector3.Distance(_slots[^1].position, _slots[^2].position) * 0.9f;
            return _balls.TrueForAll(b => Vector3.Distance(b.transform.position, _slots[^1].position) > gap);
        }
    }
}
