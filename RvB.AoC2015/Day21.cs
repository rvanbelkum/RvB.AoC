using Player = (int HitPoints, int Damage, int Armor);
using ShopItem = (int Cost, int Damage, int Armor);

namespace RvB.AoC2015;

public class Day21 : AoCDay {
    private readonly ShopItem[] _weapons = [
        (8, 4, 0),
        (10, 5, 0),
        (25, 6, 0),
        (40, 7, 0),
        (74, 8, 0),
        ];
    private readonly ShopItem[] _armors = [
        (0, 0, 0),
        (13, 0, 1),
        (31, 0, 2),
        (53, 0, 3),
        (75, 0, 4),
        (102, 0, 5),
        ];
    private readonly ShopItem[] _rings = [
        (25, 1, 0),
        (50, 2, 0),
        (100, 3, 0),
        (20, 0, 1),
        (40, 0, 2),
        (80, 0, 3),
        ];

    static bool Player0Wins(Player[] players) {
        var playerId = 0;
        while (true) {
            var opponent = 1 - playerId;
            var damage = Math.Max(1, players[playerId].Damage - players[opponent].Armor);
            players[opponent].HitPoints -= damage;
            if (players[opponent].HitPoints <= 0) {
                return opponent == 1;
            }
            playerId = opponent;
        }
    }

    public override object? Part1(PuzzleInput input) {
        var (h, d, a) = input.GetLines();
        h.SplitSpan(": ").Skip(1).TryTake(out int bossHitPoints);
        d.SplitSpan(": ").Skip(1).TryTake(out int bossDamage);
        a.SplitSpan(": ").Skip(1).TryTake(out int boosArmor);

        var minCost = int.MaxValue;
        foreach (var (weaponCost, weaponDamage, weaponArmor) in _weapons) {
            foreach (var (armorCost, armorDamage, armorArmor) in _armors) {
                var cost = weaponCost + armorCost;
                if (cost < minCost && Win(weaponDamage + armorDamage, weaponArmor + armorArmor)) {
                    minCost = cost;
                }
                foreach (var (ringCost, ringDamage, ringArmor) in _rings) {
                    if (cost + ringCost < minCost && Win(weaponDamage + armorDamage + ringDamage, weaponArmor + armorArmor + ringArmor)) {
                        minCost = cost + ringCost;
                    }
                }
                foreach (var rings in SetsV2.SubsetsOrderInsensitive(_rings, 2)) {
                    if (cost + rings[0].Cost + rings[1].Cost < minCost && Win(weaponDamage + armorDamage + rings[0].Damage + rings[1].Damage, weaponArmor + armorArmor + rings[0].Armor + rings[1].Armor)) {
                        minCost = cost + rings[0].Cost + rings[1].Cost;
                    }
                }
            }
        }
        return minCost;

        bool Win(int damage, int armor) {
            var players = new Player[] {
                (100, damage, armor),
                (bossHitPoints, bossDamage, boosArmor)
            };
            return Player0Wins(players);
        }
    }

    public override object? Part2(PuzzleInput input) {
        var (h, d, a) = input.GetLines();
        h.SplitSpan(": ").Skip(1).TryTake(out int bossHitPoints);
        d.SplitSpan(": ").Skip(1).TryTake(out int bossDamage);
        a.SplitSpan(": ").Skip(1).TryTake(out int boosArmor);

        var maxCost = int.MinValue;
        foreach (var (weaponCost, weaponDamage, weaponArmor) in _weapons) {
            foreach (var (armorCost, armorDamage, armorArmor) in _armors) {
                var cost = weaponCost + armorCost;
                if (cost > maxCost && Lose(weaponDamage + armorDamage, weaponArmor + armorArmor)) {
                    maxCost = cost;
                }
                foreach (var (ringCost, ringDamage, ringArmor) in _rings) {
                    if (cost + ringCost > maxCost && Lose(weaponDamage + armorDamage + ringDamage, weaponArmor + armorArmor + ringArmor)) {
                        maxCost = cost + ringCost;
                    }
                }
                foreach (var rings in SetsV2.SubsetsOrderInsensitive(_rings, 2)) {
                    if (cost + rings[0].Cost + rings[1].Cost > maxCost && Lose(weaponDamage + armorDamage + rings[0].Damage + rings[1].Damage, weaponArmor + armorArmor + rings[0].Armor + rings[1].Armor)) {
                        maxCost = cost + rings[0].Cost + rings[1].Cost;
                    }
                }
            }
        }
        return maxCost;

        bool Lose(int damage, int armor) {
            var players = new Player[] {
                (100, damage, armor),
                (bossHitPoints, bossDamage, boosArmor)
            };
            return !Player0Wins(players);
        }
    }
}
