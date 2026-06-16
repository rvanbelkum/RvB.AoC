using Player = (int HitPoints, int Damage, int Armor);
using Spell = (int Cost, int Damage, int Heal, int Armor, int Profit, int Duration);

namespace RvB.AoC2015;

public class Day22 : AoCDay {
    private static readonly Spell[] s_spells = [
        ( 53, 4, 0, 0,   0, 1),
        ( 73, 2, 2, 0,   0, 1),
        (113, 0, 0, 7,   0, 6),
        (173, 3, 0, 0,   0, 6),
        (229, 0, 0, 0, 101, 5)
    ];

    private sealed class GameState {
        public Player Player;
        public Player Boss;
        public int Mana;
        public int[] ActiveSpells { get; } = new int[s_spells.Length];

        public GameState() {
        }

        public GameState(int[] activeSpells) {
            activeSpells.CopyTo(ActiveSpells, 0);
        }

        public override bool Equals(object? obj) {
            if (obj is GameState gameState)
                return Player == gameState.Player && Boss == gameState.Boss && Mana == gameState.Mana && ActiveSpells.SequenceEqual(gameState.ActiveSpells);
            return false;
        }

        public override int GetHashCode()
            => HashCode.Combine(Player, Boss, Mana, ActiveSpells.Sum());
    }

    public override object? Part1(PuzzleInput input) {
        var (h, d) = input.GetLines();
        h.Split(": ").Skip(1).TryTake(out int bossHitPoints);
        d.Split(": ").Skip(1).TryTake(out int bossDamage);

        var start = new GameState() {
            Player = (50, 0, 0),
            Boss = (bossHitPoints, bossDamage, 0),
            Mana = 500
        };
        return Dijkstra.CalcMinimalDistance(start, s => s.Boss.HitPoints <= 0, GetNext, 0);

        static IEnumerable<(GameState, int)> GetNext(GameState state) {
            for (int spellIdx = 0; spellIdx < s_spells.Length; spellIdx++) {
                if (state.ActiveSpells[spellIdx] > 1)
                    continue;
                var (cost, damage, heal, armor, profit, duration) = s_spells[spellIdx];
                if (cost > state.Mana) {
                    continue;
                }
                var newState = new GameState(state.ActiveSpells) {
                    Player = state.Player,
                    Boss = state.Boss,
                    Mana = state.Mana - cost
                };
                HandleActiveSpells(newState);
                if (duration == 1) {
                    newState.Boss.HitPoints -= damage;
                    newState.Player.HitPoints += heal;
                } else {
                    newState.ActiveSpells[spellIdx] = duration;
                }
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, cost);
                    continue;
                }
                HandleActiveSpells(newState);
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, cost);
                    continue;
                }
                var moreDamage = Math.Max(1, newState.Boss.Damage - newState.Player.Armor);
                newState.Player.HitPoints -= moreDamage;
                if (newState.Player.HitPoints > 0) {
                    yield return (newState, cost);
                    continue;
                }
            }

            static void HandleActiveSpells(GameState state) {
                state.Player.Armor = 0;
                for (var spellIdx = 0; spellIdx < s_spells.Length; spellIdx += 1) {
                    var duration = state.ActiveSpells[spellIdx];
                    if (duration == 0)
                        continue;
                    var (_, damage, heal, armor, profit, _) = s_spells[spellIdx];
                    state.Mana += profit;
                    state.Player.HitPoints += heal;
                    state.Player.Armor = Math.Max(state.Player.Armor, armor);
                    state.Boss.HitPoints -= damage;
                    state.ActiveSpells[spellIdx] = duration - 1;
                }
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var (h, d) = input.GetLines();
        h.Split(": ").Skip(1).TryTake(out int bossHitPoints);
        d.Split(": ").Skip(1).TryTake(out int bossDamage);

        var start = new GameState() {
            Player = (50, 0, 0),
            Boss = (bossHitPoints, bossDamage, 0),
            Mana = 500
        };
        return Dijkstra.CalcMinimalDistance(start, s => s.Boss.HitPoints <= 0, GetNext, 0);

        static IEnumerable<(GameState, int)> GetNext(GameState state) {
            for (int spellIdx = 0; spellIdx < s_spells.Length; spellIdx++) {
                if (state.ActiveSpells[spellIdx] > 1)
                    continue;
                var (cost, damage, heal, _, _, duration) = s_spells[spellIdx];
                if (cost > state.Mana) {
                    continue;
                }
                var newState = new GameState(state.ActiveSpells) {
                    Player = state.Player,
                    Boss = state.Boss,
                    Mana = state.Mana - cost
                };
                newState.Player.HitPoints -= 1;
                if (newState.Player.HitPoints <= 0)
                    continue;
                HandleActiveSpells(newState);
                if (duration == 1) {
                    newState.Boss.HitPoints -= damage;
                    newState.Player.HitPoints += heal;
                } else {
                    newState.ActiveSpells[spellIdx] = duration;
                }
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, cost);
                    continue;
                }
                HandleActiveSpells(newState);
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, cost);
                    continue;
                }
                var moreDamage = Math.Max(1, newState.Boss.Damage - newState.Player.Armor);
                newState.Player.HitPoints -= moreDamage;
                if (newState.Player.HitPoints > 0) {
                    yield return (newState, cost);
                    continue;
                }
            }
            
            static void HandleActiveSpells(GameState state) {
                state.Player.Armor = 0;
                for (var spellIdx = 0; spellIdx < s_spells.Length; spellIdx += 1) {
                    var duration = state.ActiveSpells[spellIdx];
                    if (duration == 0)
                        continue;
                    var (_, damage, heal, armor, profit, _) = s_spells[spellIdx];
                    state.Mana += profit;
                    state.Player.HitPoints += heal;
                    state.Player.Armor = Math.Max(state.Player.Armor, armor);
                    state.Boss.HitPoints -= damage;
                    state.ActiveSpells[spellIdx] = duration - 1;
                }
            }
        }
    }
}
