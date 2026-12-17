using UnityEngine;

namespace Lazarus
{
    public enum RvUpgradeKind { BullBar, WindowBoards, Chainsaw }

    public class RvUpgradeDef
    {
        public RvUpgradeKind kind;
        public string id;
        public string name;
        public string rarity;
        public string description;
        public string effect;
        public int scrapCost;
        public int coinsCost;
    }

    /// <summary>
    /// Установленные улучшения дома на колёсах. Покупаются у механика в ангаре
    /// за металлолом (Game.Scrap) и монеты (Game.Coins).
    /// </summary>
    public class RvUpgrades : MonoBehaviour
    {
        public static readonly RvUpgradeDef[] Catalog =
        {
            new RvUpgradeDef
            {
                kind = RvUpgradeKind.BullBar, id = "bullbar", name = "Кенгурятник", rarity = "Улучшение",
                description = "Стальная решётка на передок: сминает зомби и защищает кузов при наезде.",
                effect = "Урон наезда +40%, потеря скорости при ударе вдвое меньше.",
                scrapCost = 35, coinsCost = 80
            },
            new RvUpgradeDef
            {
                kind = RvUpgradeKind.WindowBoards, id = "boards", name = "Доски на окна", rarity = "Улучшение",
                description = "Окна дома на колёсах заколочены досками: снаружи внутрь не подобраться.",
                effect = "Зомби больше не достают тебя, пока ты внутри дома на колёсах.",
                scrapCost = 20, coinsCost = 60
            },
            new RvUpgradeDef
            {
                kind = RvUpgradeKind.Chainsaw, id = "chainsaw", name = "Бензопила «Левиафан»", rarity = "ЛЕГЕНДАРНОЕ",
                description = "Легендарная бензопила на переднем бампере. Режет всё, что окажется перед домом на колёсах.",
                effect = "Урон наезда ×1.6 и постоянная рубка зомби перед бампером.",
                scrapCost = 110, coinsCost = 450
            }
        };

        private bool bullBar;
        private bool windowBoards;
        private bool chainsaw;

        public RvController Controller { get; set; }

        public static RvUpgradeDef Def(RvUpgradeKind kind)
        {
            for (int i = 0; i < Catalog.Length; i++)
                if (Catalog[i].kind == kind) return Catalog[i];
            return Catalog[0];
        }

        public bool Has(RvUpgradeKind kind)
        {
            switch (kind)
            {
                case RvUpgradeKind.BullBar: return bullBar;
                case RvUpgradeKind.WindowBoards: return windowBoards;
                case RvUpgradeKind.Chainsaw: return chainsaw;
                default: return false;
            }
        }

        public int InstalledCount => (bullBar ? 1 : 0) + (windowBoards ? 1 : 0) + (chainsaw ? 1 : 0);

        public void SetOwned(RvUpgradeKind kind)
        {
            switch (kind)
            {
                case RvUpgradeKind.BullBar: bullBar = true; break;
                case RvUpgradeKind.WindowBoards: windowBoards = true; break;
                case RvUpgradeKind.Chainsaw: chainsaw = true; break;
            }
            if (Controller != null) Controller.RefreshUpgrades();
        }

        public bool TryBuy(RvUpgradeKind kind, out string feedback)
        {
            RvUpgradeDef def = Def(kind);
            if (Has(kind))
            {
                feedback = "«" + def.name + "» уже установлено на дом на колёсах.";
                return false;
            }

            if (Game.Scrap < def.scrapCost || Game.Coins < def.coinsCost)
            {
                string scrapPart = Game.Scrap < def.scrapCost
                    ? "лома нужно " + def.scrapCost + ", есть " + Game.Scrap
                    : "лома хватает (" + Game.Scrap + ")";
                string coinPart = Game.Coins < def.coinsCost
                    ? "монет нужно " + def.coinsCost + ", есть " + Game.Coins
                    : "монет хватает (" + Game.Coins + ")";
                feedback = "Не хватает на «" + def.name + "»: " + scrapPart + "; " + coinPart + ".";
                return false;
            }

            Game.Scrap -= def.scrapCost;
            Game.Coins -= def.coinsCost;
            switch (kind)
            {
                case RvUpgradeKind.BullBar: bullBar = true; break;
                case RvUpgradeKind.WindowBoards: windowBoards = true; break;
                case RvUpgradeKind.Chainsaw: chainsaw = true; break;
            }

            if (Controller != null) Controller.RefreshUpgrades();
            feedback = "Установлено: «" + def.name + "»! " + def.effect;
            return true;
        }
    }
}
