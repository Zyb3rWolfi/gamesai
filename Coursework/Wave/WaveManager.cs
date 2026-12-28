using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Coursework.Wave;

// Spawns zombies in waves and keeps track of which ones are still alive.
// Internal because Player is internal.
internal class WaveManager : GameComponent
{
    public int WaveNumber { get; private set; }

    // How many zombies the current wave contains in total
    public int ZombiesThisWave { get; private set; }

    // How many of this wave's zombies are still waiting to be spawned
    public int ZombiesLeftToSpawn { get; private set; }

    // Zombies currently in the world (alive)
    public List<Zombie> Zombies { get; } = new List<Zombie>();

    public int ZombiesRemaining => Zombies.Count + ZombiesLeftToSpawn;
    public bool IsWaveInProgress { get; private set; }

    // Countdown before the next wave starts (for a "Next wave in..." display)
    public float TimeUntilNextWave => Math.Max(0f, _waveDelayTimer);

    // Tuning
    public int BaseZombieCount { get; set; } = 100;
    public int ZombiesAddedPerWave { get; set; } = 2;
    public float SpawnInterval { get; set; } = 1.0f;     // seconds between individual spawns
    public float TimeBetweenWaves { get; set; } = 4.0f;  // break after a wave is cleared
    public float BaseZombieSpeed { get; set; } = 150f;
    public float SpeedIncreasePerWave { get; set; } = 10f;
    public float SpawnMargin { get; set; } = 150f;       // how far off-screen zombies appear

    public event EventHandler WaveStarted;
    public event EventHandler WaveCompleted;

    private readonly Player _player;
    private readonly Texture2D _zombieTexture;
    private readonly Random _random = new Random();

    private float _spawnTimer;
    private float _waveDelayTimer;
    
    List<Vector2> _spawnPoints;
    LevelMap _level;

    public float MinSpawnDistance { get; set; } = 400f;

    public WaveManager(Game game, Player player, Texture2D zombieTexture, LevelMap level) : base(game)
    {
        _player = player;
        _zombieTexture = zombieTexture;
        WaveNumber = 0;
        _waveDelayTimer = TimeBetweenWaves;
        _spawnPoints = level.ZombieSpawns;
        _level = level;
    }

    public void StartWave()
    {
        WaveNumber++;
        ZombiesThisWave = BaseZombieCount + (WaveNumber - 1) * ZombiesAddedPerWave;
        ZombiesLeftToSpawn = ZombiesThisWave;
        _spawnTimer = 0f; // first zombie spawns immediately
        IsWaveInProgress = true;
        WaveStarted?.Invoke(this, EventArgs.Empty);
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Stop tracking zombies that have died (Zombie.OnDeath already removes them from Components)
        Zombies.RemoveAll(z => !z.IsAlive);

        if (IsWaveInProgress)
        {
            // Spawn this wave's zombies one at a time
            if (ZombiesLeftToSpawn > 0)
            {
                _spawnTimer -= dt;
                if (_spawnTimer <= 0f)
                {
                    SpawnZombie();
                    ZombiesLeftToSpawn--;
                    _spawnTimer = SpawnInterval;
                }
            }
            else if (Zombies.Count == 0)
            {
                // Everything spawned and everything dead: wave cleared
                IsWaveInProgress = false;
                _waveDelayTimer = TimeBetweenWaves;
                WaveCompleted?.Invoke(this, EventArgs.Empty);
            }
        }
        else
        {
            _waveDelayTimer -= dt;
            if (_waveDelayTimer <= 0f)
                StartWave();
        }

        base.Update(gameTime);
    }

    private void SpawnZombie()
    {
        Zombie zombie = new Zombie(GetSpawnPosition(), _player, _zombieTexture,_level, Zombies, Game);
        zombie.MaxSpeed = BaseZombieSpeed + (WaveNumber - 1) * SpeedIncreasePerWave;
        Zombies.Add(zombie);
        Game.Components.Add(zombie);
    }

    // Picks a random point just outside one of the four screen edges
    private Vector2 GetSpawnPosition()
    {
        var farOnes = _spawnPoints.FindAll(p => Vector2.Distance(p, _player.Position) > MinSpawnDistance);
        var pool = farOnes.Count > 0 ? farOnes : _spawnPoints;
        return pool[_random.Next(pool.Count)];
    }

    private float RandomRange(float min, float max) => min + (float)_random.NextDouble() * (max - min);

    // Removes every zombie, e.g. when restarting the game
    public void Reset()
    {
        foreach (Zombie zombie in Zombies)
            Game.Components.Remove(zombie);
        Zombies.Clear();
        WaveNumber = 0;
        ZombiesLeftToSpawn = 0;
        IsWaveInProgress = false;
        _waveDelayTimer = TimeBetweenWaves;
    }
}
