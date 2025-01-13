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

    class GameState {
        public Player Player;
        public Player Boss;
        public int Mana;
        public required List<Spell> ActiveSpells;
    }

    public override object? Part1(PuzzleInput input) {
        var (h, d) = input.GetLines();
        h.SplitSpan(": ").Skip(1).TryTake(out int bossHitPoints);
        d.SplitSpan(": ").Skip(1).TryTake(out int bossDamage);

        var start = new GameState() {
            Player = (50, 0, 0),
            Boss = (bossHitPoints, bossDamage, 0),
            Mana = 500,
            ActiveSpells = []
        };
        return Dijkstra.CalcMinimalDistance(start, s => s.Boss.HitPoints <= 0, GetNext, 0);

        IEnumerable<(GameState, int)> GetNext(GameState state) {
            foreach (var spell in s_spells.Where(s => s.Cost <= state.Mana)) {
                var newState = new GameState() {
                    Player = state.Player,
                    Boss = state.Boss,
                    Mana = state.Mana - spell.Cost,
                    ActiveSpells = new(state.ActiveSpells)
                };
                HandleActiveSpells(newState);
                if (newState.ActiveSpells.Any(s => s.Cost == spell.Cost))
                    continue;
                if (spell.Duration == 1) {
                    newState.Boss.HitPoints -= spell.Damage;
                    newState.Player.HitPoints += spell.Heal;
                } else {
                    newState.ActiveSpells.Add(spell);
                }
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, spell.Cost);
                    continue;
                }
                HandleActiveSpells(newState);
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, spell.Cost);
                    continue;
                }
                var damage = Math.Max(1, newState.Boss.Damage - newState.Player.Armor);
                newState.Player.HitPoints -= damage;
                if (newState.Player.HitPoints > 0) {
                    yield return (newState, spell.Cost);
                    continue;
                }
            }
            void HandleActiveSpells(GameState state) {
                state.Player.Armor = 0;
                int i = 0;
                while (i < state.ActiveSpells.Count) {
                    var spell = state.ActiveSpells[i];
                    state.Mana += spell.Profit;
                    state.Player.HitPoints += spell.Heal;
                    state.Player.Armor = Math.Max(state.Player.Armor, spell.Armor);
                    state.Boss.HitPoints -= spell.Damage;
                    if (spell.Duration <= 1) {
                        state.ActiveSpells.RemoveAt(i);
                    } else {
                        spell.Duration -= 1;
                        state.ActiveSpells[i] = spell;
                        i += 1;
                    }
                }
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var (h, d) = input.GetLines();
        h.SplitSpan(": ").Skip(1).TryTake(out int bossHitPoints);
        d.SplitSpan(": ").Skip(1).TryTake(out int bossDamage);

        var start = new GameState() {
            Player = (50, 0, 0),
            Boss = (bossHitPoints, bossDamage, 0),
            Mana = 500,
            ActiveSpells = []
        };
        return Dijkstra.CalcMinimalDistance(start, s => s.Boss.HitPoints <= 0, GetNext, 0);

        IEnumerable<(GameState, int)> GetNext(GameState state) {
            foreach (var spell in s_spells.Where(s => s.Cost <= state.Mana)) {
                var newState = new GameState() {
                    Player = state.Player,
                    Boss = state.Boss,
                    Mana = state.Mana - spell.Cost,
                    ActiveSpells = new(state.ActiveSpells)
                };
                newState.Player.HitPoints -= 1;
                if (newState.Player.HitPoints <= 0)
                    continue;
                HandleActiveSpells(newState);
                if (newState.ActiveSpells.Any(s => s.Cost == spell.Cost))
                    continue;
                if (spell.Duration == 1) {
                    newState.Boss.HitPoints -= spell.Damage;
                    newState.Player.HitPoints += spell.Heal;
                } else {
                    newState.ActiveSpells.Add(spell);
                }
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, spell.Cost);
                    continue;
                }
                HandleActiveSpells(newState);
                if (newState.Boss.HitPoints <= 0) {
                    yield return (newState, spell.Cost);
                    continue;
                }
                var damage = Math.Max(1, newState.Boss.Damage - newState.Player.Armor);
                newState.Player.HitPoints -= damage;
                if (newState.Player.HitPoints > 0) {
                    yield return (newState, spell.Cost);
                    continue;
                }
            }
            void HandleActiveSpells(GameState state) {
                state.Player.Armor = 0;
                int i = 0;
                while (i < state.ActiveSpells.Count) {
                    var spell = state.ActiveSpells[i];
                    state.Mana += spell.Profit;
                    state.Player.HitPoints += spell.Heal;
                    state.Player.Armor = Math.Max(state.Player.Armor, spell.Armor);
                    state.Boss.HitPoints -= spell.Damage;
                    if (spell.Duration <= 1) {
                        state.ActiveSpells.RemoveAt(i);
                    } else {
                        spell.Duration -= 1;
                        state.ActiveSpells[i] = spell;
                        i += 1;
                    }
                }
            }
        }
    }
}
